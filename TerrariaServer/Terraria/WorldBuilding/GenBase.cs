using System;
using Terraria.Utilities;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000132 RID: 306
	public class GenBase
	{
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x004F2B13 File Offset: 0x004F0D13
		protected static UnifiedRandom _random
		{
			get
			{
				return WorldGen.genRand;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x004F2B1A File Offset: 0x004F0D1A
		protected static Tile[,] _tiles
		{
			get
			{
				return Main.tile;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060018A2 RID: 6306 RVA: 0x004F2B21 File Offset: 0x004F0D21
		protected static int _worldWidth
		{
			get
			{
				return Main.maxTilesX;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x004F2B28 File Offset: 0x004F0D28
		protected static int _worldHeight
		{
			get
			{
				return Main.maxTilesY;
			}
		}

		// Token: 0x02000133 RID: 307
		// (Invoke) Token: 0x060018A6 RID: 6310
		public delegate bool CustomPerUnitAction(int x, int y, params object[] args);
	}
}
