using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000973 RID: 2419
	public struct DungeonPlatformData
	{
		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060049FB RID: 18939 RVA: 0x0069AD7C File Offset: 0x00698F7C
		public bool IsAShelf
		{
			get
			{
				return this.PlaceBooksChance > 0.0 || this.PlacePotsChance > 0.0 || this.PlaceWaterCandlesChance > 0.0 || this.PlacePotionBottlesChance > 0.0;
			}
		}

		// Token: 0x04007303 RID: 29443
		public Point Position;

		// Token: 0x04007304 RID: 29444
		public int? OverrideStyle;

		// Token: 0x04007305 RID: 29445
		public int OverrideMaxLengthAllowed;

		// Token: 0x04007306 RID: 29446
		public int? OverrideHeightFluff;

		// Token: 0x04007307 RID: 29447
		public bool InAHallway;

		// Token: 0x04007308 RID: 29448
		public bool ForcePlacement;

		// Token: 0x04007309 RID: 29449
		public bool SkipOtherPlatformsCheck;

		// Token: 0x0400730A RID: 29450
		public bool SkipSpaceCheck;

		// Token: 0x0400730B RID: 29451
		public double PlaceBooksChance;

		// Token: 0x0400730C RID: 29452
		public bool NoWaterbolt;

		// Token: 0x0400730D RID: 29453
		public double PlacePotsChance;

		// Token: 0x0400730E RID: 29454
		public double PlaceWaterCandlesChance;

		// Token: 0x0400730F RID: 29455
		public double PlacePotionBottlesChance;

		// Token: 0x04007310 RID: 29456
		public Func<DungeonData, int, int, bool> canPlaceHereCallback;
	}
}
