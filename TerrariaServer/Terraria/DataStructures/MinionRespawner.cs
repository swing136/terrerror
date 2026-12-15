using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000A92 RID: 2706
	public class MinionRespawner
	{
		// Token: 0x06004F5C RID: 20316 RVA: 0x006D4149 File Offset: 0x006D2349
		public void Clear()
		{
			this._minions.Clear();
		}

		// Token: 0x06004F5D RID: 20317 RVA: 0x006D4158 File Offset: 0x006D2358
		public void CollectMinionsFor(Player player)
		{
			int whoAmI = player.whoAmI;
			this.Clear();
			for (int i = 0; i < 1000; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (projectile.active && projectile.owner == whoAmI && projectile.MinionSpawnInfo != null)
				{
					this._minions.Add(projectile.MinionSpawnInfo);
				}
			}
		}

		// Token: 0x06004F5E RID: 20318 RVA: 0x006D41B4 File Offset: 0x006D23B4
		public void Replace(IEnumerable<MinionSpawnInfo> records)
		{
			this.Clear();
			this._minions.AddRange(records);
		}

		// Token: 0x06004F5F RID: 20319 RVA: 0x006D41C8 File Offset: 0x006D23C8
		public void RestoreMinionsFor(Player player)
		{
			int mouseX = Main.mouseX;
			int mouseY = Main.mouseY;
			Main.mouseX = Main.screenWidth / 2;
			Main.mouseY = Main.screenHeight / 2;
			foreach (MinionSpawnInfo minionSpawnInfo in this._minions)
			{
				minionSpawnInfo.TryRespawn(player);
			}
			Main.mouseX = mouseX;
			Main.mouseY = mouseY;
			this.Clear();
		}

		// Token: 0x040076A9 RID: 30377
		private List<MinionSpawnInfo> _minions = new List<MinionSpawnInfo>();
	}
}
