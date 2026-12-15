using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000162 RID: 354
	internal class CollectionHelper
	{
		// Token: 0x06000811 RID: 2065 RVA: 0x00028154 File Offset: 0x00027554
		internal CollectionHelper(IntermediateSerializer serializer, Type type)
		{
			this.targetType = type;
			Type type2 = CollectionUtils.CollectionElementType(type, false);
			if (type2 == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.NotACollectionType, new object[]
				{
					type
				}));
			}
			this.contentSerializer = serializer.GetTypeSerializer(type2);
			Type type3 = typeof(ICollection<>).MakeGenericType(new Type[]
			{
				type2
			});
			this.countPropertyGetter = ReflectionEmitUtils.GenerateGetter(type3.GetProperty("Count"));
			this.addToCollection = ReflectionEmitUtils.GenerateAddToCollection(type3, type2);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x000281EC File Offset: 0x000275EC
		public void Serialize(IntermediateWriter output, ContentSerializerAttribute format, object collection)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			this.ValidateCollectionType(collection);
			IEnumerable enumerable = (IEnumerable)collection;
			if (this.contentSerializer is IXmlListItemSerializer)
			{
				ContentSerializerAttribute contentSerializerAttribute = new ContentSerializerAttribute();
				contentSerializerAttribute.FlattenContent = true;
				bool flag = true;
				using (IEnumerator enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object value = enumerator.Current;
						if (flag)
						{
							flag = false;
						}
						else
						{
							output.Xml.WriteWhitespace(" ");
						}
						output.WriteRawObject<object>(value, contentSerializerAttribute, this.contentSerializer);
					}
					return;
				}
			}
			ContentSerializerAttribute contentSerializerAttribute2 = new ContentSerializerAttribute();
			contentSerializerAttribute2.ElementName = format.CollectionItemName;
			foreach (object value2 in enumerable)
			{
				output.WriteObject<object>(value2, contentSerializerAttribute2, this.contentSerializer);
			}
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00028320 File Offset: 0x00027720
		public void Deserialize(IntermediateReader input, ContentSerializerAttribute format, object collection)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			this.ValidateCollectionType(collection);
			IXmlListItemSerializer xmlListItemSerializer = this.contentSerializer as IXmlListItemSerializer;
			if (xmlListItemSerializer != null)
			{
				XmlListReader xmlListReader = new XmlListReader(input);
				while (!xmlListReader.AtEnd)
				{
					this.addToCollection(collection, xmlListItemSerializer.Deserialize(xmlListReader));
				}
				return;
			}
			ContentSerializerAttribute contentSerializerAttribute = new ContentSerializerAttribute();
			contentSerializerAttribute.ElementName = format.CollectionItemName;
			while (input.MoveToElement(format.CollectionItemName))
			{
				this.addToCollection(collection, input.ReadObject<object>(contentSerializerAttribute, this.contentSerializer));
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x000283C0 File Offset: 0x000277C0
		public bool ObjectIsEmpty(object collection)
		{
			return (int)this.countPropertyGetter(collection) == 0;
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x000283E4 File Offset: 0x000277E4
		public void ScanElements(ContentTypeSerializer.ChildCallback callback, object collection)
		{
			this.ValidateCollectionType(collection);
			IEnumerable enumerable = (IEnumerable)collection;
			foreach (object obj in enumerable)
			{
				if (obj != null)
				{
					callback(this.contentSerializer, obj);
				}
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00028458 File Offset: 0x00027858
		private void ValidateCollectionType(object collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			if (!this.targetType.IsAssignableFrom(collection.GetType()))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WrongArgumentType, new object[]
				{
					this.targetType,
					collection.GetType()
				}));
			}
		}

		// Token: 0x04000395 RID: 917
		private Type targetType;

		// Token: 0x04000396 RID: 918
		private ContentTypeSerializer contentSerializer;

		// Token: 0x04000397 RID: 919
		private ReflectionEmitUtils.GetterMethod countPropertyGetter;

		// Token: 0x04000398 RID: 920
		private ReflectionEmitUtils.SetterMethod addToCollection;
	}
}
