using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000AD RID: 173
	[ContentTypeSerializer]
	internal class NamedValueDictionarySerializer<T> : CollectionSerializer<NamedValueDictionary<T>, KeyValuePair<string, T>>
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x00015A20 File Offset: 0x00014E20
		protected internal override void Serialize(IntermediateWriter output, NamedValueDictionary<T> value, ContentSerializerAttribute format)
		{
			ContentSerializerAttribute contentSerializerAttribute = new ContentSerializerAttribute();
			contentSerializerAttribute.FlattenContent = true;
			foreach (KeyValuePair<string, T> keyValuePair in value)
			{
				output.Xml.WriteStartElement(format.CollectionItemName);
				output.Xml.WriteAttributeString("Key", keyValuePair.Key);
				T value2 = keyValuePair.Value;
				Type type = value2.GetType();
				if (type != value.DefaultSerializerType)
				{
					output.Xml.WriteStartAttribute("Type");
					output.WriteTypeName(type);
					output.Xml.WriteEndAttribute();
				}
				ContentTypeSerializer typeSerializer = output.Serializer.GetTypeSerializer(type);
				output.WriteRawObject<T>(keyValuePair.Value, contentSerializerAttribute, typeSerializer);
				output.Xml.WriteEndElement();
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00015B18 File Offset: 0x00014F18
		protected internal override NamedValueDictionary<T> Deserialize(IntermediateReader input, ContentSerializerAttribute format, NamedValueDictionary<T> existingInstance)
		{
			ContentSerializerAttribute contentSerializerAttribute = new ContentSerializerAttribute();
			contentSerializerAttribute.ElementName = format.CollectionItemName;
			NamedValueDictionary<T> namedValueDictionary = existingInstance;
			if (namedValueDictionary == null)
			{
				namedValueDictionary = new NamedValueDictionary<T>();
			}
			while (input.MoveToElement(format.CollectionItemName))
			{
				string attribute = input.Xml.GetAttribute("Key");
				if (string.IsNullOrEmpty(attribute))
				{
					throw input.CreateInvalidContentException(Resources.MissingAttribute, new object[]
					{
						"Key"
					});
				}
				Type type;
				if (input.Xml.MoveToAttribute("Type"))
				{
					type = input.ReadTypeName();
					if (!typeof(T).IsAssignableFrom(type))
					{
						throw input.CreateInvalidContentException(Resources.WrongXmlType, new object[]
						{
							typeof(T),
							type
						});
					}
					input.Xml.MoveToElement();
				}
				else
				{
					type = namedValueDictionary.DefaultSerializerType;
				}
				ContentTypeSerializer typeSerializer = input.Serializer.GetTypeSerializer(type);
				T value = input.ReadRawObject<T>(contentSerializerAttribute, typeSerializer);
				namedValueDictionary.Add(attribute, value);
			}
			return namedValueDictionary;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00015C20 File Offset: 0x00015020
		protected internal override void ScanChildren(IntermediateSerializer serializer, ContentTypeSerializer.ChildCallback callback, NamedValueDictionary<T> value)
		{
			ContentTypeSerializer typeSerializer = serializer.GetTypeSerializer(value.DefaultSerializerType);
			foreach (T t in value.Values)
			{
				callback(typeSerializer, t);
			}
		}
	}
}
