using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200017D RID: 381
	[ContentTypeSerializer]
	internal class CurveKeySerializer : MathTypeSerializer<CurveKey>
	{
		// Token: 0x060008AD RID: 2221 RVA: 0x0002B5DC File Offset: 0x0002A9DC
		protected internal override void Serialize(IntermediateWriter output, CurveKey value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			MathTypeSerializer<CurveKey>.WritePart(output, value.Position);
			MathTypeSerializer<CurveKey>.WritePart(output, value.Value);
			MathTypeSerializer<CurveKey>.WritePart(output, value.TangentIn);
			MathTypeSerializer<CurveKey>.WritePart(output, value.TangentOut);
			output.Xml.WriteString(value.Continuity.ToString());
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0002B658 File Offset: 0x0002AA58
		protected internal override CurveKey Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			float position = MathTypeSerializer<CurveKey>.ReadSingle(input);
			float value = MathTypeSerializer<CurveKey>.ReadSingle(input);
			float tangentIn = MathTypeSerializer<CurveKey>.ReadSingle(input);
			float tangentOut = MathTypeSerializer<CurveKey>.ReadSingle(input);
			CurveContinuity continuity = (CurveContinuity)Enum.Parse(typeof(CurveContinuity), input.ReadString());
			return new CurveKey(position, value, tangentIn, tangentOut, continuity);
		}
	}
}
