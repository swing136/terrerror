using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x0200070D RID: 1805
	public class PlanteraShader : ChromaShader
	{
		// Token: 0x06003DEE RID: 15854 RVA: 0x0062C0E1 File Offset: 0x0062A2E1
		public PlanteraShader(Color bulbColor, Color vineColor, Color backgroundColor)
		{
			this._bulbColor = bulbColor.ToVector4();
			this._vineColor = vineColor.ToVector4();
			this._backgroundColor = backgroundColor.ToVector4();
		}

		// Token: 0x06003DEF RID: 15855 RVA: 0x0062C110 File Offset: 0x0062A310
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = Vector4.Lerp(this._bulbColor, this._vineColor, (float)Math.Sin((double)(time * 2f + canvasPositionOfIndex.X * 10f)) * 0.5f + 0.5f);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x06003DF0 RID: 15856 RVA: 0x0062C178 File Offset: 0x0062A378
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Point gridPositionOfIndex = fragment.GetGridPositionOfIndex(i);
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				canvasPositionOfIndex.X -= 1.8f;
				if (canvasPositionOfIndex.X < 0f)
				{
					canvasPositionOfIndex.X *= -1f;
					gridPositionOfIndex.Y += 101;
				}
				float num = NoiseHelper.GetStaticNoise(gridPositionOfIndex.Y);
				num = (num * 5f + time * 0.4f) % 5f;
				float num2 = 1f;
				if (num > 1f)
				{
					num2 = 1f - MathHelper.Clamp((num - 0.4f - 1f) / 0.4f, 0f, 1f);
					num = 1f;
				}
				float num3 = num - canvasPositionOfIndex.X / 5f;
				Vector4 vector = this._backgroundColor;
				if (num3 > 0f)
				{
					float num4 = 1f;
					if (num3 < 0.2f)
					{
						num4 = num3 / 0.2f;
					}
					if ((gridPositionOfIndex.X + 7 * gridPositionOfIndex.Y) % 5 == 0)
					{
						vector = Vector4.Lerp(this._backgroundColor, this._bulbColor, num4 * num2);
					}
					else
					{
						vector = Vector4.Lerp(this._backgroundColor, this._vineColor, num4 * num2);
					}
				}
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x04006BC9 RID: 27593
		private readonly Vector4 _bulbColor;

		// Token: 0x04006BCA RID: 27594
		private readonly Vector4 _vineColor;

		// Token: 0x04006BCB RID: 27595
		private readonly Vector4 _backgroundColor;
	}
}
