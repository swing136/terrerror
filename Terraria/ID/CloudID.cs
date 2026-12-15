using System;
using System.Collections.Generic;

namespace Terraria.ID
{
	// Token: 0x020003CC RID: 972
	public static class CloudID
	{
		// Token: 0x040022D5 RID: 8917
		public const int Regular1 = 0;

		// Token: 0x040022D6 RID: 8918
		public const int Regular2 = 1;

		// Token: 0x040022D7 RID: 8919
		public const int Regular3 = 2;

		// Token: 0x040022D8 RID: 8920
		public const int Regular4 = 3;

		// Token: 0x040022D9 RID: 8921
		public const int CirroCumulus1 = 4;

		// Token: 0x040022DA RID: 8922
		public const int CirroCumulus2 = 5;

		// Token: 0x040022DB RID: 8923
		public const int CirroCumulus3 = 6;

		// Token: 0x040022DC RID: 8924
		public const int CirroCumulus4 = 7;

		// Token: 0x040022DD RID: 8925
		public const int CirroCumulus5 = 8;

		// Token: 0x040022DE RID: 8926
		public const int Cirrus1 = 9;

		// Token: 0x040022DF RID: 8927
		public const int Cirrus2 = 10;

		// Token: 0x040022E0 RID: 8928
		public const int Cirrus3 = 11;

		// Token: 0x040022E1 RID: 8929
		public const int Cirrus4 = 12;

		// Token: 0x040022E2 RID: 8930
		public const int Cirrus5 = 13;

		// Token: 0x040022E3 RID: 8931
		public const int Cummulus1 = 14;

		// Token: 0x040022E4 RID: 8932
		public const int Cummulus2 = 15;

		// Token: 0x040022E5 RID: 8933
		public const int Cummulus3 = 16;

		// Token: 0x040022E6 RID: 8934
		public const int Cummulus4 = 17;

		// Token: 0x040022E7 RID: 8935
		public const int Cumulonimbus1 = 18;

		// Token: 0x040022E8 RID: 8936
		public const int Cumulonimbus2 = 19;

		// Token: 0x040022E9 RID: 8937
		public const int Cumulonimbus3 = 20;

		// Token: 0x040022EA RID: 8938
		public const int Cumulonimbus4 = 21;

		// Token: 0x040022EB RID: 8939
		public const int Rare_Bird = 22;

		// Token: 0x040022EC RID: 8940
		public const int Rare_Bunny = 23;

		// Token: 0x040022ED RID: 8941
		public const int Rare_Eater = 24;

		// Token: 0x040022EE RID: 8942
		public const int Rare_EOC1 = 25;

		// Token: 0x040022EF RID: 8943
		public const int Rare_EOC2 = 26;

		// Token: 0x040022F0 RID: 8944
		public const int Rare_Goldfish = 27;

		// Token: 0x040022F1 RID: 8945
		public const int Rare_Redigit = 28;

		// Token: 0x040022F2 RID: 8946
		public const int Rare_Heart = 29;

		// Token: 0x040022F3 RID: 8947
		public const int Rare_Pumpking = 30;

		// Token: 0x040022F4 RID: 8948
		public const int Rare_Skeletron = 31;

		// Token: 0x040022F5 RID: 8949
		public const int Rare_Star = 32;

		// Token: 0x040022F6 RID: 8950
		public const int Rare_Sword = 33;

		// Token: 0x040022F7 RID: 8951
		public const int Rare_Tree = 34;

		// Token: 0x040022F8 RID: 8952
		public const int Rare_Wyvern = 35;

		// Token: 0x040022F9 RID: 8953
		public const int Rare_BOC = 36;

		// Token: 0x040022FA RID: 8954
		public const int Rare_DontStarveWilson = 37;

		// Token: 0x040022FB RID: 8955
		public const int Rare_DontStarveWillow = 38;

		// Token: 0x040022FC RID: 8956
		public const int Rare_DontStarveMaxwell = 39;

		// Token: 0x040022FD RID: 8957
		public const int Rare_DontStarveCharlie = 40;

		// Token: 0x040022FE RID: 8958
		public const int Rare_Pixie = 41;

		// Token: 0x040022FF RID: 8959
		public static readonly int Count = 42;

		// Token: 0x020003CD RID: 973
		public static class Sets
		{
			// Token: 0x04002300 RID: 8960
			public static SetFactory Factory = new SetFactory(CloudID.Count);

			// Token: 0x04002301 RID: 8961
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

			// Token: 0x04002302 RID: 8962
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
