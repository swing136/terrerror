using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020005F2 RID: 1522
	public class MeteoriteShader : ChromaShader
	{
		// Token: 0x060033ED RID: 13293 RVA: 0x005DAEC8 File Offset: 0x005D90C8
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = Vector4.Lerp(this._baseColor, this._secondaryColor, (float)Math.Sin((double)(time + canvasPositionOfIndex.X)) * 0.5f + 0.5f);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x005DAF24 File Offset: 0x005D9124
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Point gridPositionOfIndex = fragment.GetGridPositionOfIndex(i);
				Vector4 vector = this._baseColor;
				float dynamicNoise = NoiseHelper.GetDynamicNoise(gridPositionOfIndex.X, gridPositionOfIndex.Y, time / 10f);
				vector = Vector4.Lerp(vector, this._secondaryColor, dynamicNoise * dynamicNoise);
				float num = NoiseHelper.GetDynamicNoise(canvasPositionOfIndex * 0.5f + new Vector2(0f, time * 0.05f), time / 20f);
				num = Math.Max(0f, 1f - num * 2f);
				vector = Vector4.Lerp(vector, this._glowColor, (float)Math.Sqrt((double)num) * 0.75f);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x0400644D RID: 25677
		private readonly Vector4 _baseColor = new Color(39, 15, 26).ToVector4();

		// Token: 0x0400644E RID: 25678
		private readonly Vector4 _secondaryColor = new Color(69, 50, 43).ToVector4();

		// Token: 0x0400644F RID: 25679
		private readonly Vector4 _glowColor = Color.DarkOrange.ToVector4();
	}
}
