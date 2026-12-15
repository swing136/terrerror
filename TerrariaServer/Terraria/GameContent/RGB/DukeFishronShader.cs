using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000701 RID: 1793
	public class DukeFishronShader : ChromaShader
	{
		// Token: 0x06003DCB RID: 15819 RVA: 0x0062A9E7 File Offset: 0x00628BE7
		public DukeFishronShader(Color primaryColor, Color secondaryColor)
		{
			this._primaryColor = primaryColor.ToVector4();
			this._secondaryColor = secondaryColor.ToVector4();
		}

		// Token: 0x06003DCC RID: 15820 RVA: 0x0062AA0C File Offset: 0x00628C0C
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = Vector4.Lerp(this._primaryColor, this._secondaryColor, Math.Max(0f, (float)Math.Sin((double)(time * 2f + canvasPositionOfIndex.X))));
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x06003DCD RID: 15821 RVA: 0x0062AA6C File Offset: 0x00628C6C
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				ref Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				float dynamicNoise = NoiseHelper.GetDynamicNoise(fragment.GetGridPositionOfIndex(i).Y, time);
				float num = (float)Math.Sin((double)(canvasPositionOfIndex.X + 2f * time + dynamicNoise)) - 0.2f;
				num = Math.Max(0f, num);
				Vector4 vector = Vector4.Lerp(this._primaryColor, this._secondaryColor, num);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x04006BA7 RID: 27559
		private readonly Vector4 _primaryColor;

		// Token: 0x04006BA8 RID: 27560
		private readonly Vector4 _secondaryColor;
	}
}
