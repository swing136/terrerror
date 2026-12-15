using System;
using Microsoft.Xna.Framework;

namespace Terraria.ID
{
	// Token: 0x020003C9 RID: 969
	public class PlayerVoiceID
	{
		// Token: 0x040022C2 RID: 8898
		public static int[] VariantOrder = new int[]
		{
			1,
			2,
			3
		};

		// Token: 0x040022C3 RID: 8899
		public const int None = 0;

		// Token: 0x040022C4 RID: 8900
		public const int Male = 1;

		// Token: 0x040022C5 RID: 8901
		public const int Female = 2;

		// Token: 0x040022C6 RID: 8902
		public const int Other = 3;

		// Token: 0x040022C7 RID: 8903
		public const int Count = 4;

		// Token: 0x020003CA RID: 970
		public static class Sets
		{
			// Token: 0x040022C8 RID: 8904
			public static SetFactory Factory = new SetFactory(4);

			// Token: 0x040022C9 RID: 8905
			public static Color[] Colors = PlayerVoiceID.Sets.Factory.CreateCustomSet<Color>(Color.White, new object[]
			{
				1,
				Color.CornflowerBlue,
				2,
				Color.HotPink,
				3,
				Color.LimeGreen
			});
		}
	}
}
