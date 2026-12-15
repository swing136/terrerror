using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000741 RID: 1857
	internal class KeybindsMenuShader : ChromaShader
	{
		// Token: 0x06003EAE RID: 16046 RVA: 0x0062F22C File Offset: 0x0062D42C
		[RgbProcessor(new EffectDetailLevel[]
		{
			0,
			1
		}, IsTransparent = true)]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			float scaleFactor = (float)Math.Cos((double)(time * 1.5707964f)) * 0.2f + 0.8f;
			Vector4 vector = KeybindsMenuShader._baseColor * scaleFactor;
			vector.W = KeybindsMenuShader._baseColor.W;
			for (int i = 0; i < fragment.Count; i++)
			{
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x04006C73 RID: 27763
		private static Vector4 _baseColor = new Color(20, 20, 20, 245).ToVector4();
	}
}
