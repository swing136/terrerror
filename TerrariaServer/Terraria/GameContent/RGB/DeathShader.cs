using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000700 RID: 1792
	public class DeathShader : ChromaShader
	{
		// Token: 0x06003DC9 RID: 15817 RVA: 0x0062A962 File Offset: 0x00628B62
		public DeathShader(Color primaryColor, Color secondaryColor)
		{
			this._primaryColor = primaryColor.ToVector4();
			this._secondaryColor = secondaryColor.ToVector4();
		}

		// Token: 0x06003DCA RID: 15818 RVA: 0x0062A984 File Offset: 0x00628B84
		[RgbProcessor(new EffectDetailLevel[]
		{
			1,
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			time *= 3f;
			float amount = 0f;
			float num = time % 12.566371f;
			if (num < 3.1415927f)
			{
				amount = (float)Math.Sin((double)num);
			}
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector4 vector = Vector4.Lerp(this._primaryColor, this._secondaryColor, amount);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x04006BA5 RID: 27557
		private readonly Vector4 _primaryColor;

		// Token: 0x04006BA6 RID: 27558
		private readonly Vector4 _secondaryColor;
	}
}
