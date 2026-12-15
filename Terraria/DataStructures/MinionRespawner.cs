using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000A97 RID: 2711
	public class MinionRespawner
	{
		// Token: 0x06004F7F RID: 20351 RVA: 0x006D63F1 File Offset: 0x006D45F1
		public void Clear()
		{
			this._minions.Clear();
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x006D6400 File Offset: 0x006D4600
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

		// Token: 0x06004F81 RID: 20353 RVA: 0x006D645C File Offset: 0x006D465C
		public void Replace(IEnumerable<MinionSpawnInfo> records)
		{
			this.Clear();
			this._minions.AddRange(records);
		}

		// Token: 0x06004F82 RID: 20354 RVA: 0x006D6470 File Offset: 0x006D4670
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

		// Token: 0x040076C4 RID: 30404
		private List<MinionSpawnInfo> _minions = new List<MinionSpawnInfo>();
	}
}
