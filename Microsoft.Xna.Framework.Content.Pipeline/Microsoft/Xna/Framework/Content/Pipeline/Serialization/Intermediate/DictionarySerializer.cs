using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200016F RID: 367
	[ContentTypeSerializer]
	internal class DictionarySerializer<Key, Value> : CollectionSerializer<Dictionary<Key, Value>, KeyValuePair<Key, Value>>
	{
		// Token: 0x0600087E RID: 2174 RVA: 0x0002A95C File Offset: 0x00029D5C
		protected internal override void Initialize(IntermediateSerializer serializer)
		{
			this.keySerializer = serializer.GetTypeSerializer(typeof(Key));
			this.valueSerializer = serializer.GetTypeSerializer(typeof(Value));
			this.keyFormat = new ContentSerializerAttribute();
			this.valueFormat = new ContentSerializerAttribute();
			this.keyFormat.ElementName = "Key";
			this.valueFormat.ElementName = "Value";
			this.keyFormat.AllowNull = false;
			if (typeof(Value).IsValueType)
			{
				this.valueFormat.AllowNull = false;
			}
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0002A9F4 File Offset: 0x00029DF4
		protected internal override void Serialize(IntermediateWriter output, Dictionary<Key, Value> value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			foreach (KeyValuePair<Key, Value> keyValuePair in value)
			{
				output.Xml.WriteStartElement(format.CollectionItemName);
				output.WriteObject<Key>(keyValuePair.Key, this.keyFormat, this.keySerializer);
				output.WriteObject<Value>(keyValuePair.Value, this.valueFormat, this.valueSerializer);
				output.Xml.WriteEndElement();
			}
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0002AAC0 File Offset: 0x00029EC0
		protected internal override Dictionary<Key, Value> Deserialize(IntermediateReader input, ContentSerializerAttribute format, Dictionary<Key, Value> existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			Dictionary<Key, Value> dictionary = existingInstance;
			if (dictionary == null)
			{
				dictionary = new Dictionary<Key, Value>();
			}
			while (input.MoveToElement(format.CollectionItemName))
			{
				input.Xml.ReadStartElement();
				Key key = input.ReadObject<Key>(this.keyFormat, this.keySerializer);
				Value value = input.ReadObject<Value>(this.valueFormat, this.valueSerializer);
				dictionary.Add(key, value);
				input.Xml.ReadEndElement();
			}
			return dictionary;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0002AB4C File Offset: 0x00029F4C
		protected internal override void ScanChildren(IntermediateSerializer serializer, ContentTypeSerializer.ChildCallback callback, Dictionary<Key, Value> value)
		{
			foreach (KeyValuePair<Key, Value> keyValuePair in value)
			{
				callback(this.keySerializer, keyValuePair.Key);
				callback(this.valueSerializer, keyValuePair.Value);
			}
		}

		// Token: 0x040003C6 RID: 966
		private ContentTypeSerializer keySerializer;

		// Token: 0x040003C7 RID: 967
		private ContentTypeSerializer valueSerializer;

		// Token: 0x040003C8 RID: 968
		private ContentSerializerAttribute keyFormat;

		// Token: 0x040003C9 RID: 969
		private ContentSerializerAttribute valueFormat;
	}
}
