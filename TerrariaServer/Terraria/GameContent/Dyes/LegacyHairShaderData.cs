using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Dyes
{
	// Token: 0x020006F1 RID: 1777
	public class LegacyHairShaderData : HairShaderData
	{
		// Token: 0x06003D95 RID: 15765 RVA: 0x00628369 File Offset: 0x00626569
		public LegacyHairShaderData() : base(null, null)
		{
			this._shaderDisabled = true;
		}

		// Token: 0x06003D96 RID: 15766 RVA: 0x0062837C File Offset: 0x0062657C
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

		// Token: 0x06003D97 RID: 15767 RVA: 0x006283BD File Offset: 0x006265BD
		public LegacyHairShaderData UseLegacyMethod(LegacyHairShaderData.ColorProcessingMethod colorProcessor)
		{
			this._colorProcessor = colorProcessor;
			return this;
		}

		// Token: 0x04006B69 RID: 27497
		private LegacyHairShaderData.ColorProcessingMethod _colorProcessor;

		// Token: 0x020006F2 RID: 1778
		// (Invoke) Token: 0x06003D99 RID: 15769
		public delegate Color ColorProcessingMethod(Player player, Color color, ref bool lighting);
	}
}
