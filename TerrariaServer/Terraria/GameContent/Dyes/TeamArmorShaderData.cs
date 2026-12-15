using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Dyes
{
	// Token: 0x020006F4 RID: 1780
	public class TeamArmorShaderData : ArmorShaderData
	{
		// Token: 0x06003D9F RID: 15775 RVA: 0x00628644 File Offset: 0x00626844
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

		// Token: 0x06003DA0 RID: 15776 RVA: 0x006286BC File Offset: 0x006268BC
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

		// Token: 0x06003DA1 RID: 15777 RVA: 0x00628734 File Offset: 0x00626934
		public override ArmorShaderData GetSecondaryShader(Entity entity)
		{
			Player player = entity as Player;
			return TeamArmorShaderData.dustShaderData[player.team];
		}

		// Token: 0x04006B6C RID: 27500
		private static bool isInitialized;

		// Token: 0x04006B6D RID: 27501
		private static ArmorShaderData[] dustShaderData;
	}
}
