using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000176 RID: 374
	[ContentTypeSerializer]
	internal class Vector3Serializer : MathTypeSerializer<Vector3>
	{
		// Token: 0x06000898 RID: 2200 RVA: 0x0002AF10 File Offset: 0x0002A310
		protected internal override void Serialize(IntermediateWriter output, Vector3 value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			MathTypeSerializer<Vector3>.WritePart(output, value.X);
			MathTypeSerializer<Vector3>.WritePart(output, value.Y);
			MathTypeSerializer<Vector3>.WriteLast(output, value.Z);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0002AF54 File Offset: 0x0002A354
		protected internal override Vector3 Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return new Vector3
			{
				X = MathTypeSerializer<Vector3>.ReadSingle(input),
				Y = MathTypeSerializer<Vector3>.ReadSingle(input),
				Z = MathTypeSerializer<Vector3>.ReadSingle(input)
			};
		}
	}
}
