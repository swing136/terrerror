using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020006FD RID: 1789
	public class BrainShader : ChromaShader
	{
		// Token: 0x06003DC2 RID: 15810 RVA: 0x0062A3B9 File Offset: 0x006285B9
		public BrainShader(Color brainColor, Color veinColor)
		{
			this._brainColor = brainColor.ToVector4();
			this._veinColor = veinColor.ToVector4();
		}

		// Token: 0x06003DC3 RID: 15811 RVA: 0x0062A3DC File Offset: 0x006285DC
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			Vector4 vector = Vector4.Lerp(this._brainColor, this._veinColor, Math.Max(0f, (float)Math.Sin((double)(time * 3f))));
			for (int i = 0; i < fragment.Count; i++)
			{
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x06003DC4 RID: 15812 RVA: 0x0062A430 File Offset: 0x00628630
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			new Vector2(1.6f, 0.5f);
			Vector4 value = Vector4.Lerp(this._brainColor, this._veinColor, Math.Max(0f, (float)Math.Sin((double)(time * 3f))) * 0.5f + 0.5f);
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = this._brainColor;
				float num = NoiseHelper.GetDynamicNoise(canvasPositionOfIndex * 0.15f + new Vector2(time * 0.002f), time * 0.03f);
				num = (float)Math.Sin((double)(num * 10f)) * 0.5f + 0.5f;
				num = Math.Max(0f, 1f - 5f * num);
				vector = Vector4.Lerp(vector, value, num);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x04006B9A RID: 27546
		private readonly Vector4 _brainColor;

		// Token: 0x04006B9B RID: 27547
		private readonly Vector4 _veinColor;
	}
}
