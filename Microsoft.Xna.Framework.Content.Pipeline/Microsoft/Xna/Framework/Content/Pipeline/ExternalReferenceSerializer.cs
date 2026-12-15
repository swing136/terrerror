using System;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000AA RID: 170
	[ContentTypeSerializer]
	internal class ExternalReferenceSerializer<T> : ContentTypeSerializer<ExternalReference<T>>
	{
		// Token: 0x06000387 RID: 903 RVA: 0x00015664 File Offset: 0x00014A64
		protected internal override void Initialize(IntermediateSerializer serializer)
		{
			this.baseSerializer = serializer.GetTypeSerializer(typeof(ExternalReference<T>).BaseType);
			this.baseFormat = new ContentSerializerAttribute();
			this.baseFormat.FlattenContent = true;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000156A4 File Offset: 0x00014AA4
		protected internal override void Serialize(IntermediateWriter output, ExternalReference<T> value, ContentSerializerAttribute format)
		{
			output.WriteRawObject<ExternalReference<T>>(value, this.baseFormat, this.baseSerializer);
			output.WriteExternalReference<T>(value);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000156CC File Offset: 0x00014ACC
		protected internal override ExternalReference<T> Deserialize(IntermediateReader input, ContentSerializerAttribute format, ExternalReference<T> existingInstance)
		{
			ExternalReference<T> externalReference = existingInstance;
			if (externalReference == null)
			{
				externalReference = new ExternalReference<T>();
			}
			input.ReadRawObject<ExternalReference<T>>(this.baseFormat, this.baseSerializer, externalReference);
			input.ReadExternalReference<T>(externalReference);
			return externalReference;
		}

		// Token: 0x0400023D RID: 573
		private ContentTypeSerializer baseSerializer;

		// Token: 0x0400023E RID: 574
		private ContentSerializerAttribute baseFormat;
	}
}
