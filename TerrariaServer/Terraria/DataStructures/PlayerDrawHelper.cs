using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE9 RID: 2793
	public class PlayerDrawHelper
	{
		// Token: 0x06005078 RID: 20600 RVA: 0x006D7BFC File Offset: 0x006D5DFC
		public static int PackShader(int localShaderIndex, PlayerDrawHelper.ShaderConfiguration shaderType)
		{
			return (int)(localShaderIndex + shaderType * (PlayerDrawHelper.ShaderConfiguration)1000);
		}

		// Token: 0x06005079 RID: 20601 RVA: 0x006D7C07 File Offset: 0x006D5E07
		public static void UnpackShader(int packedShaderIndex, out int localShaderIndex, out PlayerDrawHelper.ShaderConfiguration shaderType)
		{
			shaderType = (PlayerDrawHelper.ShaderConfiguration)(packedShaderIndex / 1000);
			localShaderIndex = packedShaderIndex % 1000;
		}

		// Token: 0x0600507A RID: 20602 RVA: 0x006D7C1C File Offset: 0x006D5E1C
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

		// Token: 0x040077B4 RID: 30644
		public static Color DISPLAY_DOLL_DEFAULT_SKIN_COLOR = new Color(163, 121, 92);

		// Token: 0x02000AEA RID: 2794
		public enum ShaderConfiguration
		{
			// Token: 0x040077B6 RID: 30646
			ArmorShader,
			// Token: 0x040077B7 RID: 30647
			HairShader,
			// Token: 0x040077B8 RID: 30648
			TileShader,
			// Token: 0x040077B9 RID: 30649
			TilePaintID
		}
	}
}
