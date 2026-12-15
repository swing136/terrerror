using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020005DA RID: 1498
	public class PillarShader : ChromaShader
	{
		// Token: 0x060033A7 RID: 13223 RVA: 0x005D8B20 File Offset: 0x005D6D20
		public PillarShader(Color primaryColor, Color secondaryColor)
		{
			this._primaryColor = primaryColor.ToVector4();
			this._secondaryColor = secondaryColor.ToVector4();
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x005D8B44 File Offset: 0x005D6D44
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = Vector4.Lerp(this._primaryColor, this._secondaryColor, (float)Math.Sin((double)(time * 2.5f + canvasPositionOfIndex.X)) * 0.5f + 0.5f);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x060033A9 RID: 13225 RVA: 0x005D8BA8 File Offset: 0x005D6DA8
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			Vector2 value = new Vector2(1.5f, 0.5f);
			time *= 4f;
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 vector = fragment.GetCanvasPositionOfIndex(i) - value;
				float num = vector.Length() * 2f;
				float num2 = (float)Math.Atan2((double)vector.Y, (double)vector.X);
				float amount = (float)Math.Sin((double)(num * 4f - time - num2)) * 0.5f + 0.5f;
				Vector4 vector2 = Vector4.Lerp(this._primaryColor, this._secondaryColor, amount);
				if (num < 1f)
				{
					float num3 = num / 1f;
					num3 *= num3 * num3;
					float amount2 = (float)Math.Sin((double)(4f - time - num2)) * 0.5f + 0.5f;
					vector2 = Vector4.Lerp(this._primaryColor, this._secondaryColor, amount2) * num3;
				}
				vector2.W = 1f;
				fragment.SetColor(i, vector2);
			}
		}

		// Token: 0x04006400 RID: 25600
		private readonly Vector4 _primaryColor;

		// Token: 0x04006401 RID: 25601
		private readonly Vector4 _secondaryColor;
	}
}
