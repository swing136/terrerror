using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x0200074E RID: 1870
	public class UndergroundMushroomShader : ChromaShader
	{
		// Token: 0x06003EDD RID: 16093 RVA: 0x00630640 File Offset: 0x0062E840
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

		// Token: 0x06003EDE RID: 16094 RVA: 0x006306A4 File Offset: 0x0062E8A4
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

		// Token: 0x04006C98 RID: 27800
		private readonly Vector4 _baseColor = new Color(10, 10, 10).ToVector4();

		// Token: 0x04006C99 RID: 27801
		private readonly Vector4 _edgeGlowColor = new Color(0, 0, 255).ToVector4();

		// Token: 0x04006C9A RID: 27802
		private readonly Vector4 _sporeColor = new Color(255, 230, 150).ToVector4();
	}
}
