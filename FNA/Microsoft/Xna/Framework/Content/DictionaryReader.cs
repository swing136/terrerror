using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000114 RID: 276
	internal class DictionaryReader<TKey, TValue> : ContentTypeReader<Dictionary<TKey, TValue>>
	{
		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x00039C6D File Offset: 0x00037E6D
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x00039C78 File Offset: 0x00037E78
		protected internal override void Initialize(ContentTypeReaderManager manager)
		{
			this.keyType = typeof(TKey);
			this.valueType = typeof(TValue);
			this.keyReader = manager.GetTypeReader(this.keyType);
			this.valueReader = manager.GetTypeReader(this.valueType);
		}

		// Token: 0x06001738 RID: 5944 RVA: 0x00039CCC File Offset: 0x00037ECC
		protected internal override Dictionary<TKey, TValue> Read(ContentReader input, Dictionary<TKey, TValue> existingInstance)
		{
			int num = input.ReadInt32();
			Dictionary<TKey, TValue> dictionary = existingInstance;
			if (dictionary == null)
			{
				dictionary = new Dictionary<TKey, TValue>(num);
			}
			else
			{
				dictionary.Clear();
			}
			for (int i = 0; i < num; i++)
			{
				TKey key;
				if (this.keyType.IsValueType)
				{
					key = input.ReadObject<TKey>(this.keyReader);
				}
				else
				{
					int num2 = input.Read7BitEncodedInt();
					key = ((num2 > 0) ? input.ReadObject<TKey>(input.TypeReaders[num2 - 1]) : default(TKey));
				}
				TValue value;
				if (this.valueType.IsValueType)
				{
					value = input.ReadObject<TValue>(this.valueReader);
				}
				else
				{
					int num3 = input.Read7BitEncodedInt();
					value = ((num3 > 0) ? input.ReadObject<TValue>(input.TypeReaders[num3 - 1]) : default(TValue));
				}
				dictionary.Add(key, value);
			}
			return dictionary;
		}

		// Token: 0x04000AB7 RID: 2743
		private ContentTypeReader keyReader;

		// Token: 0x04000AB8 RID: 2744
		private ContentTypeReader valueReader;

		// Token: 0x04000AB9 RID: 2745
		private Type keyType;

		// Token: 0x04000ABA RID: 2746
		private Type valueType;
	}
}
