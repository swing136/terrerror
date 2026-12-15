using System;

namespace Terraria.GameContent
{
	// Token: 0x02000514 RID: 1300
	public static class Luck
	{
		// Token: 0x06002FC3 RID: 12227 RVA: 0x005B6D34 File Offset: 0x005B4F34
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

		// Token: 0x06002FC4 RID: 12228 RVA: 0x005B6DAC File Offset: 0x005B4FAC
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

		// Token: 0x06002FC5 RID: 12229 RVA: 0x005B6E21 File Offset: 0x005B5021
		public static int RollOnlyBadLuck(float luck, int range)
		{
			if (luck < 0f && Main.rand.NextFloat() < -luck)
			{
				return Main.rand.Next(Main.rand.Next(range / 2, range));
			}
			return Main.rand.Next(range);
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x005B6E60 File Offset: 0x005B5060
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

		// Token: 0x06002FC7 RID: 12231 RVA: 0x005B6EC1 File Offset: 0x005B50C1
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
