using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020005F0 RID: 1520
	internal class KeybindsMenuShader : ChromaShader
	{
		// Token: 0x060033E7 RID: 13287 RVA: 0x005DADB4 File Offset: 0x005D8FB4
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

		// Token: 0x0400644B RID: 25675
		private static Vector4 _baseColor = new Color(20, 20, 20, 245).ToVector4();
	}
}
