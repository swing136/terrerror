using System;

namespace Terraria.ID
{
	// Token: 0x020003BA RID: 954
	public static class ImmunityCooldownID
	{
		// Token: 0x04002235 RID: 8757
		public static readonly int General = -1;

		// Token: 0x04002236 RID: 8758
		public static readonly int TileContactDamage = 0;

		// Token: 0x04002237 RID: 8759
		public static readonly int BossNoCheese = 1;

		// Token: 0x04002238 RID: 8760
		public static readonly int LegacyUnused2 = 2;

		// Token: 0x04002239 RID: 8761
		public static readonly int WrongBugNet = 3;

		// Token: 0x0400223A RID: 8762
		public static readonly int Lava = 4;

		// Token: 0x0400223B RID: 8763
		public static readonly int PaladinsShield = 5;

		// Token: 0x0400223C RID: 8764
		public static readonly int Count = 6;

		// Token: 0x020003BB RID: 955
		public static class Sets
		{
			// Token: 0x06002A25 RID: 10789 RVA: 0x0056DCCC File Offset: 0x0056BECC
			public static ImmunityCooldownID.Sets.BoolSet CreateBoolSet(params int[] types)
			{
				ImmunityCooldownID.Sets.BoolSet result = new ImmunityCooldownID.Sets.BoolSet(ImmunityCooldownID.Count);
				foreach (int idx in types)
				{
					result[idx] = true;
				}
				return result;
			}

			// Token: 0x0400223D RID: 8765
			public static ImmunityCooldownID.Sets.BoolSet Retaliate = ImmunityCooldownID.Sets.CreateBoolSet(new int[]
			{
				ImmunityCooldownID.General,
				ImmunityCooldownID.BossNoCheese,
				ImmunityCooldownID.PaladinsShield
			});

			// Token: 0x0400223E RID: 8766
			public static ImmunityCooldownID.Sets.BoolSet Counter = ImmunityCooldownID.Sets.CreateBoolSet(new int[]
			{
				ImmunityCooldownID.General,
				ImmunityCooldownID.BossNoCheese
			});

			// Token: 0x0400223F RID: 8767
			public static ImmunityCooldownID.Sets.BoolSet TeamDamageShare = ImmunityCooldownID.Sets.CreateBoolSet(new int[]
			{
				ImmunityCooldownID.General,
				ImmunityCooldownID.BossNoCheese
			});

			// Token: 0x04002240 RID: 8768
			public static ImmunityCooldownID.Sets.BoolSet ImmuneTimerOnlyLimitsEffects = ImmunityCooldownID.Sets.CreateBoolSet(new int[]
			{
				ImmunityCooldownID.PaladinsShield
			});

			// Token: 0x020003BC RID: 956
			public struct BoolSet
			{
				// Token: 0x1700039C RID: 924
				public bool this[int idx]
				{
					get
					{
						return this._arr[idx + 1];
					}
					set
					{
						this._arr[idx + 1] = value;
					}
				}

				// Token: 0x06002A29 RID: 10793 RVA: 0x0056DDAA File Offset: 0x0056BFAA
				public BoolSet(int count)
				{
					this._arr = new bool[count + 1];
				}

				// Token: 0x04002241 RID: 8769
				private readonly bool[] _arr;
			}
		}
	}
}
