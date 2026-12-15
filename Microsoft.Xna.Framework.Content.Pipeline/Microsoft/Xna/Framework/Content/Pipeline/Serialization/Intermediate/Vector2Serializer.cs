using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000175 RID: 373
	[ContentTypeSerializer]
	internal class Vector2Serializer : MathTypeSerializer<Vector2>
	{
		// Token: 0x06000895 RID: 2197 RVA: 0x0002AE84 File Offset: 0x0002A284
		protected internal override void Serialize(IntermediateWriter output, Vector2 value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			MathTypeSerializer<Vector2>.WritePart(output, value.X);
			MathTypeSerializer<Vector2>.WriteLast(output, value.Y);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0002AEBC File Offset: 0x0002A2BC
		protected internal override Vector2 Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return new Vector2
			{
				X = MathTypeSerializer<Vector2>.ReadSingle(input),
				Y = MathTypeSerializer<Vector2>.ReadSingle(input)
			};
		}
	}
}
