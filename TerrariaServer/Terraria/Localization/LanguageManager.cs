using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using CsvHelper;
using Newtonsoft.Json;
using ReLogic.Content;
using ReLogic.Content.Sources;
using ReLogic.Graphics;
using ReLogic.Utilities;
using Terraria.Testing;
using Terraria.Utilities;

namespace Terraria.Localization
{
	// Token: 0x02000328 RID: 808
	public class LanguageManager
	{
		// Token: 0x14000040 RID: 64
		// (add) Token: 0x0600251C RID: 9500 RVA: 0x005354A8 File Offset: 0x005336A8
		// (remove) Token: 0x0600251D RID: 9501 RVA: 0x005354E0 File Offset: 0x005336E0
		public event LanguageChangeCallback OnLanguageChanged;

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600251E RID: 9502 RVA: 0x00535515 File Offset: 0x00533715
		// (set) Token: 0x0600251F RID: 9503 RVA: 0x0053551D File Offset: 0x0053371D
		public GameCulture ActiveCulture { get; private set; }

		// Token: 0x06002520 RID: 9504 RVA: 0x00535528 File Offset: 0x00533728
		private LanguageManager()
		{
			this._localizedTexts[""] = LocalizedText.Empty;
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x00535588 File Offset: 0x00533788
		public int GetCategorySize(string name)
		{
			List<string> list;
			if (this._categoryGroupedKeys.TryGetValue(name, out list))
			{
				return list.Count;
			}
			return 0;
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x005355B0 File Offset: 0x005337B0
		public void SetLanguage(int legacyId)
		{
			GameCulture language = GameCulture.FromLegacyId(legacyId);
			this.SetLanguage(language);
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x005355CC File Offset: 0x005337CC
		public void SetLanguage(string cultureName)
		{
			GameCulture language = GameCulture.FromName(cultureName);
			this.SetLanguage(language);
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x005355E8 File Offset: 0x005337E8
		public void EstimateWordCount()
		{
			string[] array = (from word in (from v in this._localizedTexts.Values
			select v.UnformattedValue).SelectMany((string text) => text.Split(new char[]
			{
				' ',
				'\n',
				'-',
				','
			}))
			where !string.IsNullOrWhiteSpace(word) && !word.StartsWith("{") && !word.EndsWith("}")
			select word).ToArray<string>();
			(from w in array.Distinct<string>()
			orderby w.Length
			select w).ToArray<string>();
			Trace.WriteLine("Estimated word count: " + array.Length);
			Trace.WriteLine("Excluding one letter words: " + (from w in array
			where w.Length > 1
			select w).Count<string>());
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x005356F8 File Offset: 0x005338F8
		private void SetAllTextValuesToKeys()
		{
			foreach (KeyValuePair<string, LocalizedText> keyValuePair in this._localizedTexts)
			{
				keyValuePair.Value.SetValue(keyValuePair.Key);
			}
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x00535758 File Offset: 0x00533958
		private string[] GetLanguageFilesForCulture(GameCulture culture)
		{
			Assembly.GetExecutingAssembly();
			return Array.FindAll<string>(typeof(Program).Assembly.GetManifestResourceNames(), (string element) => element.StartsWith("Terraria.Localization.Content." + culture.CultureInfo.Name) && element.EndsWith(".json"));
		}

		// Token: 0x06002527 RID: 9511 RVA: 0x0053579D File Offset: 0x0053399D
		public void SetLanguage(GameCulture culture)
		{
			if (this.ActiveCulture == culture)
			{
				return;
			}
			Thread.CurrentThread.CurrentCulture = culture.CultureInfo;
			Thread.CurrentThread.CurrentUICulture = culture.CultureInfo;
			this.ReloadLanguage(culture);
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x005357D0 File Offset: 0x005339D0
		private void ReloadLanguage(GameCulture targetCulture)
		{
			if (this.ActiveCulture != this._fallbackCulture)
			{
				this.SetAllTextValuesToKeys();
				if (targetCulture != this._fallbackCulture)
				{
					this.LoadLanguage(this._fallbackCulture);
				}
			}
			this.LoadLanguage(targetCulture);
			if (this.OnLanguageChanged != null)
			{
				this.OnLanguageChanged(this);
			}
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x00535821 File Offset: 0x00533A21
		private void LoadLanguage(GameCulture culture)
		{
			this.ActiveCulture = culture;
			this._textVariations.Clear();
			this.LoadFilesForCulture(culture);
			this.LoadFromContentSources();
			this.ProcessCopyCommandsInTexts();
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x00535848 File Offset: 0x00533A48
		private void LoadFilesForCulture(GameCulture culture)
		{
			foreach (string text in this.GetLanguageFilesForCulture(culture))
			{
				try
				{
					string text2 = null;
					if (text2 == null)
					{
						text2 = Utils.ReadEmbeddedResource(text);
					}
					if (text2 == null || text2.Length < 2)
					{
						throw new FormatException();
					}
					this.LoadLanguageFromFileTextJson(text2, true);
				}
				catch (Exception)
				{
					if (Debugger.IsAttached)
					{
						Debugger.Break();
					}
					Console.WriteLine("Failed to load language file: " + text);
					break;
				}
			}
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x005358C8 File Offset: 0x00533AC8
		private void ProcessCopyCommandsInTexts()
		{
			Regex regex = new Regex("{\\$(\\w+\\.\\w+)}", RegexOptions.Compiled);
			foreach (KeyValuePair<string, LocalizedText> keyValuePair in this._localizedTexts)
			{
				bool condition = false;
				LocalizedText value = keyValuePair.Value;
				for (int i = 0; i < 100; i++)
				{
					string unformattedValue = value.UnformattedValue;
					string text = regex.Replace(unformattedValue, delegate(Match match)
					{
						string text2 = match.Groups[1].ToString();
						LocalizedText localizedText;
						if (!this._localizedTexts.TryGetValue(text2, out localizedText))
						{
							return text2;
						}
						return localizedText.UnformattedValue;
					});
					if (text == unformattedValue)
					{
						condition = true;
						break;
					}
					value.SetValue(text);
				}
				Invariant.Assert<string>(condition, "Replacement loop created when attempts to parse: {0}", value.UnformattedValue);
			}
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x00535988 File Offset: 0x00533B88
		public void UseSources(List<IContentSource> sourcesFromLowestToHighest)
		{
			this._contentSources = sourcesFromLowestToHighest;
			this.ReloadLanguage(this.ActiveCulture);
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x005359A0 File Offset: 0x00533BA0
		private void LoadFromContentSources()
		{
			string name = this.ActiveCulture.Name;
			string text = ("Localization" + Path.DirectorySeparatorChar.ToString() + name).ToLower();
			foreach (IContentSource contentSource in this._contentSources)
			{
				foreach (string text2 in contentSource.GetAllAssetsStartingWith(text))
				{
					string extension = contentSource.GetExtension(text2);
					if (extension == ".json" || extension == ".csv")
					{
						try
						{
							using (Stream stream = contentSource.OpenStream(text2))
							{
								using (StreamReader streamReader = new StreamReader(stream))
								{
									string fileText = streamReader.ReadToEnd();
									if (extension == ".json")
									{
										this.LoadLanguageFromFileTextJson(fileText, false);
									}
									if (extension == ".csv")
									{
										this.LoadLanguageFromFileTextCsv(fileText);
									}
								}
							}
						}
						catch (Exception ex)
						{
							IAssetRepository assetRepository = XnaExtensions.Get<IAssetRepository>(Main.instance.Services);
							if (assetRepository != null && assetRepository.AssetLoadFailHandler != null)
							{
								string text3 = text2 + extension;
								assetRepository.AssetLoadFailHandler.Invoke(text3, AssetLoadException.FromAssetException(text3, ex));
							}
						}
					}
				}
			}
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x00535B9C File Offset: 0x00533D9C
		public void LoadLanguageFromFileTextCsv(string fileText)
		{
			using (TextReader textReader = new StringReader(fileText))
			{
				using (CsvReader csvReader = new CsvReader(textReader))
				{
					csvReader.Configuration.HasHeaderRecord = true;
					if (csvReader.ReadHeader())
					{
						string[] fieldHeaders = csvReader.FieldHeaders;
						int num = -1;
						int num2 = -1;
						for (int i = 0; i < fieldHeaders.Length; i++)
						{
							string a = fieldHeaders[i].ToLower();
							if (a == "translation")
							{
								num2 = i;
							}
							if (a == "key")
							{
								num = i;
							}
						}
						if (num != -1 && num2 != -1)
						{
							int num3 = Math.Max(num, num2) + 1;
							while (csvReader.Read())
							{
								string[] currentRecord = csvReader.CurrentRecord;
								if (currentRecord.Length >= num3)
								{
									string text = currentRecord[num];
									string value = currentRecord[num2];
									if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(value))
									{
										this.UpdateTextValue(text, value);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x00535CA4 File Offset: 0x00533EA4
		public void LoadLanguageFromFileTextJson(string fileText, bool canCreateCategories)
		{
			foreach (KeyValuePair<string, Dictionary<string, string>> keyValuePair in JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(fileText))
			{
				string key = keyValuePair.Key;
				foreach (KeyValuePair<string, string> keyValuePair2 in keyValuePair.Value)
				{
					string key2 = keyValuePair.Key + "." + keyValuePair2.Key;
					if (!this.UpdateTextValue(key2, keyValuePair2.Value) && canCreateCategories)
					{
						this._localizedTexts.Add(key2, new LocalizedText(key2, keyValuePair2.Value));
						List<string> list;
						if (!this._categoryGroupedKeys.TryGetValue(keyValuePair.Key, out list))
						{
							this._categoryGroupedKeys.Add(keyValuePair.Key, list = new List<string>());
						}
						list.Add(keyValuePair2.Key);
					}
				}
			}
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x00535DCC File Offset: 0x00533FCC
		private bool UpdateTextValue(string key, string value)
		{
			if (key.Contains('$'))
			{
				string[] array = key.Split(new char[]
				{
					'$'
				});
				this.AddVariant(array[0], array[1], value);
				return true;
			}
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				localizedText.SetValue(value);
				return true;
			}
			return false;
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x00535E20 File Offset: 0x00534020
		public bool HotReloadContentFile(IContentSource contentSource, string path, string fullPath)
		{
			path = path.Replace('\\', '/');
			if (!path.StartsWith("Localization/") || !File.Exists(fullPath))
			{
				return false;
			}
			string text = File.ReadAllText(fullPath);
			if (path.EndsWith(".json"))
			{
				JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(text);
			}
			else if (!path.EndsWith(".csv"))
			{
				return false;
			}
			if (contentSource == null)
			{
				return false;
			}
			this.ReloadLanguage(this.ActiveCulture);
			return true;
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x00535E90 File Offset: 0x00534090
		[Conditional("DEBUG")]
		private void ValidateAllCharactersContainedInFont(DynamicSpriteFont font)
		{
			if (font == null)
			{
				return;
			}
			string text = "";
			foreach (LocalizedText localizedText in this._localizedTexts.Values)
			{
				foreach (char c in localizedText.Value)
				{
					if (!font.IsCharacterSupported(c))
					{
						text = string.Concat(new object[]
						{
							text,
							localizedText.Key,
							", ",
							c.ToString(),
							", ",
							(int)c,
							"\n"
						});
					}
				}
			}
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x00535F64 File Offset: 0x00534164
		public LocalizedText[] FindAll(Regex regex)
		{
			int num = 0;
			foreach (KeyValuePair<string, LocalizedText> keyValuePair in this._localizedTexts)
			{
				if (regex.IsMatch(keyValuePair.Key))
				{
					num++;
				}
			}
			LocalizedText[] array = new LocalizedText[num];
			int num2 = 0;
			foreach (KeyValuePair<string, LocalizedText> keyValuePair2 in this._localizedTexts)
			{
				if (regex.IsMatch(keyValuePair2.Key))
				{
					array[num2] = keyValuePair2.Value;
					num2++;
				}
			}
			return array;
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x0053602C File Offset: 0x0053422C
		public LocalizedText[] FindAll(LanguageSearchFilter filter)
		{
			LinkedList<LocalizedText> linkedList = new LinkedList<LocalizedText>();
			foreach (KeyValuePair<string, LocalizedText> keyValuePair in this._localizedTexts)
			{
				if (filter(keyValuePair.Key, keyValuePair.Value))
				{
					linkedList.AddLast(keyValuePair.Value);
				}
			}
			return linkedList.ToArray<LocalizedText>();
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x005360A8 File Offset: 0x005342A8
		public LocalizedText SelectRandom(LanguageSearchFilter filter, UnifiedRandom random = null)
		{
			int num = 0;
			foreach (KeyValuePair<string, LocalizedText> keyValuePair in this._localizedTexts)
			{
				if (filter(keyValuePair.Key, keyValuePair.Value))
				{
					num++;
				}
			}
			int num2 = (random ?? Main.rand).Next(num);
			foreach (KeyValuePair<string, LocalizedText> keyValuePair2 in this._localizedTexts)
			{
				if (filter(keyValuePair2.Key, keyValuePair2.Value) && --num == num2)
				{
					return keyValuePair2.Value;
				}
			}
			return LocalizedText.Empty;
		}

		// Token: 0x06002536 RID: 9526 RVA: 0x00536190 File Offset: 0x00534390
		public LocalizedText RandomFromCategory(string categoryName, UnifiedRandom random = null)
		{
			List<string> list;
			if (!this._categoryGroupedKeys.TryGetValue(categoryName, out list))
			{
				return new LocalizedText(categoryName + ".RANDOM", categoryName + ".RANDOM");
			}
			return this.GetText(categoryName + "." + list[(random ?? Main.rand).Next(list.Count)]);
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x005361F8 File Offset: 0x005343F8
		public LocalizedText IndexedFromCategory(string categoryName, int index)
		{
			List<string> list;
			if (!this._categoryGroupedKeys.TryGetValue(categoryName, out list))
			{
				return new LocalizedText(categoryName + ".INDEXED", categoryName + ".INDEXED");
			}
			int index2 = index % list.Count;
			return this.GetText(categoryName + "." + list[index2]);
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x00536252 File Offset: 0x00534452
		public bool Exists(string key)
		{
			return this._localizedTexts.ContainsKey(key);
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x00536260 File Offset: 0x00534460
		public LocalizedText GetText(string key)
		{
			LocalizedText result;
			if (this._localizedTexts.TryGetValue(key, out result))
			{
				return result;
			}
			return this._localizedTexts[key] = new LocalizedText(key, key);
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x00536298 File Offset: 0x00534498
		public string GetTextValue(string key)
		{
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				return localizedText.Value;
			}
			return key;
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x005362C0 File Offset: 0x005344C0
		public string GetTextValue(string key, object arg0)
		{
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				return localizedText.Format(arg0);
			}
			return key;
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x005362E8 File Offset: 0x005344E8
		public string GetTextValue(string key, object arg0, object arg1)
		{
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				return localizedText.Format(arg0, arg1);
			}
			return key;
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x00536310 File Offset: 0x00534510
		public string GetTextValue(string key, object arg0, object arg1, object arg2)
		{
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				return localizedText.Format(arg0, arg1, arg2);
			}
			return key;
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x0053633C File Offset: 0x0053453C
		public string GetTextValue(string key, params object[] args)
		{
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				return localizedText.Format(args);
			}
			return key;
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x00536364 File Offset: 0x00534564
		private void AddVariant(string key, string variant, string value)
		{
			Dictionary<string, string> dictionary;
			if (!this._textVariations.TryGetValue(key, out dictionary))
			{
				dictionary = (this._textVariations[key] = new Dictionary<string, string>());
			}
			dictionary[variant] = value;
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x0053639C File Offset: 0x0053459C
		public bool TryGetVariation(string key, string variant, out string value)
		{
			value = null;
			Dictionary<string, string> dictionary;
			return this._textVariations.TryGetValue(key, out dictionary) && dictionary.TryGetValue(variant, out value);
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x005363C6 File Offset: 0x005345C6
		public void SetFallbackCulture(GameCulture culture)
		{
			this._fallbackCulture = culture;
		}

		// Token: 0x04001DD5 RID: 7637
		public static LanguageManager Instance = new LanguageManager();

		// Token: 0x04001DD8 RID: 7640
		private readonly Dictionary<string, LocalizedText> _localizedTexts = new Dictionary<string, LocalizedText>();

		// Token: 0x04001DD9 RID: 7641
		private readonly Dictionary<string, List<string>> _categoryGroupedKeys = new Dictionary<string, List<string>>();

		// Token: 0x04001DDA RID: 7642
		private readonly Dictionary<string, Dictionary<string, string>> _textVariations = new Dictionary<string, Dictionary<string, string>>();

		// Token: 0x04001DDB RID: 7643
		private GameCulture _fallbackCulture = GameCulture.DefaultCulture;

		// Token: 0x04001DDC RID: 7644
		private List<IContentSource> _contentSources = new List<IContentSource>();

		// Token: 0x04001DDD RID: 7645
		public const char VariationSeparatorSign = '$';
	}
}
