using System;

namespace Terraria.ID
{
	// Token: 0x02000428 RID: 1064
	public static class PlayerVariantID
	{
		// Token: 0x040050E7 RID: 20711
		public const int MaleStarter = 0;

		// Token: 0x040050E8 RID: 20712
		public const int MaleSticker = 1;

		// Token: 0x040050E9 RID: 20713
		public const int MaleGangster = 2;

		// Token: 0x040050EA RID: 20714
		public const int MaleCoat = 3;

		// Token: 0x040050EB RID: 20715
		public const int FemaleStarter = 4;

		// Token: 0x040050EC RID: 20716
		public const int FemaleSticker = 5;

		// Token: 0x040050ED RID: 20717
		public const int FemaleGangster = 6;

		// Token: 0x040050EE RID: 20718
		public const int FemaleCoat = 7;

		// Token: 0x040050EF RID: 20719
		public const int MaleDress = 8;

		// Token: 0x040050F0 RID: 20720
		public const int FemaleDress = 9;

		// Token: 0x040050F1 RID: 20721
		public const int MaleDisplayDoll = 10;

		// Token: 0x040050F2 RID: 20722
		public const int FemaleDisplayDoll = 11;

		// Token: 0x040050F3 RID: 20723
		public static readonly int Count = 12;

		// Token: 0x02000429 RID: 1065
		public class Sets
		{
			// Token: 0x040050F4 RID: 20724
			public static SetFactory Factory = new SetFactory(PlayerVariantID.Count);

			// Token: 0x040050F5 RID: 20725
			public static bool[] Male = PlayerVariantID.Sets.Factory.CreateBoolSet(new int[]
			{
				0,
				1,
				2,
				3,
				8,
				10
			});

			// Token: 0x040050F6 RID: 20726
			public static int[] AltGenderReference = PlayerVariantID.Sets.Factory.CreateIntSet(0, new int[]
			{
				0,
				4,
				4,
				0,
				1,
				5,
				5,
				1,
				2,
				6,
				6,
				2,
				3,
				7,
				7,
				3,
				8,
				9,
				9,
				8,
				10,
				11,
				11,
				10
			});

			// Token: 0x040050F7 RID: 20727
			public static int[] VariantOrderMale = new int[]
			{
				0,
				1,
				2,
				3,
				8,
				10
			};

			// Token: 0x040050F8 RID: 20728
			public static int[] VariantOrderFemale = new int[]
			{
				4,
				5,
				6,
				7,
				9,
				11
			};
		}
	}
}
