using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x0200061B RID: 1563
	public class UndergroundHallowShader : ChromaShader
	{
		// Token: 0x06003496 RID: 13462 RVA: 0x005DD108 File Offset: 0x005DB308
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = Vector4.Lerp(this._pinkCrystalColor, this._blueCrystalColor, (float)Math.Sin((double)(time * 2f + canvasPositionOfIndex.X)) * 0.5f + 0.5f);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x06003497 RID: 13463 RVA: 0x005DD16C File Offset: 0x005DB36C
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				fragment.GetGridPositionOfIndex(i);
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = this._baseColor;
				float num = NoiseHelper.GetDynamicNoise(canvasPositionOfIndex * 0.4f, time * 0.05f);
				num = Math.Max(0f, 1f - 2.5f * num);
				float num2 = NoiseHelper.GetDynamicNoise(canvasPositionOfIndex * 0.4f + new Vector2(0.05f, 0f), time * 0.05f);
				num2 = Math.Max(0f, 1f - 2.5f * num2);
				if (num > num2)
				{
					vector = Vector4.Lerp(vector, this._pinkCrystalColor, num);
				}
				else
				{
					vector = Vector4.Lerp(vector, this._blueCrystalColor, num2);
				}
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x040064D0 RID: 25808
		private readonly Vector4 _baseColor = new Color(0.05f, 0.05f, 0.05f).ToVector4();

		// Token: 0x040064D1 RID: 25809
		private readonly Vector4 _pinkCrystalColor = Color.HotPink.ToVector4();

		// Token: 0x040064D2 RID: 25810
		private readonly Vector4 _blueCrystalColor = Color.DeepSkyBlue.ToVector4();
	}
}
