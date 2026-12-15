using System;
using System.Collections.Generic;

namespace Terraria.ID
{
	// Token: 0x020003B0 RID: 944
	public static class CloudID
	{
		// Token: 0x040020E4 RID: 8420
		public const int Regular1 = 0;

		// Token: 0x040020E5 RID: 8421
		public const int Regular2 = 1;

		// Token: 0x040020E6 RID: 8422
		public const int Regular3 = 2;

		// Token: 0x040020E7 RID: 8423
		public const int Regular4 = 3;

		// Token: 0x040020E8 RID: 8424
		public const int CirroCumulus1 = 4;

		// Token: 0x040020E9 RID: 8425
		public const int CirroCumulus2 = 5;

		// Token: 0x040020EA RID: 8426
		public const int CirroCumulus3 = 6;

		// Token: 0x040020EB RID: 8427
		public const int CirroCumulus4 = 7;

		// Token: 0x040020EC RID: 8428
		public const int CirroCumulus5 = 8;

		// Token: 0x040020ED RID: 8429
		public const int Cirrus1 = 9;

		// Token: 0x040020EE RID: 8430
		public const int Cirrus2 = 10;

		// Token: 0x040020EF RID: 8431
		public const int Cirrus3 = 11;

		// Token: 0x040020F0 RID: 8432
		public const int Cirrus4 = 12;

		// Token: 0x040020F1 RID: 8433
		public const int Cirrus5 = 13;

		// Token: 0x040020F2 RID: 8434
		public const int Cummulus1 = 14;

		// Token: 0x040020F3 RID: 8435
		public const int Cummulus2 = 15;

		// Token: 0x040020F4 RID: 8436
		public const int Cummulus3 = 16;

		// Token: 0x040020F5 RID: 8437
		public const int Cummulus4 = 17;

		// Token: 0x040020F6 RID: 8438
		public const int Cumulonimbus1 = 18;

		// Token: 0x040020F7 RID: 8439
		public const int Cumulonimbus2 = 19;

		// Token: 0x040020F8 RID: 8440
		public const int Cumulonimbus3 = 20;

		// Token: 0x040020F9 RID: 8441
		public const int Cumulonimbus4 = 21;

		// Token: 0x040020FA RID: 8442
		public const int Rare_Bird = 22;

		// Token: 0x040020FB RID: 8443
		public const int Rare_Bunny = 23;

		// Token: 0x040020FC RID: 8444
		public const int Rare_Eater = 24;

		// Token: 0x040020FD RID: 8445
		public const int Rare_EOC1 = 25;

		// Token: 0x040020FE RID: 8446
		public const int Rare_EOC2 = 26;

		// Token: 0x040020FF RID: 8447
		public const int Rare_Goldfish = 27;

		// Token: 0x04002100 RID: 8448
		public const int Rare_Redigit = 28;

		// Token: 0x04002101 RID: 8449
		public const int Rare_Heart = 29;

		// Token: 0x04002102 RID: 8450
		public const int Rare_Pumpking = 30;

		// Token: 0x04002103 RID: 8451
		public const int Rare_Skeletron = 31;

		// Token: 0x04002104 RID: 8452
		public const int Rare_Star = 32;

		// Token: 0x04002105 RID: 8453
		public const int Rare_Sword = 33;

		// Token: 0x04002106 RID: 8454
		public const int Rare_Tree = 34;

		// Token: 0x04002107 RID: 8455
		public const int Rare_Wyvern = 35;

		// Token: 0x04002108 RID: 8456
		public const int Rare_BOC = 36;

		// Token: 0x04002109 RID: 8457
		public const int Rare_DontStarveWilson = 37;

		// Token: 0x0400210A RID: 8458
		public const int Rare_DontStarveWillow = 38;

		// Token: 0x0400210B RID: 8459
		public const int Rare_DontStarveMaxwell = 39;

		// Token: 0x0400210C RID: 8460
		public const int Rare_DontStarveCharlie = 40;

		// Token: 0x0400210D RID: 8461
		public const int Rare_Pixie = 41;

		// Token: 0x0400210E RID: 8462
		public static readonly int Count = 42;

		// Token: 0x020003B1 RID: 945
		public static class Sets
		{
			// Token: 0x0400210F RID: 8463
			public static SetFactory Factory = new SetFactory(CloudID.Count);

			// Token: 0x04002110 RID: 8464
			public static List<int> RareClouds_Normal = new List<int>
			{
				22,
				23,
				24,
				25,
				26,
				27,
				28,
				29,
				30,
				31,
				32,
				33,
				34,
				35,
				36,
				37,
				38,
				39,
				40,
				41
			};

			// Token: 0x04002111 RID: 8465
			public static List<int> RareClouds_Celebration = new List<int>
			{
				22,
				23,
				24,
				25,
				26,
				27,
				28,
				29,
				30,
				31,
				32,
				33,
				34,
				35,
				36,
				41
			};
		}
	}
}
