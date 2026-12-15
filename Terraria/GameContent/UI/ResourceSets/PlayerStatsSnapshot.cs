using System;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x02000830 RID: 2096
	public struct PlayerStatsSnapshot
	{
		// Token: 0x060041A5 RID: 16805 RVA: 0x0063B2FC File Offset: 0x006394FC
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

		// Token: 0x04006D0C RID: 27916
		public int Life;

		// Token: 0x04006D0D RID: 27917
		public int LifeMax;

		// Token: 0x04006D0E RID: 27918
		public int LifeFruitCount;

		// Token: 0x04006D0F RID: 27919
		public float LifePerSegment;

		// Token: 0x04006D10 RID: 27920
		public int Mana;

		// Token: 0x04006D11 RID: 27921
		public int ManaMax;

		// Token: 0x04006D12 RID: 27922
		public float ManaPerSegment;
	}
}
