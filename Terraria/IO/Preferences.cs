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
	// Token: 0x0200011F RID: 287
	public class Preferences
	{
		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06001962 RID: 6498 RVA: 0x005005E8 File Offset: 0x004FE7E8
		// (remove) Token: 0x06001963 RID: 6499 RVA: 0x00500620 File Offset: 0x004FE820
		public event Action<Preferences> OnSave;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06001964 RID: 6500 RVA: 0x00500658 File Offset: 0x004FE858
		// (remove) Token: 0x06001965 RID: 6501 RVA: 0x00500690 File Offset: 0x004FE890
		public event Action<Preferences> OnLoad;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06001966 RID: 6502 RVA: 0x005006C8 File Offset: 0x004FE8C8
		// (remove) Token: 0x06001967 RID: 6503 RVA: 0x00500700 File Offset: 0x004FE900
		public event Preferences.TextProcessAction OnProcessText;

		// Token: 0x06001968 RID: 6504 RVA: 0x00500738 File Offset: 0x004FE938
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

		// Token: 0x06001969 RID: 6505 RVA: 0x005007A8 File Offset: 0x004FE9A8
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

		// Token: 0x0600196A RID: 6506 RVA: 0x005008C0 File Offset: 0x004FEAC0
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

		// Token: 0x0600196B RID: 6507 RVA: 0x00500A78 File Offset: 0x004FEC78
		public void Clear()
		{
			this._data.Clear();
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x00500A88 File Offset: 0x004FEC88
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

		// Token: 0x0600196D RID: 6509 RVA: 0x00500AE0 File Offset: 0x004FECE0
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

		// Token: 0x0600196E RID: 6510 RVA: 0x00500B28 File Offset: 0x004FED28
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

		// Token: 0x0600196F RID: 6511 RVA: 0x00500BF8 File Offset: 0x004FEDF8
		public void Get<T>(string name, ref T currentValue)
		{
			currentValue = this.Get<T>(name, currentValue);
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x00500C0D File Offset: 0x004FEE0D
		public List<string> GetAllKeys()
		{
			return this._data.Keys.ToList<string>();
		}

		// Token: 0x0400155C RID: 5468
		private Dictionary<string, object> _data = new Dictionary<string, object>();

		// Token: 0x0400155D RID: 5469
		private readonly string _path;

		// Token: 0x0400155E RID: 5470
		private readonly JsonSerializerSettings _serializerSettings;

		// Token: 0x0400155F RID: 5471
		public readonly bool UseBson;

		// Token: 0x04001560 RID: 5472
		private readonly object _lock = new object();

		// Token: 0x04001561 RID: 5473
		public bool AutoSave;

		// Token: 0x02000120 RID: 288
		// (Invoke) Token: 0x06001972 RID: 6514
		public delegate void TextProcessAction(ref string text);
	}
}
