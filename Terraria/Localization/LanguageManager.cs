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
	// Token: 0x020003AC RID: 940
	public class LanguageManager
	{
		// Token: 0x14000045 RID: 69
		// (add) Token: 0x060029C3 RID: 10691 RVA: 0x0056C0A4 File Offset: 0x0056A2A4
		// (remove) Token: 0x060029C4 RID: 10692 RVA: 0x0056C0DC File Offset: 0x0056A2DC
		public event LanguageChangeCallback OnLanguageChanged;

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x060029C5 RID: 10693 RVA: 0x0056C111 File Offset: 0x0056A311
		// (set) Token: 0x060029C6 RID: 10694 RVA: 0x0056C119 File Offset: 0x0056A319
		public GameCulture ActiveCulture { get; private set; }

		// Token: 0x060029C7 RID: 10695 RVA: 0x0056C124 File Offset: 0x0056A324
		private LanguageManager()
		{
			this._localizedTexts[""] = LocalizedText.Empty;
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x0056C184 File Offset: 0x0056A384
		public int GetCategorySize(string name)
		{
			List<string> list;
			if (this._categoryGroupedKeys.TryGetValue(name, out list))
			{
				return list.Count;
			}
			return 0;
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x0056C1AC File Offset: 0x0056A3AC
		public void SetLanguage(int legacyId)
		{
			GameCulture language = GameCulture.FromLegacyId(legacyId);
			this.SetLanguage(language);
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x0056C1C8 File Offset: 0x0056A3C8
		public void SetLanguage(string cultureName)
		{
			GameCulture language = GameCulture.FromName(cultureName);
			this.SetLanguage(language);
		}

		// Token: 0x060029CB RID: 10699 RVA: 0x0056C1E4 File Offset: 0x0056A3E4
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

		// Token: 0x060029CC RID: 10700 RVA: 0x0056C2F4 File Offset: 0x0056A4F4
		private void SetAllTextValuesToKeys()
		{
			foreach (KeyValuePair<string, LocalizedText> keyValuePair in this._localizedTexts)
			{
				keyValuePair.Value.SetValue(keyValuePair.Key);
			}
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x0056C354 File Offset: 0x0056A554
		private string[] GetLanguageFilesForCulture(GameCulture culture)
		{
			Assembly.GetExecutingAssembly();
			return Array.FindAll<string>(typeof(Program).Assembly.GetManifestResourceNames(), (string element) => element.StartsWith("Terraria.Localization.Content." + culture.CultureInfo.Name) && element.EndsWith(".json"));
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x0056C399 File Offset: 0x0056A599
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

		// Token: 0x060029CF RID: 10703 RVA: 0x0056C3CC File Offset: 0x0056A5CC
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

		// Token: 0x060029D0 RID: 10704 RVA: 0x0056C41D File Offset: 0x0056A61D
		private void LoadLanguage(GameCulture culture)
		{
			this.ActiveCulture = culture;
			this._textVariations.Clear();
			this.LoadFilesForCulture(culture);
			this.LoadFromContentSources();
			this.ProcessCopyCommandsInTexts();
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x0056C444 File Offset: 0x0056A644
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

		// Token: 0x060029D2 RID: 10706 RVA: 0x0056C4C4 File Offset: 0x0056A6C4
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

		// Token: 0x060029D3 RID: 10707 RVA: 0x0056C584 File Offset: 0x0056A784
		public void UseSources(List<IContentSource> sourcesFromLowestToHighest)
		{
			this._contentSources = sourcesFromLowestToHighest;
			this.ReloadLanguage(this.ActiveCulture);
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x0056C59C File Offset: 0x0056A79C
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

		// Token: 0x060029D5 RID: 10709 RVA: 0x0056C798 File Offset: 0x0056A998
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

		// Token: 0x060029D6 RID: 10710 RVA: 0x0056C8A0 File Offset: 0x0056AAA0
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

		// Token: 0x060029D7 RID: 10711 RVA: 0x0056C9C8 File Offset: 0x0056ABC8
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

		// Token: 0x060029D8 RID: 10712 RVA: 0x0056CA1C File Offset: 0x0056AC1C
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

		// Token: 0x060029D9 RID: 10713 RVA: 0x0056CA8C File Offset: 0x0056AC8C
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

		// Token: 0x060029DA RID: 10714 RVA: 0x0056CB60 File Offset: 0x0056AD60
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

		// Token: 0x060029DB RID: 10715 RVA: 0x0056CC28 File Offset: 0x0056AE28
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

		// Token: 0x060029DC RID: 10716 RVA: 0x0056CCA4 File Offset: 0x0056AEA4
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

		// Token: 0x060029DD RID: 10717 RVA: 0x0056CD8C File Offset: 0x0056AF8C
		public LocalizedText RandomFromCategory(string categoryName, UnifiedRandom random = null)
		{
			List<string> list;
			if (!this._categoryGroupedKeys.TryGetValue(categoryName, out list))
			{
				return new LocalizedText(categoryName + ".RANDOM", categoryName + ".RANDOM");
			}
			return this.GetText(categoryName + "." + list[(random ?? Main.rand).Next(list.Count)]);
		}

		// Token: 0x060029DE RID: 10718 RVA: 0x0056CDF4 File Offset: 0x0056AFF4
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

		// Token: 0x060029DF RID: 10719 RVA: 0x0056CE4E File Offset: 0x0056B04E
		public bool Exists(string key)
		{
			return this._localizedTexts.ContainsKey(key);
		}

		// Token: 0x060029E0 RID: 10720 RVA: 0x0056CE5C File Offset: 0x0056B05C
		public LocalizedText GetText(string key)
		{
			LocalizedText result;
			if (this._localizedTexts.TryGetValue(key, out result))
			{
				return result;
			}
			return this._localizedTexts[key] = new LocalizedText(key, key);
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x0056CE94 File Offset: 0x0056B094
		public string GetTextValue(string key)
		{
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				return localizedText.Value;
			}
			return key;
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x0056CEBC File Offset: 0x0056B0BC
		public string GetTextValue(string key, object arg0)
		{
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				return localizedText.Format(arg0);
			}
			return key;
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x0056CEE4 File Offset: 0x0056B0E4
		public string GetTextValue(string key, object arg0, object arg1)
		{
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				return localizedText.Format(arg0, arg1);
			}
			return key;
		}

		// Token: 0x060029E4 RID: 10724 RVA: 0x0056CF0C File Offset: 0x0056B10C
		public string GetTextValue(string key, object arg0, object arg1, object arg2)
		{
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				return localizedText.Format(arg0, arg1, arg2);
			}
			return key;
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x0056CF38 File Offset: 0x0056B138
		public string GetTextValue(string key, params object[] args)
		{
			LocalizedText localizedText;
			if (this._localizedTexts.TryGetValue(key, out localizedText))
			{
				return localizedText.Format(args);
			}
			return key;
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x0056CF60 File Offset: 0x0056B160
		private void AddVariant(string key, string variant, string value)
		{
			Dictionary<string, string> dictionary;
			if (!this._textVariations.TryGetValue(key, out dictionary))
			{
				dictionary = (this._textVariations[key] = new Dictionary<string, string>());
			}
			dictionary[variant] = value;
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x0056CF98 File Offset: 0x0056B198
		public bool TryGetVariation(string key, string variant, out string value)
		{
			value = null;
			Dictionary<string, string> dictionary;
			return this._textVariations.TryGetValue(key, out dictionary) && dictionary.TryGetValue(variant, out value);
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x0056CFC2 File Offset: 0x0056B1C2
		public void SetFallbackCulture(GameCulture culture)
		{
			this._fallbackCulture = culture;
		}

		// Token: 0x04002100 RID: 8448
		public static LanguageManager Instance = new LanguageManager();

		// Token: 0x04002103 RID: 8451
		private readonly Dictionary<string, LocalizedText> _localizedTexts = new Dictionary<string, LocalizedText>();

		// Token: 0x04002104 RID: 8452
		private readonly Dictionary<string, List<string>> _categoryGroupedKeys = new Dictionary<string, List<string>>();

		// Token: 0x04002105 RID: 8453
		private readonly Dictionary<string, Dictionary<string, string>> _textVariations = new Dictionary<string, Dictionary<string, string>>();

		// Token: 0x04002106 RID: 8454
		private GameCulture _fallbackCulture = GameCulture.DefaultCulture;

		// Token: 0x04002107 RID: 8455
		private List<IContentSource> _contentSources = new List<IContentSource>();

		// Token: 0x04002108 RID: 8456
		public const char VariationSeparatorSign = '$';
	}
}
