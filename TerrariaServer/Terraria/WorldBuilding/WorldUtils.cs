using System;
using Microsoft.Xna.Framework;
using Terraria.Testing;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000196 RID: 406
	public static class WorldUtils
	{
		// Token: 0x06001A2D RID: 6701 RVA: 0x004F7CD4 File Offset: 0x004F5ED4
		public static Rectangle ClampToWorld(Rectangle tileRectangle, int fluff = 0)
		{
			int num = Math.Max(fluff, Math.Min(tileRectangle.Left, Main.maxTilesX - fluff));
			int num2 = Math.Max(fluff, Math.Min(tileRectangle.Top, Main.maxTilesY - fluff));
			int num3 = Math.Max(fluff, Math.Min(tileRectangle.Right, Main.maxTilesX - fluff));
			int num4 = Math.Max(fluff, Math.Min(tileRectangle.Bottom, Main.maxTilesY - fluff));
			return new Rectangle(num, num2, num3 - num, num4 - num2);
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x004F7D58 File Offset: 0x004F5F58
		public static Rectangle GetWorldPlayArea()
		{
			int num = 640;
			Point point = new Point((int)Main.leftWorld + num, (int)Main.topWorld + num);
			Point point2 = new Point((int)Main.rightWorld - num, (int)Main.bottomWorld - num);
			return new Rectangle(point.X, point.Y, point2.X - point.X, point2.Y - point.Y);
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x004F7DC4 File Offset: 0x004F5FC4
		public static Rectangle ClampToWorldBorders(Rectangle worldRect)
		{
			if (DebugOptions.noLimits)
			{
				return worldRect;
			}
			return Utils.Clamp(worldRect, WorldUtils.GetWorldPlayArea());
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x004F7DDA File Offset: 0x004F5FDA
		public static bool Gen(Point origin, GenShape shape, GenAction action)
		{
			return shape.Perform(origin, action);
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x004F7DE4 File Offset: 0x004F5FE4
		public static bool Gen(Point origin, GenShapeActionPair pair)
		{
			return pair.Shape.Perform(origin, pair.Action);
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x004F7DF8 File Offset: 0x004F5FF8
		public static bool Find(Point origin, GenSearch search, out Point result)
		{
			result = search.Find(origin);
			return !(result == GenSearch.NOT_FOUND);
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x004F7E1C File Offset: 0x004F601C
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

		// Token: 0x06001A34 RID: 6708 RVA: 0x004F7E69 File Offset: 0x004F6069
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

		// Token: 0x06001A35 RID: 6709 RVA: 0x004F7EA8 File Offset: 0x004F60A8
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

		// Token: 0x06001A36 RID: 6710 RVA: 0x004F7EE2 File Offset: 0x004F60E2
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

		// Token: 0x06001A37 RID: 6711 RVA: 0x004F7F17 File Offset: 0x004F6117
		public static void ClearChestLocation(int x, int y)
		{
			WorldUtils.ClearTile(x, y, true);
			WorldUtils.ClearTile(x - 1, y, true);
			WorldUtils.ClearTile(x, y - 1, true);
			WorldUtils.ClearTile(x - 1, y - 1, true);
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x004F7F44 File Offset: 0x004F6144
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

		// Token: 0x06001A39 RID: 6713 RVA: 0x004F7FDD File Offset: 0x004F61DD
		public static void DebugRegen()
		{
			WorldGen.GenerateWorld(null, null);
			Main.NewText("World Regen Complete.", byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x004F8000 File Offset: 0x004F6200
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
