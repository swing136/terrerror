using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x0200061C RID: 1564
	public class UndergroundMushroomShader : ChromaShader
	{
		// Token: 0x06003499 RID: 13465 RVA: 0x005DD2A4 File Offset: 0x005DB4A4
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = Vector4.Lerp(this._edgeGlowColor, this._sporeColor, (float)Math.Sin((double)(time * 0.5f + canvasPositionOfIndex.X)) * 0.5f + 0.5f);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x005DD308 File Offset: 0x005DB508
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				ref Point gridPositionOfIndex = fragment.GetGridPositionOfIndex(i);
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = this._baseColor;
				float num = ((NoiseHelper.GetStaticNoise(gridPositionOfIndex.X) * 10f + time * 0.2f) % 10f - (1f - canvasPositionOfIndex.Y)) * 2f;
				if (num > 0f)
				{
					float amount = Math.Max(0f, 1.5f - num);
					if (num < 0.5f)
					{
						amount = num * 2f;
					}
					vector = Vector4.Lerp(vector, this._sporeColor, amount);
				}
				float num2 = NoiseHelper.GetStaticNoise(canvasPositionOfIndex * 0.3f + new Vector2(0f, time * 0.1f));
				num2 = Math.Max(0f, 1f - num2 * (1f + (1f - canvasPositionOfIndex.Y) * 4f));
				num2 *= Math.Max(0f, (canvasPositionOfIndex.Y - 0.3f) / 0.7f);
				vector = Vector4.Lerp(vector, this._edgeGlowColor, num2);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x040064D3 RID: 25811
		private readonly Vector4 _baseColor = new Color(10, 10, 10).ToVector4();

		// Token: 0x040064D4 RID: 25812
		private readonly Vector4 _edgeGlowColor = new Color(0, 0, 255).ToVector4();

		// Token: 0x040064D5 RID: 25813
		private readonly Vector4 _sporeColor = new Color(255, 230, 150).ToVector4();
	}
}
