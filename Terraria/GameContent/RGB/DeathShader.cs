using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020005CF RID: 1487
	public class DeathShader : ChromaShader
	{
		// Token: 0x06003388 RID: 13192 RVA: 0x005D771A File Offset: 0x005D591A
		public DeathShader(Color primaryColor, Color secondaryColor)
		{
			this._primaryColor = primaryColor.ToVector4();
			this._secondaryColor = secondaryColor.ToVector4();
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x005D773C File Offset: 0x005D593C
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

		// Token: 0x040063E2 RID: 25570
		private readonly Vector4 _primaryColor;

		// Token: 0x040063E3 RID: 25571
		private readonly Vector4 _secondaryColor;
	}
}
