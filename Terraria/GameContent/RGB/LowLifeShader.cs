using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020005F1 RID: 1521
	public class LowLifeShader : ChromaShader
	{
		// Token: 0x060033EA RID: 13290 RVA: 0x005DAE40 File Offset: 0x005D9040
		[RgbProcessor(new EffectDetailLevel[]
		{
			0,
			1
		}, IsTransparent = true)]
		private void ProcessAnyDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			float scaleFactor = (float)Math.Cos((double)(time * 3.1415927f)) * 0.3f + 0.7f;
			Vector4 vector = LowLifeShader._baseColor * scaleFactor;
			vector.W = LowLifeShader._baseColor.W;
			for (int i = 0; i < fragment.Count; i++)
			{
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x0400644C RID: 25676
		private static Vector4 _baseColor = new Color(40, 0, 8, 255).ToVector4();
	}
}
