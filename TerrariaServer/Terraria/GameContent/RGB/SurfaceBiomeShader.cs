using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x0200074A RID: 1866
	public class SurfaceBiomeShader : ChromaShader
	{
		// Token: 0x06003ED1 RID: 16081 RVA: 0x0062FFDC File Offset: 0x0062E1DC
		public SurfaceBiomeShader(Color primaryColor, Color secondaryColor)
		{
			this._primaryColor = primaryColor.ToVector4();
			this._secondaryColor = secondaryColor.ToVector4();
		}

		// Token: 0x06003ED2 RID: 16082 RVA: 0x00630000 File Offset: 0x0062E200
		public override void Update(float elapsedTime)
		{
			this._surfaceColor = Main.ColorOfTheSkies.ToVector4() * 0.75f + Vector4.One * 0.25f;
			if (Main.dayTime)
			{
				float num = (float)(Main.time / 54000.0);
				if (num < 0.25f)
				{
					this._starVisibility = 1f - num / 0.25f;
					return;
				}
				if (num > 0.75f)
				{
					this._starVisibility = (num - 0.75f) / 0.25f;
					return;
				}
			}
			else
			{
				this._starVisibility = 1f;
			}
		}

		// Token: 0x06003ED3 RID: 16083 RVA: 0x00630098 File Offset: 0x0062E298
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			Vector4 value = this._primaryColor * this._surfaceColor;
			Vector4 value2 = this._secondaryColor * this._surfaceColor;
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = Vector4.Lerp(value, value2, (float)Math.Sin((double)(time * 0.5f + canvasPositionOfIndex.X)) * 0.5f + 0.5f);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x06003ED4 RID: 16084 RVA: 0x00630118 File Offset: 0x0062E318
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			Vector4 value = this._primaryColor * this._surfaceColor;
			Vector4 value2 = this._secondaryColor * this._surfaceColor;
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Point gridPositionOfIndex = fragment.GetGridPositionOfIndex(i);
				float amount = (float)Math.Sin((double)(canvasPositionOfIndex.X * 1.5f + canvasPositionOfIndex.Y + time)) * 0.5f + 0.5f;
				Vector4 vector = Vector4.Lerp(value, value2, amount);
				float num = NoiseHelper.GetDynamicNoise(gridPositionOfIndex.X, gridPositionOfIndex.Y, time / 60f);
				num = Math.Max(0f, 1f - num * 20f);
				num *= 1f - this._surfaceColor.X;
				vector = Vector4.Max(vector, new Vector4(num * this._starVisibility));
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x04006C8C RID: 27788
		private readonly Vector4 _primaryColor;

		// Token: 0x04006C8D RID: 27789
		private readonly Vector4 _secondaryColor;

		// Token: 0x04006C8E RID: 27790
		private Vector4 _surfaceColor;

		// Token: 0x04006C8F RID: 27791
		private float _starVisibility;
	}
}
