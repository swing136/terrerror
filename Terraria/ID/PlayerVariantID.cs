using System;

namespace Terraria.ID
{
	// Token: 0x0200041B RID: 1051
	public static class PlayerVariantID
	{
		// Token: 0x0400304A RID: 12362
		public const int MaleStarter = 0;

		// Token: 0x0400304B RID: 12363
		public const int MaleSticker = 1;

		// Token: 0x0400304C RID: 12364
		public const int MaleGangster = 2;

		// Token: 0x0400304D RID: 12365
		public const int MaleCoat = 3;

		// Token: 0x0400304E RID: 12366
		public const int FemaleStarter = 4;

		// Token: 0x0400304F RID: 12367
		public const int FemaleSticker = 5;

		// Token: 0x04003050 RID: 12368
		public const int FemaleGangster = 6;

		// Token: 0x04003051 RID: 12369
		public const int FemaleCoat = 7;

		// Token: 0x04003052 RID: 12370
		public const int MaleDress = 8;

		// Token: 0x04003053 RID: 12371
		public const int FemaleDress = 9;

		// Token: 0x04003054 RID: 12372
		public const int MaleDisplayDoll = 10;

		// Token: 0x04003055 RID: 12373
		public const int FemaleDisplayDoll = 11;

		// Token: 0x04003056 RID: 12374
		public static readonly int Count = 12;

		// Token: 0x0200041C RID: 1052
		public class Sets
		{
			// Token: 0x04003057 RID: 12375
			public static SetFactory Factory = new SetFactory(PlayerVariantID.Count);

			// Token: 0x04003058 RID: 12376
			public static bool[] Male = PlayerVariantID.Sets.Factory.CreateBoolSet(new int[]
			{
				0,
				1,
				2,
				3,
				8,
				10
			});

			// Token: 0x04003059 RID: 12377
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

			// Token: 0x0400305A RID: 12378
			public static int[] VariantOrderMale = new int[]
			{
				0,
				1,
				2,
				3,
				8,
				10
			};

			// Token: 0x0400305B RID: 12379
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
