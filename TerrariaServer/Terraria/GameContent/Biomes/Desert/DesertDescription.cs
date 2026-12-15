using System;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Biomes.Desert
{
	// Token: 0x02000976 RID: 2422
	public class DesertDescription
	{
		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06004A4F RID: 19023 RVA: 0x006ABCBC File Offset: 0x006A9EBC
		// (set) Token: 0x06004A50 RID: 19024 RVA: 0x006ABCC4 File Offset: 0x006A9EC4
		public Rectangle CombinedArea { get; private set; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06004A51 RID: 19025 RVA: 0x006ABCCD File Offset: 0x006A9ECD
		// (set) Token: 0x06004A52 RID: 19026 RVA: 0x006ABCD5 File Offset: 0x006A9ED5
		public Rectangle Desert { get; private set; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06004A53 RID: 19027 RVA: 0x006ABCDE File Offset: 0x006A9EDE
		// (set) Token: 0x06004A54 RID: 19028 RVA: 0x006ABCE6 File Offset: 0x006A9EE6
		public Rectangle Hive { get; private set; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06004A55 RID: 19029 RVA: 0x006ABCEF File Offset: 0x006A9EEF
		// (set) Token: 0x06004A56 RID: 19030 RVA: 0x006ABCF7 File Offset: 0x006A9EF7
		public Vector2D BlockScale { get; private set; }

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06004A57 RID: 19031 RVA: 0x006ABD00 File Offset: 0x006A9F00
		// (set) Token: 0x06004A58 RID: 19032 RVA: 0x006ABD08 File Offset: 0x006A9F08
		public int BlockColumnCount { get; private set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06004A59 RID: 19033 RVA: 0x006ABD11 File Offset: 0x006A9F11
		// (set) Token: 0x06004A5A RID: 19034 RVA: 0x006ABD19 File Offset: 0x006A9F19
		public int BlockRowCount { get; private set; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06004A5B RID: 19035 RVA: 0x006ABD22 File Offset: 0x006A9F22
		// (set) Token: 0x06004A5C RID: 19036 RVA: 0x006ABD2A File Offset: 0x006A9F2A
		public bool IsValid { get; private set; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06004A5D RID: 19037 RVA: 0x006ABD33 File Offset: 0x006A9F33
		// (set) Token: 0x06004A5E RID: 19038 RVA: 0x006ABD3B File Offset: 0x006A9F3B
		public SurfaceMap Surface { get; private set; }

		// Token: 0x06004A5F RID: 19039 RVA: 0x00003B7A File Offset: 0x00001D7A
		private DesertDescription()
		{
		}

		// Token: 0x06004A60 RID: 19040 RVA: 0x006ABD44 File Offset: 0x006A9F44
		public void UpdateSurfaceMap()
		{
			this.Surface = SurfaceMap.FromArea(this.CombinedArea.Left - 5, this.CombinedArea.Width + 10);
		}

		// Token: 0x06004A61 RID: 19041 RVA: 0x006ABD7C File Offset: 0x006A9F7C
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

		// Token: 0x06004A62 RID: 19042 RVA: 0x006ABF1C File Offset: 0x006AA11C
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

		// Token: 0x04007304 RID: 29444
		public static readonly DesertDescription Invalid = new DesertDescription
		{
			IsValid = false
		};

		// Token: 0x04007305 RID: 29445
		private static readonly Vector2D DefaultBlockScale = new Vector2D(4.0, 2.0);

		// Token: 0x04007306 RID: 29446
		private const int SCAN_PADDING = 5;
	}
}
