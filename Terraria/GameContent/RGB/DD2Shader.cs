using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020005CE RID: 1486
	public class DD2Shader : ChromaShader
	{
		// Token: 0x06003386 RID: 13190 RVA: 0x005D7586 File Offset: 0x005D5786
		public DD2Shader(Color darkGlowColor, Color lightGlowColor)
		{
			this._darkGlowColor = darkGlowColor.ToVector4();
			this._lightGlowColor = lightGlowColor.ToVector4();
		}

		// Token: 0x06003387 RID: 13191 RVA: 0x005D75A8 File Offset: 0x005D57A8
		[RgbProcessor(new EffectDetailLevel[]
		{
			0,
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			Vector2 canvasCenter = fragment.CanvasCenter;
			if (quality == null)
			{
				canvasCenter = new Vector2(1.7f, 0.5f);
			}
			time *= 0.5f;
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = new Vector4(0f, 0f, 0f, 1f);
				float num = (canvasPositionOfIndex - canvasCenter).Length();
				float num2 = num * num * 0.75f;
				float num3 = (num - time) % 1f;
				if (num3 < 0f)
				{
					num3 += 1f;
				}
				if (num3 > 0.8f)
				{
					num3 *= 1f - (num3 - 1f + 0.2f) / 0.2f;
				}
				else
				{
					num3 /= 0.8f;
				}
				Vector4 value = Vector4.Lerp(this._darkGlowColor, this._lightGlowColor, num3 * num3);
				num3 *= MathHelper.Clamp(1f - num2, 0f, 1f) * 0.75f + 0.25f;
				vector = Vector4.Lerp(vector, value, num3);
				if (num < 0.5f)
				{
					float amount = 1f - MathHelper.Clamp((num - 0.5f + 0.4f) / 0.4f, 0f, 1f);
					vector = Vector4.Lerp(vector, this._lightGlowColor, amount);
				}
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x040063E0 RID: 25568
		private readonly Vector4 _darkGlowColor;

		// Token: 0x040063E1 RID: 25569
		private readonly Vector4 _lightGlowColor;
	}
}
