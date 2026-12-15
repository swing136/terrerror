using System;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x02000651 RID: 1617
	public struct PlayerStatsSnapshot
	{
		// Token: 0x06003966 RID: 14694 RVA: 0x0060CAC8 File Offset: 0x0060ACC8
		public PlayerStatsSnapshot(Player player)
		{
			this.Life = player.statLife;
			this.Mana = player.statMana;
			this.LifeMax = player.statLifeMax2;
			this.ManaMax = player.statManaMax2;
			float num = 20f;
			int num2 = player.statLifeMax / 20;
			int num3 = (player.statLifeMax - 400) / 5;
			if (num3 < 0)
			{
				num3 = 0;
			}
			if (num3 > 0)
			{
				num2 = player.statLifeMax / (20 + num3 / 4);
				num = (float)player.statLifeMax / 20f;
			}
			int num4 = player.statLifeMax2 - player.statLifeMax;
			if (num2 > 0)
			{
				num += (float)(num4 / num2);
			}
			this.LifeFruitCount = num3;
			this.LifePerSegment = num;
			this.ManaPerSegment = 20f;
		}

		// Token: 0x0400687C RID: 26748
		public int Life;

		// Token: 0x0400687D RID: 26749
		public int LifeMax;

		// Token: 0x0400687E RID: 26750
		public int LifeFruitCount;

		// Token: 0x0400687F RID: 26751
		public float LifePerSegment;

		// Token: 0x04006880 RID: 26752
		public int Mana;

		// Token: 0x04006881 RID: 26753
		public int ManaMax;

		// Token: 0x04006882 RID: 26754
		public float ManaPerSegment;
	}
}
