using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent
{
	// Token: 0x020004F9 RID: 1273
	public class TreePaintingSettings
	{
		// Token: 0x06002F24 RID: 12068 RVA: 0x005B3BA0 File Offset: 0x005B1DA0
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

		// Token: 0x04005F8B RID: 24459
		public float SpecialGroupMinimalHueValue;

		// Token: 0x04005F8C RID: 24460
		public float SpecialGroupMaximumHueValue;

		// Token: 0x04005F8D RID: 24461
		public float SpecialGroupMinimumSaturationValue;

		// Token: 0x04005F8E RID: 24462
		public float SpecialGroupMaximumSaturationValue;

		// Token: 0x04005F8F RID: 24463
		public float HueTestOffset;

		// Token: 0x04005F90 RID: 24464
		public bool UseSpecialGroups;

		// Token: 0x04005F91 RID: 24465
		public bool UseWallShaderHacks;

		// Token: 0x04005F92 RID: 24466
		public bool InvertSpecialGroupResult;
	}
}
