using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent
{
	// Token: 0x02000555 RID: 1365
	public class TreePaintingSettings
	{
		// Token: 0x060030CF RID: 12495 RVA: 0x005BD338 File Offset: 0x005BB538
		public void ApplyShader(int paintColor, Effect shader)
		{
			shader.Parameters["leafHueTestOffset"].SetValue(this.HueTestOffset);
			shader.Parameters["leafMinHue"].SetValue(this.SpecialGroupMinimalHueValue);
			shader.Parameters["leafMaxHue"].SetValue(this.SpecialGroupMaximumHueValue);
			shader.Parameters["leafMinSat"].SetValue(this.SpecialGroupMinimumSaturationValue);
			shader.Parameters["leafMaxSat"].SetValue(this.SpecialGroupMaximumSaturationValue);
			shader.Parameters["invertSpecialGroupResult"].SetValue(this.InvertSpecialGroupResult);
			int index = Main.ConvertPaintIdToTileShaderIndex(paintColor, this.UseSpecialGroups, this.UseWallShaderHacks);
			shader.CurrentTechnique.Passes[index].Apply();
		}

		// Token: 0x040060B0 RID: 24752
		public float SpecialGroupMinimalHueValue;

		// Token: 0x040060B1 RID: 24753
		public float SpecialGroupMaximumHueValue;

		// Token: 0x040060B2 RID: 24754
		public float SpecialGroupMinimumSaturationValue;

		// Token: 0x040060B3 RID: 24755
		public float SpecialGroupMaximumSaturationValue;

		// Token: 0x040060B4 RID: 24756
		public float HueTestOffset;

		// Token: 0x040060B5 RID: 24757
		public bool UseSpecialGroups;

		// Token: 0x040060B6 RID: 24758
		public bool UseWallShaderHacks;

		// Token: 0x040060B7 RID: 24759
		public bool InvertSpecialGroupResult;
	}
}
