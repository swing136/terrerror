using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ReLogic.Reflection
{
	// Token: 0x02000008 RID: 8
	public class IdDictionary
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002348 File Offset: 0x00000548
		private IdDictionary(int count)
		{
			this.Count = count;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002362 File Offset: 0x00000562
		public bool TryGetName(int id, out string name)
		{
			return this._idToName.TryGetValue(id, out name);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002371 File Offset: 0x00000571
		public bool TryGetId(string name, out int id)
		{
			return this._nameToId.TryGetValue(name, out id);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002380 File Offset: 0x00000580
		public bool ContainsName(string name)
		{
			return this._nameToId.ContainsKey(name);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000238E File Offset: 0x0000058E
		public bool ContainsId(int id)
		{
			return this._idToName.ContainsKey(id);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000239C File Offset: 0x0000059C
		public string GetName(int id)
		{
			return this._idToName[id];
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000023AA File Offset: 0x000005AA
		public int GetId(string name)
		{
			return this._nameToId[name];
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000023B8 File Offset: 0x000005B8
		public void Add(string name, int id)
		{
			this._idToName.Add(id, name);
			this._nameToId.Add(name, id);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000023D4 File Offset: 0x000005D4
		public void Remove(string name)
		{
			this._idToName.Remove(this._nameToId[name]);
			this._nameToId.Remove(name);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000023FB File Offset: 0x000005FB
		public void Remove(int id)
		{
			this._nameToId.Remove(this._idToName[id]);
			this._idToName.Remove(id);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000024A0 File Offset: 0x000006A0
		public static IdDictionary Create(Type idClass, Type idType)
		{
			int count = int.MaxValue;
			FieldInfo fieldInfo = idClass.GetFields().FirstOrDefault((FieldInfo field) => field.Name == "Count");
			if (fieldInfo != null)
			{
				count = Convert.ToInt32(fieldInfo.GetValue(null));
			}
			IdDictionary dictionary = new IdDictionary(count);
			(from f in idClass.GetFields(BindingFlags.Static | BindingFlags.Public)
			where f.FieldType == idType
			select f).ToList<FieldInfo>().ForEach(delegate(FieldInfo field)
			{
				int num = Convert.ToInt32(field.GetValue(null));
				if (num < dictionary.Count)
				{
					dictionary._nameToId.Add(field.Name, num);
				}
			});
			dictionary._idToName = dictionary._nameToId.ToDictionary((KeyValuePair<string, int> kp) => kp.Value, (KeyValuePair<string, int> kp) => kp.Key);
			return dictionary;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002595 File Offset: 0x00000795
		public static IdDictionary Create<IdClass, IdType>()
		{
			return IdDictionary.Create(typeof(IdClass), typeof(IdType));
		}

		// Token: 0x0400000E RID: 14
		private Dictionary<string, int> _nameToId = new Dictionary<string, int>();

		// Token: 0x0400000F RID: 15
		private Dictionary<int, string> _idToName;

		// Token: 0x04000010 RID: 16
		public readonly int Count;
	}
}
