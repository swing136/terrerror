using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000110 RID: 272
	[ContentTypeSerializer]
	internal class ModelBoneContentCollectionSerializer : ContentTypeSerializer<ModelBoneContentCollection>
	{
		// Token: 0x060006A0 RID: 1696 RVA: 0x00022E64 File Offset: 0x00022264
		public ModelBoneContentCollectionSerializer()
		{
			this.elementFormat = new ContentSerializerAttribute();
			this.elementFormat.ElementName = "Bone";
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00022E94 File Offset: 0x00022294
		protected internal override void Serialize(IntermediateWriter output, ModelBoneContentCollection value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			foreach (ModelBoneContent value2 in value)
			{
				output.WriteSharedResource<ModelBoneContent>(value2, this.elementFormat);
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00022EFC File Offset: 0x000222FC
		protected internal override ModelBoneContentCollection Deserialize(IntermediateReader input, ContentSerializerAttribute format, ModelBoneContentCollection existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			List<ModelBoneContent> collection = new List<ModelBoneContent>();
			while (input.MoveToElement(this.elementFormat.ElementName))
			{
				int index = collection.Count;
				collection.Add(null);
				input.ReadSharedResource<ModelBoneContent>(this.elementFormat, delegate(ModelBoneContent element)
				{
					collection[index] = element;
				});
			}
			return new ModelBoneContentCollection(collection);
		}

		// Token: 0x04000337 RID: 823
		private ContentSerializerAttribute elementFormat;
	}
}
