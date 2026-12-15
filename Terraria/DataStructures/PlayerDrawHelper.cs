using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE7 RID: 2791
	public class PlayerDrawHelper
	{
		// Token: 0x06005073 RID: 20595 RVA: 0x006D982C File Offset: 0x006D7A2C
		public static int PackShader(int localShaderIndex, PlayerDrawHelper.ShaderConfiguration shaderType)
		{
			return (int)(localShaderIndex + shaderType * (PlayerDrawHelper.ShaderConfiguration)1000);
		}

		// Token: 0x06005074 RID: 20596 RVA: 0x006D9837 File Offset: 0x006D7A37
		public static void UnpackShader(int packedShaderIndex, out int localShaderIndex, out PlayerDrawHelper.ShaderConfiguration shaderType)
		{
			shaderType = (PlayerDrawHelper.ShaderConfiguration)(packedShaderIndex / 1000);
			localShaderIndex = packedShaderIndex % 1000;
		}

		// Token: 0x06005075 RID: 20597 RVA: 0x006D984C File Offset: 0x006D7A4C
		public static void SetShaderForData(Player player, int cHead, ref DrawData cdd)
		{
			int num;
			PlayerDrawHelper.ShaderConfiguration shaderConfiguration;
			PlayerDrawHelper.UnpackShader(cdd.shader, out num, out shaderConfiguration);
			switch (shaderConfiguration)
			{
			case PlayerDrawHelper.ShaderConfiguration.ArmorShader:
				GameShaders.Hair.Apply(0, player, new DrawData?(cdd));
				GameShaders.Armor.Apply(num, player, new DrawData?(cdd));
				return;
			case PlayerDrawHelper.ShaderConfiguration.HairShader:
				if (player.head == 0)
				{
					GameShaders.Hair.Apply(0, player, new DrawData?(cdd));
					GameShaders.Armor.Apply(cHead, player, new DrawData?(cdd));
					return;
				}
				GameShaders.Armor.Apply(0, player, new DrawData?(cdd));
				GameShaders.Hair.Apply((short)num, player, new DrawData?(cdd));
				return;
			case PlayerDrawHelper.ShaderConfiguration.TileShader:
				Main.tileShader.CurrentTechnique.Passes[num].Apply();
				return;
			case PlayerDrawHelper.ShaderConfiguration.TilePaintID:
			{
				int index = Main.ConvertPaintIdToTileShaderIndex(num, false, false);
				Main.tileShader.CurrentTechnique.Passes[index].Apply();
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x040077B5 RID: 30645
		public static Color DISPLAY_DOLL_DEFAULT_SKIN_COLOR = new Color(163, 121, 92);

		// Token: 0x02000AE8 RID: 2792
		public enum ShaderConfiguration
		{
			// Token: 0x040077B7 RID: 30647
			ArmorShader,
			// Token: 0x040077B8 RID: 30648
			HairShader,
			// Token: 0x040077B9 RID: 30649
			TileShader,
			// Token: 0x040077BA RID: 30650
			TilePaintID
		}
	}
}
