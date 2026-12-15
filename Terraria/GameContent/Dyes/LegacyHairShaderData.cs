using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Dyes
{
	// Token: 0x020005C0 RID: 1472
	public class LegacyHairShaderData : HairShaderData
	{
		// Token: 0x06003354 RID: 13140 RVA: 0x005D5121 File Offset: 0x005D3321
		public LegacyHairShaderData() : base(null, null)
		{
			this._shaderDisabled = true;
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x005D5134 File Offset: 0x005D3334
		public override Color GetColor(Player player, Color lightColor)
		{
			bool flag = true;
			Color result = this._colorProcessor(player, player.hairColor, ref flag);
			if (flag)
			{
				return new Color(result.ToVector4() * lightColor.ToVector4());
			}
			return result;
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x005D5175 File Offset: 0x005D3375
		public LegacyHairShaderData UseLegacyMethod(LegacyHairShaderData.ColorProcessingMethod colorProcessor)
		{
			this._colorProcessor = colorProcessor;
			return this;
		}

		// Token: 0x040063A6 RID: 25510
		private LegacyHairShaderData.ColorProcessingMethod _colorProcessor;

		// Token: 0x020005C1 RID: 1473
		// (Invoke) Token: 0x06003358 RID: 13144
		public delegate Color ColorProcessingMethod(Player player, Color color, ref bool lighting);
	}
}
