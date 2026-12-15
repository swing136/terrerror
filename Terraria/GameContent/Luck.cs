using System;

namespace Terraria.GameContent
{
	// Token: 0x0200050A RID: 1290
	public static class Luck
	{
		// Token: 0x06002F79 RID: 12153 RVA: 0x005B79A8 File Offset: 0x005B5BA8
		public static int RollLuck(float luck, int range)
		{
			if (luck > 0f && Main.rand.NextFloat() < luck)
			{
				return Main.rand.Next(Main.rand.Next(range / 2, range));
			}
			if (luck < 0f && Main.rand.NextFloat() < -luck)
			{
				return Main.rand.Next(Main.rand.Next(range, range * 2));
			}
			return Main.rand.Next(range);
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x005B7A20 File Offset: 0x005B5C20
		public static int RollBadLuck(float luck, int range)
		{
			if (luck > 0f && Main.rand.NextFloat() < luck)
			{
				return Main.rand.Next(Main.rand.Next(range, range * 2));
			}
			if (luck < 0f && Main.rand.NextFloat() < -luck)
			{
				return Main.rand.Next(Main.rand.Next(range / 2, range));
			}
			return Main.rand.Next(range);
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x005B7A95 File Offset: 0x005B5C95
		public static int RollOnlyBadLuck(float luck, int range)
		{
			if (luck < 0f && Main.rand.NextFloat() < -luck)
			{
				return Main.rand.Next(Main.rand.Next(range / 2, range));
			}
			return Main.rand.Next(range);
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x005B7AD4 File Offset: 0x005B5CD4
		public static int RollBadLuckExtreme(float luck, int range)
		{
			if (luck > 0f && Main.rand.NextFloat() < luck)
			{
				return Main.rand.Next(range * 10);
			}
			if (luck < 0f && Main.rand.NextFloat() < -luck)
			{
				return Main.rand.Next(range / 10);
			}
			return Main.rand.Next(range);
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x005B7B35 File Offset: 0x005B5D35
		public static int RollOnlyBadLuckExtreme(float luck, int range)
		{
			if (luck < 0f && Main.rand.NextFloat() < -luck)
			{
				return Main.rand.Next(range / 10);
			}
			return -1;
		}
	}
}
