using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x0200073F RID: 1855
	public class IceShader : ChromaShader
	{
		// Token: 0x06003EA9 RID: 16041 RVA: 0x0062EEF0 File Offset: 0x0062D0F0
		public IceShader(Color baseColor, Color iceColor)
		{
			this._baseColor = baseColor.ToVector4();
			this._iceColor = iceColor.ToVector4();
		}

		// Token: 0x06003EAA RID: 16042 RVA: 0x0062EF3C File Offset: 0x0062D13C
		[RgbProcessor(new EffectDetailLevel[]
		{
			0,
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				float num = NoiseHelper.GetDynamicNoise(new Vector2((canvasPositionOfIndex.X - canvasPositionOfIndex.Y) * 0.2f, 0f), time / 5f);
				num = Math.Max(0f, 1f - num * 1.5f);
				float num2 = NoiseHelper.GetDynamicNoise(new Vector2((canvasPositionOfIndex.X - canvasPositionOfIndex.Y) * 0.3f, 0.3f), time / 20f);
				num2 = Math.Max(0f, 1f - num2 * 5f);
				Vector4 vector = Vector4.Lerp(this._baseColor, this._iceColor, num);
				vector = Vector4.Lerp(vector, this._shineColor, num2);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x04006C6D RID: 27757
		private readonly Vector4 _baseColor;

		// Token: 0x04006C6E RID: 27758
		private readonly Vector4 _iceColor;

		// Token: 0x04006C6F RID: 27759
		private readonly Vector4 _shineColor = new Vector4(1f, 1f, 0.7f, 1f);
	}
}
