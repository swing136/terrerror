using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020005E3 RID: 1507
	public class WormShader : ChromaShader
	{
		// Token: 0x060033C2 RID: 13250 RVA: 0x005D7AFD File Offset: 0x005D5CFD
		public WormShader()
		{
		}

		// Token: 0x060033C3 RID: 13251 RVA: 0x005D9A5F File Offset: 0x005D7C5F
		public WormShader(Color skinColor, Color eyeColor, Color innerEyeColor)
		{
			this._skinColor = skinColor.ToVector4();
			this._eyeColor = eyeColor.ToVector4();
			this._innerEyeColor = innerEyeColor.ToVector4();
		}

		// Token: 0x060033C4 RID: 13252 RVA: 0x005D9A90 File Offset: 0x005D7C90
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				float amount = Math.Max(0f, (float)Math.Sin((double)(time * -3f + canvasPositionOfIndex.X)));
				Vector4 vector = Vector4.Lerp(this._skinColor, this._eyeColor, amount);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x005D9AF4 File Offset: 0x005D7CF4
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			time *= 0.25f;
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				canvasPositionOfIndex.X -= time * 1.5f;
				canvasPositionOfIndex.X %= 2f;
				if (canvasPositionOfIndex.X < 0f)
				{
					canvasPositionOfIndex.X += 2f;
				}
				float num = (canvasPositionOfIndex - new Vector2(0.5f)).Length();
				Vector4 vector = this._skinColor;
				if (num < 0.5f)
				{
					float num2 = MathHelper.Clamp((num - 0.5f + 0.2f) / 0.2f, 0f, 1f);
					vector = Vector4.Lerp(vector, this._eyeColor, 1f - num2);
					if (num < 0.4f)
					{
						num2 = MathHelper.Clamp((num - 0.4f + 0.2f) / 0.2f, 0f, 1f);
						vector = Vector4.Lerp(vector, this._innerEyeColor, 1f - num2);
					}
				}
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x0400641D RID: 25629
		private readonly Vector4 _skinColor;

		// Token: 0x0400641E RID: 25630
		private readonly Vector4 _eyeColor;

		// Token: 0x0400641F RID: 25631
		private readonly Vector4 _innerEyeColor;
	}
}
