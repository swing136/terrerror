using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020005E4 RID: 1508
	public class BlizzardShader : ChromaShader
	{
		// Token: 0x060033C6 RID: 13254 RVA: 0x005D9C1C File Offset: 0x005D7E1C
		public BlizzardShader(Vector4 frontColor, Vector4 backColor, float panSpeedX, float panSpeedY)
		{
			this._frontColor = frontColor;
			this._backColor = backColor;
			this._timeScaleX = panSpeedX;
			this._timeScaleY = panSpeedY;
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x005D9C8C File Offset: 0x005D7E8C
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
				float staticNoise = NoiseHelper.GetStaticNoise(fragment.GetCanvasPositionOfIndex(i) * new Vector2(0.2f, 0.4f) + new Vector2(time * this._timeScaleX, time * this._timeScaleY));
				Vector4 vector = Vector4.Lerp(this._backColor, this._frontColor, staticNoise * staticNoise);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x04006420 RID: 25632
		private readonly Vector4 _backColor = new Vector4(0.1f, 0.1f, 0.3f, 1f);

		// Token: 0x04006421 RID: 25633
		private readonly Vector4 _frontColor = new Vector4(1f, 1f, 1f, 1f);

		// Token: 0x04006422 RID: 25634
		private readonly float _timeScaleX;

		// Token: 0x04006423 RID: 25635
		private readonly float _timeScaleY;
	}
}
