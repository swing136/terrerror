using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000747 RID: 1863
	public class SandstormShader : ChromaShader
	{
		// Token: 0x06003EC9 RID: 16073 RVA: 0x0062FB5C File Offset: 0x0062DD5C
		[RgbProcessor(new EffectDetailLevel[]
		{
			0,
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			if (quality == null)
			{
				time *= 0.25f;
			}
			for (int i = 0; i < fragment.Count; i++)
			{
				float staticNoise = NoiseHelper.GetStaticNoise(fragment.GetCanvasPositionOfIndex(i) * 0.3f + new Vector2(time, -time) * 0.5f);
				Vector4 vector = Vector4.Lerp(this._backColor, this._frontColor, staticNoise);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x04006C83 RID: 27779
		private readonly Vector4 _backColor = new Vector4(0.2f, 0f, 0f, 1f);

		// Token: 0x04006C84 RID: 27780
		private readonly Vector4 _frontColor = new Vector4(1f, 0.5f, 0f, 1f);
	}
}
