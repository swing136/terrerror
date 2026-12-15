using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200017E RID: 382
	[ContentTypeSerializer]
	internal class BoundingFrustumSerializer : ContentTypeSerializer<BoundingFrustum>
	{
		// Token: 0x060008B0 RID: 2224 RVA: 0x0002B6CC File Offset: 0x0002AACC
		static BoundingFrustumSerializer()
		{
			BoundingFrustumSerializer.matrixFormat.ElementName = "Matrix";
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0002B6F4 File Offset: 0x0002AAF4
		protected internal override void Serialize(IntermediateWriter output, BoundingFrustum value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.WriteObject<Matrix>(value.Matrix, BoundingFrustumSerializer.matrixFormat);
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0002B720 File Offset: 0x0002AB20
		protected internal override BoundingFrustum Deserialize(IntermediateReader input, ContentSerializerAttribute format, BoundingFrustum existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			return new BoundingFrustum(input.ReadObject<Matrix>(BoundingFrustumSerializer.matrixFormat));
		}

		// Token: 0x040003CB RID: 971
		private static ContentSerializerAttribute matrixFormat = new ContentSerializerAttribute();
	}
}
