using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A96 RID: 2710
	public class MinionSpawnFromInventoryItem : MinionSpawnInfo
	{
		// Token: 0x06004F7A RID: 20346 RVA: 0x006D6322 File Offset: 0x006D4522
		public MinionSpawnFromInventoryItem(Item item)
		{
			this.ItemType = item.type;
			this.ItemPrefix = (int)item.prefix;
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x006D6342 File Offset: 0x006D4542
		public MinionSpawnFromInventoryItem(int itemType, int itemPrefix)
		{
			this.ItemType = itemType;
			this.ItemPrefix = itemPrefix;
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x006D6358 File Offset: 0x006D4558
		protected virtual bool ItemMatches(Item item)
		{
			return item.type == this.ItemType && (int)item.prefix == this.ItemPrefix;
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x006D6378 File Offset: 0x006D4578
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

		// Token: 0x06004F7E RID: 20350 RVA: 0x006D63C0 File Offset: 0x006D45C0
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

		// Token: 0x040076C2 RID: 30402
		public int ItemType;

		// Token: 0x040076C3 RID: 30403
		public int ItemPrefix;
	}
}
