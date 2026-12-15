using System;

namespace Terraria.ID
{
	// Token: 0x020003AD RID: 941
	public static class ImmunityCooldownID
	{
		// Token: 0x040020D7 RID: 8407
		public static readonly int General = -1;

		// Token: 0x040020D8 RID: 8408
		public static readonly int TileContactDamage = 0;

		// Token: 0x040020D9 RID: 8409
		public static readonly int BossNoCheese = 1;

		// Token: 0x040020DA RID: 8410
		public static readonly int LegacyUnused2 = 2;

		// Token: 0x040020DB RID: 8411
		public static readonly int WrongBugNet = 3;

		// Token: 0x040020DC RID: 8412
		public static readonly int Lava = 4;

		// Token: 0x040020DD RID: 8413
		public static readonly int PaladinsShield = 5;

		// Token: 0x040020DE RID: 8414
		public static readonly int Count = 6;

		// Token: 0x020003AE RID: 942
		public static class Sets
		{
			// Token: 0x060028C4 RID: 10436 RVA: 0x0056207C File Offset: 0x0056027C
			public static ImmunityCooldownID.Sets.BoolSet CreateBoolSet(params int[] types)
			{
				ImmunityCooldownID.Sets.BoolSet result = new ImmunityCooldownID.Sets.BoolSet(ImmunityCooldownID.Count);
				foreach (int idx in types)
				{
					result[idx] = true;
				}
				return result;
			}

			// Token: 0x040020DF RID: 8415
			public static ImmunityCooldownID.Sets.BoolSet Retaliate = ImmunityCooldownID.Sets.CreateBoolSet(new int[]
			{
				ImmunityCooldownID.General,
				ImmunityCooldownID.BossNoCheese,
				ImmunityCooldownID.PaladinsShield
			});

			// Token: 0x040020E0 RID: 8416
			public static ImmunityCooldownID.Sets.BoolSet Counter = ImmunityCooldownID.Sets.CreateBoolSet(new int[]
			{
				ImmunityCooldownID.General,
				ImmunityCooldownID.BossNoCheese
			});

			// Token: 0x040020E1 RID: 8417
			public static ImmunityCooldownID.Sets.BoolSet TeamDamageShare = ImmunityCooldownID.Sets.CreateBoolSet(new int[]
			{
				ImmunityCooldownID.General,
				ImmunityCooldownID.BossNoCheese
			});

			// Token: 0x040020E2 RID: 8418
			public static ImmunityCooldownID.Sets.BoolSet ImmuneTimerOnlyLimitsEffects = ImmunityCooldownID.Sets.CreateBoolSet(new int[]
			{
				ImmunityCooldownID.PaladinsShield
			});

			// Token: 0x020003AF RID: 943
			public struct BoolSet
			{
				// Token: 0x1700033D RID: 829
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

				// Token: 0x060028C8 RID: 10440 RVA: 0x0056215A File Offset: 0x0056035A
				public BoolSet(int count)
				{
					this._arr = new bool[count + 1];
				}

				// Token: 0x040020E3 RID: 8419
				private readonly bool[] _arr;
			}
		}
	}
}
