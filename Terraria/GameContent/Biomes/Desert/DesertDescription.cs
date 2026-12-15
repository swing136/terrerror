using System;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Biomes.Desert
{
	// Token: 0x02000A1A RID: 2586
	public class DesertDescription
	{
		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06004D27 RID: 19751 RVA: 0x006CB2EC File Offset: 0x006C94EC
		// (set) Token: 0x06004D28 RID: 19752 RVA: 0x006CB2F4 File Offset: 0x006C94F4
		public Rectangle CombinedArea { get; private set; }

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06004D29 RID: 19753 RVA: 0x006CB2FD File Offset: 0x006C94FD
		// (set) Token: 0x06004D2A RID: 19754 RVA: 0x006CB305 File Offset: 0x006C9505
		public Rectangle Desert { get; private set; }

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06004D2B RID: 19755 RVA: 0x006CB30E File Offset: 0x006C950E
		// (set) Token: 0x06004D2C RID: 19756 RVA: 0x006CB316 File Offset: 0x006C9516
		public Rectangle Hive { get; private set; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06004D2D RID: 19757 RVA: 0x006CB31F File Offset: 0x006C951F
		// (set) Token: 0x06004D2E RID: 19758 RVA: 0x006CB327 File Offset: 0x006C9527
		public Vector2D BlockScale { get; private set; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06004D2F RID: 19759 RVA: 0x006CB330 File Offset: 0x006C9530
		// (set) Token: 0x06004D30 RID: 19760 RVA: 0x006CB338 File Offset: 0x006C9538
		public int BlockColumnCount { get; private set; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06004D31 RID: 19761 RVA: 0x006CB341 File Offset: 0x006C9541
		// (set) Token: 0x06004D32 RID: 19762 RVA: 0x006CB349 File Offset: 0x006C9549
		public int BlockRowCount { get; private set; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06004D33 RID: 19763 RVA: 0x006CB352 File Offset: 0x006C9552
		// (set) Token: 0x06004D34 RID: 19764 RVA: 0x006CB35A File Offset: 0x006C955A
		public bool IsValid { get; private set; }

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06004D35 RID: 19765 RVA: 0x006CB363 File Offset: 0x006C9563
		// (set) Token: 0x06004D36 RID: 19766 RVA: 0x006CB36B File Offset: 0x006C956B
		public SurfaceMap Surface { get; private set; }

		// Token: 0x06004D37 RID: 19767 RVA: 0x00003B7A File Offset: 0x00001D7A
		private DesertDescription()
		{
		}

		// Token: 0x06004D38 RID: 19768 RVA: 0x006CB374 File Offset: 0x006C9574
		public void UpdateSurfaceMap()
		{
			this.Surface = SurfaceMap.FromArea(this.CombinedArea.Left - 5, this.CombinedArea.Width + 10);
		}

		// Token: 0x06004D39 RID: 19769 RVA: 0x006CB3AC File Offset: 0x006C95AC
		public static DesertDescription CreateFromPlacement(Point origin)
		{
			Vector2D defaultBlockScale = DesertDescription.DefaultBlockScale;
			double num = (double)Main.maxTilesX / 4200.0;
			int num2 = (int)(80.0 * num);
			int num3 = (int)((WorldGen.genRand.NextDouble() * 0.5 + 1.5) * 170.0 * num);
			if (WorldGen.remixWorldGen)
			{
				num3 = (int)(340.0 * num);
			}
			int num4 = (int)(defaultBlockScale.X * (double)num2);
			int num5 = (int)(defaultBlockScale.Y * (double)num3);
			origin.X -= num4 / 2;
			SurfaceMap surfaceMap = SurfaceMap.FromArea(origin.X - 5, num4 + 10);
			if (DesertDescription.RowHasInvalidTiles(origin.X, surfaceMap.Bottom, num4))
			{
				return DesertDescription.Invalid;
			}
			int num6 = (int)(surfaceMap.Average + (double)surfaceMap.Bottom) / 2;
			origin.Y = num6 + WorldGen.genRand.Next(40, 60);
			int num7 = 0;
			if (Main.tenthAnniversaryWorld)
			{
				num7 = (int)(20.0 * num);
			}
			return new DesertDescription
			{
				CombinedArea = new Rectangle(origin.X, num6, num4, origin.Y + num5 - num6),
				Hive = new Rectangle(origin.X, origin.Y + num7, num4, num5 - num7),
				Desert = new Rectangle(origin.X, num6, num4, origin.Y + num5 / 2 - num6 + num7),
				BlockScale = defaultBlockScale,
				BlockColumnCount = num2,
				BlockRowCount = num3,
				Surface = surfaceMap,
				IsValid = true
			};
		}

		// Token: 0x06004D3A RID: 19770 RVA: 0x006CB54C File Offset: 0x006C974C
		private static bool RowHasInvalidTiles(int startX, int startY, int width)
		{
			if (GenVars.skipDesertTileCheck)
			{
				return false;
			}
			for (int i = startX; i < startX + width; i++)
			{
				ushort type = Main.tile[i, startY].type;
				if ((!WorldGen.notTheBees || WorldGen.remixWorldGen) && (type == 59 || type == 60))
				{
					return true;
				}
				if (type == 161 || type == 147)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04007588 RID: 30088
		public static readonly DesertDescription Invalid = new DesertDescription
		{
			IsValid = false
		};

		// Token: 0x04007589 RID: 30089
		private static readonly Vector2D DefaultBlockScale = new Vector2D(4.0, 2.0);

		// Token: 0x0400758A RID: 30090
		private const int SCAN_PADDING = 5;
	}
}
