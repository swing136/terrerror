using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Dyes
{
	// Token: 0x020005C2 RID: 1474
	public class TeamArmorShaderData : ArmorShaderData
	{
		// Token: 0x0600335B RID: 13147 RVA: 0x005D5180 File Offset: 0x005D3380
		public TeamArmorShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
			if (!TeamArmorShaderData.isInitialized)
			{
				TeamArmorShaderData.isInitialized = true;
				TeamArmorShaderData.dustShaderData = new ArmorShaderData[Main.teamColor.Length];
				for (int i = 1; i < Main.teamColor.Length; i++)
				{
					TeamArmorShaderData.dustShaderData[i] = new ArmorShaderData(shader, passName).UseColor(Main.teamColor[i]);
				}
				TeamArmorShaderData.dustShaderData[0] = new ArmorShaderData(shader, "Default");
			}
		}

		// Token: 0x0600335C RID: 13148 RVA: 0x005D51F8 File Offset: 0x005D33F8
		public override void Apply(Entity entity, DrawData? drawData)
		{
			Player player = entity as Player;
			if (player == null)
			{
				Projectile projectile = entity as Projectile;
				if (projectile != null && projectile.OwnedBySomeone)
				{
					player = Main.player[projectile.owner];
				}
			}
			if (player == null || player.team == 0 || Main.netMode == 0)
			{
				TeamArmorShaderData.dustShaderData[0].Apply(player, drawData);
				return;
			}
			base.UseColor(Main.teamColor[player.team]);
			base.Apply(player, drawData);
		}

		// Token: 0x0600335D RID: 13149 RVA: 0x005D5270 File Offset: 0x005D3470
		public override ArmorShaderData GetSecondaryShader(Entity entity)
		{
			Player player = entity as Player;
			return TeamArmorShaderData.dustShaderData[player.team];
		}

		// Token: 0x040063A7 RID: 25511
		private static bool isInitialized;

		// Token: 0x040063A8 RID: 25512
		private static ArmorShaderData[] dustShaderData;
	}
}
