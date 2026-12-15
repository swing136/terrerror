using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000705 RID: 1797
	public class GemCaveShader : ChromaShader
	{
		// Token: 0x06003DD7 RID: 15831 RVA: 0x0062B190 File Offset: 0x00629390
		public GemCaveShader(Color primaryColor, Color secondaryColor, Vector4[] gemColors)
		{
			this._primaryColor = primaryColor.ToVector4();
			this._secondaryColor = secondaryColor.ToVector4();
			this._gemColors = gemColors;
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x0062B1BC File Offset: 0x006293BC
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			time *= this.TimeRate;
			float num = time % 1f;
			bool flag = time % 2f > 1f;
			Vector4 vector = flag ? this._secondaryColor : this._primaryColor;
			Vector4 value = flag ? this._primaryColor : this._secondaryColor;
			num *= 1.2f;
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Point gridPositionOfIndex = fragment.GetGridPositionOfIndex(i);
				float num2 = NoiseHelper.GetStaticNoise(canvasPositionOfIndex * 0.5f + new Vector2(0f, time * 0.5f));
				Vector4 vector2 = vector;
				num2 += num;
				if (num2 > 0.999f)
				{
					float amount = MathHelper.Clamp((num2 - 0.999f) / 0.2f, 0f, 1f);
					vector2 = Vector4.Lerp(vector2, value, amount);
				}
				float num3 = NoiseHelper.GetDynamicNoise(gridPositionOfIndex.X, gridPositionOfIndex.Y, time / this.CycleTime);
				num3 = Math.Max(0f, 1f - num3 * this.ColorRarity);
				vector2 = Vector4.Lerp(vector2, this._gemColors[((gridPositionOfIndex.Y * 47 + gridPositionOfIndex.X) % this._gemColors.Length + this._gemColors.Length) % this._gemColors.Length], num3);
				fragment.SetColor(i, vector2);
				fragment.SetColor(i, vector2);
			}
		}

		// Token: 0x04006BAF RID: 27567
		private readonly Vector4 _primaryColor;

		// Token: 0x04006BB0 RID: 27568
		private readonly Vector4 _secondaryColor;

		// Token: 0x04006BB1 RID: 27569
		private readonly Vector4[] _gemColors;

		// Token: 0x04006BB2 RID: 27570
		public float CycleTime;

		// Token: 0x04006BB3 RID: 27571
		public float ColorRarity;

		// Token: 0x04006BB4 RID: 27572
		public float TimeRate;
	}
}
