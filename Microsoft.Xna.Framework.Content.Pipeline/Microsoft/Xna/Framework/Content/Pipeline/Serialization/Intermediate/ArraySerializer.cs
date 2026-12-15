using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200016C RID: 364
	internal class ArraySerializer<T> : ContentTypeSerializer<T[]>
	{
		// Token: 0x06000873 RID: 2163 RVA: 0x0002A780 File Offset: 0x00029B80
		protected internal override void Initialize(IntermediateSerializer serializer)
		{
			this.arrayHelper = serializer.GetCollectionHelper(typeof(T[]));
			this.listHelper = serializer.GetCollectionHelper(typeof(List<T>));
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0002A7BC File Offset: 0x00029BBC
		protected internal override void Serialize(IntermediateWriter output, T[] value, ContentSerializerAttribute format)
		{
			this.arrayHelper.Serialize(output, format, value);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0002A7D8 File Offset: 0x00029BD8
		protected internal override T[] Deserialize(IntermediateReader input, ContentSerializerAttribute format, T[] existingInstance)
		{
			List<T> list = new List<T>();
			this.listHelper.Deserialize(input, format, list);
			return list.ToArray();
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0002A800 File Offset: 0x00029C00
		protected internal override void ScanChildren(IntermediateSerializer serializer, ContentTypeSerializer.ChildCallback callback, T[] value)
		{
			this.arrayHelper.ScanElements(callback, value);
		}

		// Token: 0x040003C4 RID: 964
		private CollectionHelper arrayHelper;

		// Token: 0x040003C5 RID: 965
		private CollectionHelper listHelper;
	}
}
