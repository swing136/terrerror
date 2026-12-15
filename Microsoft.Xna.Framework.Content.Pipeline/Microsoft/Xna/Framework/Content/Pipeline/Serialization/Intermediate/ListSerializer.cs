using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000171 RID: 369
	[ContentTypeSerializer]
	internal class ListSerializer<T> : CollectionSerializer<List<T>, T>
	{
		// Token: 0x06000886 RID: 2182 RVA: 0x0002ACE4 File Offset: 0x0002A0E4
		protected internal override void Initialize(IntermediateSerializer serializer)
		{
			this.collectionHelper = serializer.GetCollectionHelper(typeof(List<T>));
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0002AD08 File Offset: 0x0002A108
		protected internal override void Serialize(IntermediateWriter output, List<T> value, ContentSerializerAttribute format)
		{
			this.collectionHelper.Serialize(output, format, value);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0002AD24 File Offset: 0x0002A124
		protected internal override List<T> Deserialize(IntermediateReader input, ContentSerializerAttribute format, List<T> existingInstance)
		{
			List<T> list = existingInstance;
			if (list == null)
			{
				list = new List<T>();
			}
			this.collectionHelper.Deserialize(input, format, list);
			return list;
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0002AD4C File Offset: 0x0002A14C
		protected internal override void ScanChildren(IntermediateSerializer serializer, ContentTypeSerializer.ChildCallback callback, List<T> value)
		{
			this.collectionHelper.ScanElements(callback, value);
		}

		// Token: 0x040003CA RID: 970
		private CollectionHelper collectionHelper;
	}
}
