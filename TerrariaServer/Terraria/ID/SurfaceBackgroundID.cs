using System;
using ReLogic.Reflection;

namespace Terraria.ID
{
	// Token: 0x020003CD RID: 973
	public class SurfaceBackgroundID
	{
		// Token: 0x040022F4 RID: 8948
		public const int Forest1 = 0;

		// Token: 0x040022F5 RID: 8949
		public const int Corruption = 1;

		// Token: 0x040022F6 RID: 8950
		public const int Desert = 2;

		// Token: 0x040022F7 RID: 8951
		public const int Jungle = 3;

		// Token: 0x040022F8 RID: 8952
		public const int Ocean = 4;

		// Token: 0x040022F9 RID: 8953
		public const int CorruptDesert = 5;

		// Token: 0x040022FA RID: 8954
		public const int Hallow = 6;

		// Token: 0x040022FB RID: 8955
		public const int Snow = 7;

		// Token: 0x040022FC RID: 8956
		public const int Crimson = 8;

		// Token: 0x040022FD RID: 8957
		public const int Mushroom = 9;

		// Token: 0x040022FE RID: 8958
		public const int Forest2 = 10;

		// Token: 0x040022FF RID: 8959
		public const int Forest3 = 11;

		// Token: 0x04002300 RID: 8960
		public const int Forest4 = 12;

		// Token: 0x04002301 RID: 8961
		public const int HallowDesert = 13;

		// Token: 0x04002302 RID: 8962
		public const int CrimsonDesert = 14;

		// Token: 0x04002303 RID: 8963
		public const int Empty = 15;

		// Token: 0x04002304 RID: 8964
		public const int Count = 16;

		// Token: 0x04002305 RID: 8965
		public static readonly IdDictionary Search = IdDictionary.Create<SurfaceBackgroundID, int>();

		// Token: 0x020003CE RID: 974
		public static class Sets
		{
			// Token: 0x04002306 RID: 8966
			public static SetFactory Factory = new SetFactory(16);

			// Token: 0x04002307 RID: 8967
			public static bool[] IsDesertVariant = SurfaceBackgroundID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				2,
				5,
				13,
				14
			});

			// Token: 0x04002308 RID: 8968
			public static bool[] IsForest = SurfaceBackgroundID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				0,
				10,
				11,
				12
			});
		}
	}
}
