using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x0200086E RID: 2158
	public struct DungeonPlatformData
	{
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x060043F3 RID: 17395 RVA: 0x0064C3B0 File Offset: 0x0064A5B0
		public bool IsAShelf
		{
			get
			{
				return this.PlaceBooksChance > 0.0 || this.PlacePotsChance > 0.0 || this.PlaceWaterCandlesChance > 0.0 || this.PlacePotionBottlesChance > 0.0;
			}
		}

		// Token: 0x04006EEE RID: 28398
		public Point Position;

		// Token: 0x04006EEF RID: 28399
		public int? OverrideStyle;

		// Token: 0x04006EF0 RID: 28400
		public int OverrideMaxLengthAllowed;

		// Token: 0x04006EF1 RID: 28401
		public int? OverrideHeightFluff;

		// Token: 0x04006EF2 RID: 28402
		public bool InAHallway;

		// Token: 0x04006EF3 RID: 28403
		public bool ForcePlacement;

		// Token: 0x04006EF4 RID: 28404
		public bool SkipOtherPlatformsCheck;

		// Token: 0x04006EF5 RID: 28405
		public bool SkipSpaceCheck;

		// Token: 0x04006EF6 RID: 28406
		public double PlaceBooksChance;

		// Token: 0x04006EF7 RID: 28407
		public bool NoWaterbolt;

		// Token: 0x04006EF8 RID: 28408
		public double PlacePotsChance;

		// Token: 0x04006EF9 RID: 28409
		public double PlaceWaterCandlesChance;

		// Token: 0x04006EFA RID: 28410
		public double PlacePotionBottlesChance;

		// Token: 0x04006EFB RID: 28411
		public Func<DungeonData, int, int, bool> canPlaceHereCallback;
	}
}
