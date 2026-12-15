using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200012A RID: 298
	internal class ContentTypeWriterFactory : TypeHandlerFactory<ContentTypeWriter>
	{
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00025F9C File Offset: 0x0002539C
		protected override Type AttributeType
		{
			get
			{
				return typeof(ContentTypeWriterAttribute);
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00025FB4 File Offset: 0x000253B4
		protected override Type GenericType
		{
			get
			{
				return typeof(ContentTypeWriter<>);
			}
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00025FCC File Offset: 0x000253CC
		public ContentTypeWriter CreateWriter(Type type)
		{
			ContentTypeWriter contentTypeWriter = base.CreateHandler(type);
			if (contentTypeWriter != null)
			{
				return contentTypeWriter;
			}
			if (type.IsArray)
			{
				return ContentTypeWriterFactory.CreateArrayWriter(type);
			}
			if (type.IsEnum)
			{
				return ContentTypeWriterFactory.CreateGenericWriter(typeof(EnumWriter<>), type);
			}
			return new ReflectiveWriter(type);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00026014 File Offset: 0x00025414
		private static ContentTypeWriter CreateArrayWriter(Type type)
		{
			if (type.GetArrayRank() != 1)
			{
				throw new RankException(Resources.CantSerializeMultidimensionalArrays);
			}
			return ContentTypeWriterFactory.CreateGenericWriter(typeof(ArrayWriter<>), type.GetElementType());
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0002604C File Offset: 0x0002544C
		private static ContentTypeWriter CreateGenericWriter(Type genericType, Type genericArgument)
		{
			Type type = genericType.MakeGenericType(new Type[]
			{
				genericArgument
			});
			return (ContentTypeWriter)Activator.CreateInstance(type);
		}
	}
}
