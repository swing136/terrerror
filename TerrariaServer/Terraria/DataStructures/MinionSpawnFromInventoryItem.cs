using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A91 RID: 2705
	public class MinionSpawnFromInventoryItem : MinionSpawnInfo
	{
		// Token: 0x06004F57 RID: 20311 RVA: 0x006D407A File Offset: 0x006D227A
		public MinionSpawnFromInventoryItem(Item item)
		{
			this.ItemType = item.type;
			this.ItemPrefix = (int)item.prefix;
		}

		// Token: 0x06004F58 RID: 20312 RVA: 0x006D409A File Offset: 0x006D229A
		public MinionSpawnFromInventoryItem(int itemType, int itemPrefix)
		{
			this.ItemType = itemType;
			this.ItemPrefix = itemPrefix;
		}

		// Token: 0x06004F59 RID: 20313 RVA: 0x006D40B0 File Offset: 0x006D22B0
		protected virtual bool ItemMatches(Item item)
		{
			return item.type == this.ItemType && (int)item.prefix == this.ItemPrefix;
		}

		// Token: 0x06004F5A RID: 20314 RVA: 0x006D40D0 File Offset: 0x006D22D0
		public override void TryRespawn(Player player)
		{
			Item item = this.FindMatchingItem(player);
			if (item != null)
			{
				if (item.buffType > 0)
				{
					int num = item.buffTime;
					if (num == 0)
					{
						num = 3600;
					}
					player.AddBuff(item.buffType, num, false);
				}
				player.SilentlyShootItem(item);
			}
		}

		// Token: 0x06004F5B RID: 20315 RVA: 0x006D4118 File Offset: 0x006D2318
		protected Item FindMatchingItem(Player player)
		{
			Item[] inventory = player.inventory;
			for (int i = 0; i < 50; i++)
			{
				Item item = inventory[i];
				if (this.ItemMatches(item))
				{
					return item;
				}
			}
			return null;
		}

		// Token: 0x040076A7 RID: 30375
		public int ItemType;

		// Token: 0x040076A8 RID: 30376
		public int ItemPrefix;
	}
}
