using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000186 RID: 390
	[ContentTypeSerializer]
	internal class ColorSerializer : PackedVectorSerializer32<Color>
	{
		// Token: 0x060008D1 RID: 2257 RVA: 0x0002BE8C File Offset: 0x0002B28C
		protected internal override void Serialize(IntermediateWriter output, Color value, ContentSerializerAttribute format)
		{
			base.Serialize(output, ColorSerializer.SwapBgra(value), format);
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0002BEA8 File Offset: 0x0002B2A8
		protected internal override Color Deserialize(XmlListReader input)
		{
			return ColorSerializer.SwapBgra(base.Deserialize(input));
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0002BEC4 File Offset: 0x0002B2C4
		private static Color SwapBgra(Color value)
		{
			uint packedValue = value.PackedValue;
			value.PackedValue = ((packedValue & 255U) << 16 | (packedValue & 16711680U) >> 16 | (packedValue & 4278255360U));
			return value;
		}
	}
}
