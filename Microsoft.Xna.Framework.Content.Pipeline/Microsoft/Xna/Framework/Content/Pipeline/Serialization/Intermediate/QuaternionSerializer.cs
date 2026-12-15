using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000179 RID: 377
	[ContentTypeSerializer]
	internal class QuaternionSerializer : MathTypeSerializer<Quaternion>
	{
		// Token: 0x060008A1 RID: 2209 RVA: 0x0002B264 File Offset: 0x0002A664
		protected internal override void Serialize(IntermediateWriter output, Quaternion value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			MathTypeSerializer<Quaternion>.WritePart(output, value.X);
			MathTypeSerializer<Quaternion>.WritePart(output, value.Y);
			MathTypeSerializer<Quaternion>.WritePart(output, value.Z);
			MathTypeSerializer<Quaternion>.WriteLast(output, value.W);
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0002B2B4 File Offset: 0x0002A6B4
		protected internal override Quaternion Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return new Quaternion
			{
				X = MathTypeSerializer<Quaternion>.ReadSingle(input),
				Y = MathTypeSerializer<Quaternion>.ReadSingle(input),
				Z = MathTypeSerializer<Quaternion>.ReadSingle(input),
				W = MathTypeSerializer<Quaternion>.ReadSingle(input)
			};
		}
	}
}
