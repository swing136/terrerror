using System;
using System.Collections;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200016E RID: 366
	internal class ContentTypeSerializerFactory : TypeHandlerFactory<ContentTypeSerializer>
	{
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0002A844 File Offset: 0x00029C44
		protected override Type AttributeType
		{
			get
			{
				return typeof(ContentTypeSerializerAttribute);
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x0002A85C File Offset: 0x00029C5C
		protected override Type GenericType
		{
			get
			{
				return typeof(ContentTypeSerializer<>);
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0002A874 File Offset: 0x00029C74
		public ContentTypeSerializer CreateSerializer(Type type)
		{
			ContentTypeSerializer contentTypeSerializer = base.CreateHandler(type);
			if (contentTypeSerializer != null)
			{
				return contentTypeSerializer;
			}
			if (type.IsArray)
			{
				return ContentTypeSerializerFactory.InstantiateArraySerializer(type);
			}
			if (type.IsEnum)
			{
				return new EnumSerializer(type);
			}
			if (typeof(IDictionary).IsAssignableFrom(type) && !CollectionUtils.IsCollection(type, true))
			{
				return new NonGenericIDictionarySerializer(type);
			}
			if (typeof(IList).IsAssignableFrom(type) && !CollectionUtils.IsCollection(type, true))
			{
				return new NonGenericIListSerializer(type);
			}
			return new ReflectiveSerializer(type);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0002A8F8 File Offset: 0x00029CF8
		private static ContentTypeSerializer InstantiateArraySerializer(Type type)
		{
			if (type.GetArrayRank() != 1)
			{
				throw new RankException(Resources.CantSerializeMultidimensionalArrays);
			}
			Type type2 = typeof(ArraySerializer<>).MakeGenericType(new Type[]
			{
				type.GetElementType()
			});
			return (ContentTypeSerializer)Activator.CreateInstance(type2);
		}
	}
}
