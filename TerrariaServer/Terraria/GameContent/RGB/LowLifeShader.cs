using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000742 RID: 1858
	public class LowLifeShader : ChromaShader
	{
		// Token: 0x06003EB1 RID: 16049 RVA: 0x0062F2B8 File Offset: 0x0062D4B8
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

		// Token: 0x04006C74 RID: 27764
		private static Vector4 _baseColor = new Color(40, 0, 8, 255).ToVector4();
	}
}
