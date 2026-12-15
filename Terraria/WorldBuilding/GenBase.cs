using System;
using Terraria.Utilities;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000194 RID: 404
	public class GenBase
	{
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06001D02 RID: 7426 RVA: 0x0052746F File Offset: 0x0052566F
		protected static UnifiedRandom _random
		{
			get
			{
				return WorldGen.genRand;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001D03 RID: 7427 RVA: 0x00527476 File Offset: 0x00525676
		protected static Tile[,] _tiles
		{
			get
			{
				return Main.tile;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06001D04 RID: 7428 RVA: 0x0052747D File Offset: 0x0052567D
		protected static int _worldWidth
		{
			get
			{
				return Main.maxTilesX;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001D05 RID: 7429 RVA: 0x00527484 File Offset: 0x00525684
		protected static int _worldHeight
		{
			get
			{
				return Main.maxTilesY;
			}
		}

		// Token: 0x02000195 RID: 405
		// (Invoke) Token: 0x06001D08 RID: 7432
		public delegate bool CustomPerUnitAction(int x, int y, params object[] args);
	}
}
