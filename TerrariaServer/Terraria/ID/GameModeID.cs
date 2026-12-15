using System;

namespace Terraria.ID
{
	// Token: 0x020003BC RID: 956
	internal class GameModeID
	{
		// Token: 0x060028FC RID: 10492 RVA: 0x0056536B File Offset: 0x0056356B
		public static bool IsValid(int gameMode)
		{
			return gameMode >= 0 && gameMode < 4;
		}

		// Token: 0x0400218E RID: 8590
		public const short Normal = 0;

		// Token: 0x0400218F RID: 8591
		public const short Expert = 1;

		// Token: 0x04002190 RID: 8592
		public const short Master = 2;

		// Token: 0x04002191 RID: 8593
		public const short Creative = 3;

		// Token: 0x04002192 RID: 8594
		public const short Count = 4;
	}
}
