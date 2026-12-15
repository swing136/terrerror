using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200017A RID: 378
	[ContentTypeSerializer]
	internal class PlaneSerializer : MathTypeSerializer<Plane>
	{
		// Token: 0x060008A4 RID: 2212 RVA: 0x0002B320 File Offset: 0x0002A720
		protected internal override void Serialize(IntermediateWriter output, Plane value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			MathTypeSerializer<Plane>.WritePart(output, value.Normal.X);
			MathTypeSerializer<Plane>.WritePart(output, value.Normal.Y);
			MathTypeSerializer<Plane>.WritePart(output, value.Normal.Z);
			MathTypeSerializer<Plane>.WriteLast(output, value.D);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0002B380 File Offset: 0x0002A780
		protected internal override Plane Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			Plane result = default(Plane);
			result.Normal.X = MathTypeSerializer<Plane>.ReadSingle(input);
			result.Normal.Y = MathTypeSerializer<Plane>.ReadSingle(input);
			result.Normal.Z = MathTypeSerializer<Plane>.ReadSingle(input);
			result.D = MathTypeSerializer<Plane>.ReadSingle(input);
			return result;
		}
	}
}
