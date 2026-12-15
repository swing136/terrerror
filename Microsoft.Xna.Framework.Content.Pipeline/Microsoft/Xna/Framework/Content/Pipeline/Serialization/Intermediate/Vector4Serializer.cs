using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000177 RID: 375
	[ContentTypeSerializer]
	internal class Vector4Serializer : MathTypeSerializer<Vector4>
	{
		// Token: 0x0600089B RID: 2203 RVA: 0x0002AFB4 File Offset: 0x0002A3B4
		protected internal override void Serialize(IntermediateWriter output, Vector4 value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			MathTypeSerializer<Vector4>.WritePart(output, value.X);
			MathTypeSerializer<Vector4>.WritePart(output, value.Y);
			MathTypeSerializer<Vector4>.WritePart(output, value.Z);
			MathTypeSerializer<Vector4>.WriteLast(output, value.W);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0002B004 File Offset: 0x0002A404
		protected internal override Vector4 Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return new Vector4
			{
				X = MathTypeSerializer<Vector4>.ReadSingle(input),
				Y = MathTypeSerializer<Vector4>.ReadSingle(input),
				Z = MathTypeSerializer<Vector4>.ReadSingle(input),
				W = MathTypeSerializer<Vector4>.ReadSingle(input)
			};
		}
	}
}
