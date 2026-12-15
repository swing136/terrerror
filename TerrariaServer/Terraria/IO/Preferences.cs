using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;
using Newtonsoft.Json.Linq;
using Terraria.Localization;

namespace Terraria.IO
{
	// Token: 0x02000342 RID: 834
	public class Preferences
	{
		// Token: 0x14000041 RID: 65
		// (add) Token: 0x060025F6 RID: 9718 RVA: 0x00538354 File Offset: 0x00536554
		// (remove) Token: 0x060025F7 RID: 9719 RVA: 0x0053838C File Offset: 0x0053658C
		public event Action<Preferences> OnSave;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x060025F8 RID: 9720 RVA: 0x005383C4 File Offset: 0x005365C4
		// (remove) Token: 0x060025F9 RID: 9721 RVA: 0x005383FC File Offset: 0x005365FC
		public event Action<Preferences> OnLoad;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x060025FA RID: 9722 RVA: 0x00538434 File Offset: 0x00536634
		// (remove) Token: 0x060025FB RID: 9723 RVA: 0x0053846C File Offset: 0x0053666C
		public event Preferences.TextProcessAction OnProcessText;

		// Token: 0x060025FC RID: 9724 RVA: 0x005384A4 File Offset: 0x005366A4
		public Preferences(string path, bool parseAllTypes = false, bool useBson = false)
		{
			this._path = path;
			this.UseBson = useBson;
			if (parseAllTypes)
			{
				this._serializerSettings = new JsonSerializerSettings
				{
					TypeNameHandling = 4,
					MetadataPropertyHandling = 1,
					Formatting = 1
				};
				return;
			}
			this._serializerSettings = new JsonSerializerSettings
			{
				Formatting = 1
			};
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x00538514 File Offset: 0x00536714
		public bool Load()
		{
			object @lock = this._lock;
			bool result;
			lock (@lock)
			{
				if (!File.Exists(this._path))
				{
					result = false;
				}
				else
				{
					try
					{
						if (!this.UseBson)
						{
							string text = File.ReadAllText(this._path);
							this._data = JsonConvert.DeserializeObject<Dictionary<string, object>>(text, this._serializerSettings);
						}
						else
						{
							using (FileStream fileStream = File.OpenRead(this._path))
							{
								using (BsonReader bsonReader = new BsonReader(fileStream))
								{
									JsonSerializer jsonSerializer = JsonSerializer.Create(this._serializerSettings);
									this._data = jsonSerializer.Deserialize<Dictionary<string, object>>(bsonReader);
								}
							}
						}
						if (this._data == null)
						{
							this._data = new Dictionary<string, object>();
						}
						if (this.OnLoad != null)
						{
							this.OnLoad(this);
						}
						result = true;
					}
					catch (Exception)
					{
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x0053862C File Offset: 0x0053682C
		public bool Save(bool canCreateFile = true)
		{
			object @lock = this._lock;
			bool result;
			lock (@lock)
			{
				try
				{
					if (this.OnSave != null)
					{
						this.OnSave(this);
					}
					if (!canCreateFile && !File.Exists(this._path))
					{
						return false;
					}
					Directory.GetParent(this._path).Create();
					if (File.Exists(this._path))
					{
						File.SetAttributes(this._path, FileAttributes.Normal);
					}
					if (!this.UseBson)
					{
						string contents = JsonConvert.SerializeObject(this._data, this._serializerSettings);
						if (this.OnProcessText != null)
						{
							this.OnProcessText(ref contents);
						}
						File.WriteAllText(this._path, contents);
						File.SetAttributes(this._path, FileAttributes.Normal);
					}
					else
					{
						using (FileStream fileStream = File.Create(this._path))
						{
							using (BsonWriter bsonWriter = new BsonWriter(fileStream))
							{
								File.SetAttributes(this._path, FileAttributes.Normal);
								JsonSerializer.Create(this._serializerSettings).Serialize(bsonWriter, this._data);
							}
						}
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine(Language.GetTextValue("Error.UnableToWritePreferences", this._path));
					Console.WriteLine(ex.ToString());
					return false;
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x005387E4 File Offset: 0x005369E4
		public void Clear()
		{
			this._data.Clear();
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x005387F4 File Offset: 0x005369F4
		public void Put(string name, object value)
		{
			object @lock = this._lock;
			lock (@lock)
			{
				this._data[name] = value;
				if (this.AutoSave)
				{
					this.Save(true);
				}
			}
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x0053884C File Offset: 0x00536A4C
		public bool Contains(string name)
		{
			object @lock = this._lock;
			bool result;
			lock (@lock)
			{
				result = this._data.ContainsKey(name);
			}
			return result;
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x00538894 File Offset: 0x00536A94
		public T Get<T>(string name, T defaultValue)
		{
			object @lock = this._lock;
			T result;
			lock (@lock)
			{
				try
				{
					object obj;
					if (this._data.TryGetValue(name, out obj))
					{
						if (obj is T)
						{
							result = (T)((object)obj);
						}
						else if (obj is JObject)
						{
							result = JsonConvert.DeserializeObject<T>(((JObject)obj).ToString());
						}
						else if (typeof(T).IsEnum)
						{
							result = (T)((object)Convert.ChangeType(obj, Enum.GetUnderlyingType(typeof(T))));
						}
						else
						{
							result = (T)((object)Convert.ChangeType(obj, typeof(T)));
						}
					}
					else
					{
						result = defaultValue;
					}
				}
				catch
				{
					result = defaultValue;
				}
			}
			return result;
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x00538964 File Offset: 0x00536B64
		public void Get<T>(string name, ref T currentValue)
		{
			currentValue = this.Get<T>(name, currentValue);
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x00538979 File Offset: 0x00536B79
		public List<string> GetAllKeys()
		{
			return this._data.Keys.ToList<string>();
		}

		// Token: 0x04001E45 RID: 7749
		private Dictionary<string, object> _data = new Dictionary<string, object>();

		// Token: 0x04001E46 RID: 7750
		private readonly string _path;

		// Token: 0x04001E47 RID: 7751
		private readonly JsonSerializerSettings _serializerSettings;

		// Token: 0x04001E48 RID: 7752
		public readonly bool UseBson;

		// Token: 0x04001E49 RID: 7753
		private readonly object _lock = new object();

		// Token: 0x04001E4A RID: 7754
		public bool AutoSave;

		// Token: 0x02000343 RID: 835
		// (Invoke) Token: 0x06002606 RID: 9734
		public delegate void TextProcessAction(ref string text);
	}
}
