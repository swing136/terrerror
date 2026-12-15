using System;
using Microsoft.Xna.Framework;

namespace Terraria.ID
{
	// Token: 0x020003BD RID: 957
	public class PlayerVoiceID
	{
		// Token: 0x04002242 RID: 8770
		public static int[] VariantOrder = new int[]
		{
			1,
			2,
			3
		};

		// Token: 0x04002243 RID: 8771
		public const int None = 0;

		// Token: 0x04002244 RID: 8772
		public const int Male = 1;

		// Token: 0x04002245 RID: 8773
		public const int Female = 2;

		// Token: 0x04002246 RID: 8774
		public const int Other = 3;

		// Token: 0x04002247 RID: 8775
		public const int Count = 4;

		// Token: 0x020003BE RID: 958
		public static class Sets
		{
			// Token: 0x04002248 RID: 8776
			public static SetFactory Factory = new SetFactory(4);

			// Token: 0x04002249 RID: 8777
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
