using System;
using Microsoft.Xna.Framework;
using Terraria.Testing;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001F6 RID: 502
	public static class WorldUtils
	{
		// Token: 0x06001E78 RID: 7800 RVA: 0x0052C3E4 File Offset: 0x0052A5E4
		public static Rectangle ClampToWorld(Rectangle tileRectangle, int fluff = 0)
		{
			int num = Math.Max(fluff, Math.Min(tileRectangle.Left, Main.maxTilesX - fluff));
			int num2 = Math.Max(fluff, Math.Min(tileRectangle.Top, Main.maxTilesY - fluff));
			int num3 = Math.Max(fluff, Math.Min(tileRectangle.Right, Main.maxTilesX - fluff));
			int num4 = Math.Max(fluff, Math.Min(tileRectangle.Bottom, Main.maxTilesY - fluff));
			return new Rectangle(num, num2, num3 - num, num4 - num2);
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x0052C468 File Offset: 0x0052A668
		public static Rectangle GetWorldPlayArea()
		{
			int num = 640;
			Point point = new Point((int)Main.leftWorld + num, (int)Main.topWorld + num);
			Point point2 = new Point((int)Main.rightWorld - num, (int)Main.bottomWorld - num);
			return new Rectangle(point.X, point.Y, point2.X - point.X, point2.Y - point.Y);
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x0052C4D4 File Offset: 0x0052A6D4
		public static Rectangle ClampToWorldBorders(Rectangle worldRect)
		{
			if (DebugOptions.noLimits)
			{
				return worldRect;
			}
			return Utils.Clamp(worldRect, WorldUtils.GetWorldPlayArea());
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x0052C4EA File Offset: 0x0052A6EA
		public static bool Gen(Point origin, GenShape shape, GenAction action)
		{
			return shape.Perform(origin, action);
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x0052C4F4 File Offset: 0x0052A6F4
		public static bool Gen(Point origin, GenShapeActionPair pair)
		{
			return pair.Shape.Perform(origin, pair.Action);
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x0052C508 File Offset: 0x0052A708
		public static bool Find(Point origin, GenSearch search, out Point result)
		{
			result = search.Find(origin);
			return !(result == GenSearch.NOT_FOUND);
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x0052C52C File Offset: 0x0052A72C
		public static void ClearTile(int x, int y, bool frameNeighbors = false)
		{
			Main.tile[x, y].ClearTile();
			if (frameNeighbors)
			{
				WorldGen.TileFrame(x + 1, y, false, false);
				WorldGen.TileFrame(x - 1, y, false, false);
				WorldGen.TileFrame(x, y + 1, false, false);
				WorldGen.TileFrame(x, y - 1, false, false);
			}
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x0052C579 File Offset: 0x0052A779
		public static void ClearWall(int x, int y, bool frameNeighbors = false)
		{
			Main.tile[x, y].wall = 0;
			if (frameNeighbors)
			{
				WorldGen.SquareWallFrame(x + 1, y, true);
				WorldGen.SquareWallFrame(x - 1, y, true);
				WorldGen.SquareWallFrame(x, y + 1, true);
				WorldGen.SquareWallFrame(x, y - 1, true);
			}
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x0052C5B8 File Offset: 0x0052A7B8
		public static void TileFrame(int x, int y, bool frameNeighbors = false)
		{
			WorldGen.TileFrame(x, y, true, false);
			if (frameNeighbors)
			{
				WorldGen.TileFrame(x + 1, y, true, false);
				WorldGen.TileFrame(x - 1, y, true, false);
				WorldGen.TileFrame(x, y + 1, true, false);
				WorldGen.TileFrame(x, y - 1, true, false);
			}
		}

		// Token: 0x06001E81 RID: 7809 RVA: 0x0052C5F2 File Offset: 0x0052A7F2
		public static void WallFrame(int x, int y, bool frameNeighbors = false)
		{
			Framing.WallFrame(x, y, true);
			if (frameNeighbors)
			{
				Framing.WallFrame(x + 1, y, true);
				Framing.WallFrame(x - 1, y, true);
				Framing.WallFrame(x, y + 1, true);
				Framing.WallFrame(x, y - 1, true);
			}
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x0052C627 File Offset: 0x0052A827
		public static void ClearChestLocation(int x, int y)
		{
			WorldUtils.ClearTile(x, y, true);
			WorldUtils.ClearTile(x - 1, y, true);
			WorldUtils.ClearTile(x, y - 1, true);
			WorldUtils.ClearTile(x - 1, y - 1, true);
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x0052C654 File Offset: 0x0052A854
		public static void WireLine(Point start, Point end)
		{
			Point point = start;
			Point point2 = end;
			if (end.X < start.X)
			{
				Utils.Swap<int>(ref end.X, ref start.X);
			}
			if (end.Y < start.Y)
			{
				Utils.Swap<int>(ref end.Y, ref start.Y);
			}
			for (int i = start.X; i <= end.X; i++)
			{
				WorldGen.PlaceWire(i, point.Y);
			}
			for (int j = start.Y; j <= end.Y; j++)
			{
				WorldGen.PlaceWire(point2.X, j);
			}
		}

		// Token: 0x06001E84 RID: 7812 RVA: 0x0052C6ED File Offset: 0x0052A8ED
		public static void DebugRegen()
		{
			WorldGen.GenerateWorld(null, null);
			Main.NewText("World Regen Complete.", byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x0052C710 File Offset: 0x0052A910
		public static void DebugRotate()
		{
			int num = 0;
			int num2 = 0;
			int maxTilesY = Main.maxTilesY;
			for (int i = 0; i < Main.maxTilesX / Main.maxTilesY; i++)
			{
				for (int j = 0; j < maxTilesY / 2; j++)
				{
					for (int k = j; k < maxTilesY - j; k++)
					{
						Tile tile = Main.tile[k + num, j + num2];
						Main.tile[k + num, j + num2] = Main.tile[j + num, maxTilesY - k + num2];
						Main.tile[j + num, maxTilesY - k + num2] = Main.tile[maxTilesY - k + num, maxTilesY - j + num2];
						Main.tile[maxTilesY - k + num, maxTilesY - j + num2] = Main.tile[maxTilesY - j + num, k + num2];
						Main.tile[maxTilesY - j + num, k + num2] = tile;
					}
				}
				num += maxTilesY;
			}
		}
	}
}
