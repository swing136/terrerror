using System;
using ReLogic.Reflection;

namespace Terraria.ID
{
	// Token: 0x020003D7 RID: 983
	public class SurfaceBackgroundID
	{
		// Token: 0x040023DF RID: 9183
		public const int Forest1 = 0;

		// Token: 0x040023E0 RID: 9184
		public const int Corruption = 1;

		// Token: 0x040023E1 RID: 9185
		public const int Desert = 2;

		// Token: 0x040023E2 RID: 9186
		public const int Jungle = 3;

		// Token: 0x040023E3 RID: 9187
		public const int Ocean = 4;

		// Token: 0x040023E4 RID: 9188
		public const int CorruptDesert = 5;

		// Token: 0x040023E5 RID: 9189
		public const int Hallow = 6;

		// Token: 0x040023E6 RID: 9190
		public const int Snow = 7;

		// Token: 0x040023E7 RID: 9191
		public const int Crimson = 8;

		// Token: 0x040023E8 RID: 9192
		public const int Mushroom = 9;

		// Token: 0x040023E9 RID: 9193
		public const int Forest2 = 10;

		// Token: 0x040023EA RID: 9194
		public const int Forest3 = 11;

		// Token: 0x040023EB RID: 9195
		public const int Forest4 = 12;

		// Token: 0x040023EC RID: 9196
		public const int HallowDesert = 13;

		// Token: 0x040023ED RID: 9197
		public const int CrimsonDesert = 14;

		// Token: 0x040023EE RID: 9198
		public const int Empty = 15;

		// Token: 0x040023EF RID: 9199
		public const int Count = 16;

		// Token: 0x040023F0 RID: 9200
		public static readonly IdDictionary Search = IdDictionary.Create<SurfaceBackgroundID, int>();

		// Token: 0x020003D8 RID: 984
		public static class Sets
		{
			// Token: 0x040023F1 RID: 9201
			public static SetFactory Factory = new SetFactory(16);

			// Token: 0x040023F2 RID: 9202
			public static bool[] IsDesertVariant = SurfaceBackgroundID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				2,
				5,
				13,
				14
			});

			// Token: 0x040023F3 RID: 9203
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
