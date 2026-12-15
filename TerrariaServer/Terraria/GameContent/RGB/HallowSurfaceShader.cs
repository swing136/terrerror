using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x0200073E RID: 1854
	public class HallowSurfaceShader : ChromaShader
	{
		// Token: 0x06003EA5 RID: 16037 RVA: 0x0062ECE7 File Offset: 0x0062CEE7
		public override void Update(float elapsedTime)
		{
			this._lightColor = Main.ColorOfTheSkies.ToVector4() * 0.75f + Vector4.One * 0.25f;
		}

		// Token: 0x06003EA6 RID: 16038 RVA: 0x0062ED18 File Offset: 0x0062CF18
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = Vector4.Lerp(this._skyColor, this._groundColor, (float)Math.Sin((double)(time + canvasPositionOfIndex.X)) * 0.5f + 0.5f);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x06003EA7 RID: 16039 RVA: 0x0062ED74 File Offset: 0x0062CF74
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			Vector4 vector = this._skyColor * this._lightColor;
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Point gridPositionOfIndex = fragment.GetGridPositionOfIndex(i);
				float num = NoiseHelper.GetDynamicNoise(gridPositionOfIndex.X, gridPositionOfIndex.Y, time / 20f);
				num = Math.Max(0f, 1f - num * 5f);
				Vector4 vector2 = vector;
				if ((gridPositionOfIndex.X * 100 + gridPositionOfIndex.Y) % 2 == 0)
				{
					vector2 = Vector4.Lerp(vector2, this._yellowFlowerColor, num);
				}
				else
				{
					vector2 = Vector4.Lerp(vector2, this._pinkFlowerColor, num);
				}
				float num2 = (float)Math.Sin((double)canvasPositionOfIndex.X) * 0.3f + 0.7f;
				if (canvasPositionOfIndex.Y > num2)
				{
					vector2 = this._groundColor;
				}
				fragment.SetColor(i, vector2);
			}
		}

		// Token: 0x04006C68 RID: 27752
		private readonly Vector4 _skyColor = new Color(150, 220, 220).ToVector4();

		// Token: 0x04006C69 RID: 27753
		private readonly Vector4 _groundColor = new Vector4(1f, 0.2f, 0.25f, 1f);

		// Token: 0x04006C6A RID: 27754
		private readonly Vector4 _pinkFlowerColor = new Vector4(1f, 0.2f, 0.25f, 1f);

		// Token: 0x04006C6B RID: 27755
		private readonly Vector4 _yellowFlowerColor = new Vector4(1f, 1f, 0f, 1f);

		// Token: 0x04006C6C RID: 27756
		private Vector4 _lightColor;
	}
}
