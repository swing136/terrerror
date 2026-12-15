using System;

namespace Terraria.ID
{
	// Token: 0x020003CB RID: 971
	internal class GameModeID
	{
		// Token: 0x06002A60 RID: 10848 RVA: 0x00570F37 File Offset: 0x0056F137
		public static bool IsValid(int gameMode)
		{
			return gameMode >= 0 && gameMode < 4;
		}

		// Token: 0x040022D0 RID: 8912
		public const short Normal = 0;

		// Token: 0x040022D1 RID: 8913
		public const short Expert = 1;

		// Token: 0x040022D2 RID: 8914
		public const short Master = 2;

		// Token: 0x040022D3 RID: 8915
		public const short Creative = 3;

		// Token: 0x040022D4 RID: 8916
		public const short Count = 4;
	}
}
