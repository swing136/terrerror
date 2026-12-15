using System;
using Terraria.GameContent.Generation.Dungeon;
using Terraria.ID;
using Terraria.Testing;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation
{
	// Token: 0x02000854 RID: 2132
	public class TeleporterGenerator
	{
		// Token: 0x06004375 RID: 17269 RVA: 0x006474F6 File Offset: 0x006456F6
		public TeleporterGenerator(UnifiedRandom genRand, int pairsToPlace, int minDistanceBetweenTeleporters, int totalAttempts)
		{
			this._genRand = genRand;
			this._pairsToPlace = pairsToPlace;
			this._minDistanceBetweenTeleporters = minDistanceBetweenTeleporters;
			this._totalAttempts = totalAttempts;
		}

		// Token: 0x06004376 RID: 17270 RVA: 0x00647524 File Offset: 0x00645724
		public void PlaceTeleporters()
		{
			int i = 0;
			this._placementFlags = TeleporterGenerator.PlacementFlags.None;
			while ((float)i < (float)this._totalAttempts * 0.5f)
			{
				if (this.TryPlaceTeleporterPair() && this._totalPlaced >= this._pairsToPlace)
				{
					return;
				}
				i++;
			}
			this._placementFlags |= TeleporterGenerator.PlacementFlags.ForceSupports;
			int minDistanceBetweenTeleporters = this._minDistanceBetweenTeleporters;
			this._minDistanceBetweenTeleporters = minDistanceBetweenTeleporters / 2;
			while ((float)i < (float)this._totalAttempts * 0.75f)
			{
				if (this.TryPlaceTeleporterPair() && this._totalPlaced >= this._pairsToPlace)
				{
					return;
				}
				i++;
			}
			this._placementFlags |= TeleporterGenerator.PlacementFlags.ClearTiles;
			this._minDistanceBetweenTeleporters = minDistanceBetweenTeleporters / 3;
			while (i < this._totalAttempts)
			{
				if (this.TryPlaceTeleporterPair() && this._totalPlaced >= this._pairsToPlace)
				{
					return;
				}
				i++;
			}
		}

		// Token: 0x06004377 RID: 17271 RVA: 0x006475F4 File Offset: 0x006457F4
		private bool TryPlaceTeleporterPair()
		{
			int num;
			int num2;
			if (!this.TryFindTeleporterSpot(out num, out num2))
			{
				return false;
			}
			int num3 = 500;
			int num4;
			int num5;
			while (!this.TryFindTeleporterSpot(out num4, out num5))
			{
				num3--;
				if (num3 <= 0)
				{
					break;
				}
			}
			if (num3 == 0)
			{
				return false;
			}
			if (this._placementFlags.HasFlag(TeleporterGenerator.PlacementFlags.ForceSupports))
			{
				this.CleanUpSupport(num, num2);
				this.CleanUpSupport(num4, num5);
			}
			if (this._placementFlags.HasFlag(TeleporterGenerator.PlacementFlags.ClearTiles))
			{
				this.ClearAreaAboveTeleporter(num, num2);
				this.ClearAreaAboveTeleporter(num4, num5);
			}
			this.PlaceTeleporter(num, num2);
			this.PlaceTeleporter(num4, num5);
			WorldGen.AddWireFromPointToPoint(num, num2, num4, num5, this._wireColor, false);
			this._totalPlaced++;
			this._wireColor++;
			if (this._wireColor > 3)
			{
				this._wireColor = 1;
			}
			return true;
		}

		// Token: 0x06004378 RID: 17272 RVA: 0x006476D4 File Offset: 0x006458D4
		private bool TryFindTeleporterSpot(out int x, out int y)
		{
			x = this._genRand.Next(WorldGen.beachDistance, Main.maxTilesX - WorldGen.beachDistance);
			y = 0;
			if (WorldGen.skyblockWorldGen)
			{
				if (this._totalPlaced == 0)
				{
					y = 50;
				}
				else
				{
					y = this._genRand.Next(50, Main.UnderworldLayer - 100);
				}
			}
			else
			{
				y = this._genRand.Next((int)Main.worldSurface, Main.UnderworldLayer - 100);
			}
			if (Main.tile[x, y].active())
			{
				return false;
			}
			bool flag = false;
			Tile tile = Main.tile[x, y + 1];
			while (!tile.active())
			{
				y++;
				if (y > Main.UnderworldLayer)
				{
					flag = true;
					break;
				}
				tile = Main.tile[x, y + 1];
			}
			return !flag && Main.tileSolid[(int)tile.type] && this.CanPutTeleporterHere(x, y);
		}

		// Token: 0x06004379 RID: 17273 RVA: 0x006477C0 File Offset: 0x006459C0
		private bool CanPutTeleporterHere(int tileX, int tileY)
		{
			Tile tile = Main.tile[tileX - 1, tileY + 1];
			Tile tile2 = Main.tile[tileX, tileY + 1];
			Tile tile3 = Main.tile[tileX + 1, tileY + 1];
			if (Main.tileFrameImportant[(int)tile.type] || Main.tileFrameImportant[(int)tile2.type] || Main.tileFrameImportant[(int)tile3.type])
			{
				return false;
			}
			if (!this._placementFlags.HasFlag(TeleporterGenerator.PlacementFlags.ForceSupports) && (!WorldGen.SolidTile(tileX - 1, tileY + 1, false) || !WorldGen.SolidTile(tileX, tileY + 1, false) || !WorldGen.SolidTile(tileX + 1, tileY + 1, false)))
			{
				return false;
			}
			if (Main.wallDungeon[(int)Main.tile[tileX, tileY].wall] || Main.tile[tileX, tileY].wall == 87 || Main.tile[tileX, tileY].wall == 86 || TileID.Sets.Clouds[(int)Main.tile[tileX, tileY + 1].type])
			{
				return false;
			}
			if (WorldGen.SecretSeed.dualDungeons.Enabled && DungeonUtils.InAnyPotentialDungeonBounds(tileX, tileY, 0, false))
			{
				return false;
			}
			if (Math.Abs(tileX - Main.spawnTileX) + Math.Abs(tileY - Main.spawnTileY) < 20)
			{
				return false;
			}
			if (WorldGen.IsTileNearby(tileX, tileY, 235, this._minDistanceBetweenTeleporters))
			{
				return false;
			}
			for (int i = tileX - 1; i <= tileX + 1; i++)
			{
				for (int j = tileY - 3; j <= tileY; j++)
				{
					Tile tile4 = Main.tile[i, j];
					if (tile4.liquid > 0 && tile4.liquidType() > 0)
					{
						return false;
					}
					if (tile4.active() && (!this._placementFlags.HasFlag(TeleporterGenerator.PlacementFlags.ClearTiles) || !WorldGen.CanKillTile(i, j)))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x0600437A RID: 17274 RVA: 0x00647990 File Offset: 0x00645B90
		private void ClearAreaAboveTeleporter(int tileX, int tileY)
		{
			for (int i = tileX - 1; i <= tileX + 1; i++)
			{
				for (int j = tileY - 3; j <= tileY; j++)
				{
					Tile tile;
					this.ClearTile(i, j, out tile);
				}
			}
		}

		// Token: 0x0600437B RID: 17275 RVA: 0x006479C8 File Offset: 0x00645BC8
		private void CleanUpSupport(int x, int y)
		{
			Tile tile;
			this.ClearTile(x - 1, y, out tile);
			Tile tile2;
			this.ClearTile(x, y, out tile2);
			Tile tile3;
			this.ClearTile(x + 1, y, out tile3);
			Tile tile4 = Main.tile[x - 1, y + 1];
			Tile tile5 = Main.tile[x, y + 1];
			Tile tile6 = Main.tile[x + 1, y + 1];
			ushort fallbackType = (tile5.active() && Main.tileSolid[(int)tile5.type] && !Main.tileFrameImportant[(int)tile5.type]) ? tile5.type : 1;
			this.PlaceSupport(tile4, fallbackType);
			this.PlaceSupport(tile5, fallbackType);
			this.PlaceSupport(tile6, fallbackType);
		}

		// Token: 0x0600437C RID: 17276 RVA: 0x00647A7C File Offset: 0x00645C7C
		private void PlaceSupport(Tile tile, ushort fallbackType)
		{
			bool flag = false;
			if (!tile.active())
			{
				flag = true;
				tile.active(true);
			}
			if (flag || !Main.tileSolid[(int)tile.type])
			{
				tile.type = fallbackType;
			}
			tile.ClearSlope();
		}

		// Token: 0x0600437D RID: 17277 RVA: 0x00647ABA File Offset: 0x00645CBA
		private void ClearTile(int x, int y, out Tile tile)
		{
			tile = Main.tile[x, y];
			if (!tile.active())
			{
				return;
			}
			Invariant.Assert(WorldGen.CanKillTile(x, y), "Trying to clear tile that can't be killed.");
			tile.ClearTile();
			tile.ClearBlockPaintAndCoating();
		}

		// Token: 0x0600437E RID: 17278 RVA: 0x00647AF4 File Offset: 0x00645CF4
		private void PlaceTeleporter(int x, int y)
		{
			WorldGen.PlaceTile(x, y, 235, false, false, -1, 0);
			Invariant.Assert(Main.tile[x, y].active() && Main.tile[x, y].type == 235, "Failed to place teleporter.");
			WorldGen.PlaceTile(x, y - 1, 135, true, false, -1, 4);
			WorldGen.AddWire(x, y - 1, this._wireColor);
			WorldGen.AddWire(x, y, this._wireColor);
		}

		// Token: 0x04006E99 RID: 28313
		private UnifiedRandom _genRand;

		// Token: 0x04006E9A RID: 28314
		private int _pairsToPlace;

		// Token: 0x04006E9B RID: 28315
		private int _minDistanceBetweenTeleporters;

		// Token: 0x04006E9C RID: 28316
		private int _totalAttempts;

		// Token: 0x04006E9D RID: 28317
		private int _totalPlaced;

		// Token: 0x04006E9E RID: 28318
		private int _wireColor = 1;

		// Token: 0x04006E9F RID: 28319
		private TeleporterGenerator.PlacementFlags _placementFlags;

		// Token: 0x02000855 RID: 2133
		[Flags]
		private enum PlacementFlags
		{
			// Token: 0x04006EA1 RID: 28321
			None = 0,
			// Token: 0x04006EA2 RID: 28322
			ForceSupports = 1,
			// Token: 0x04006EA3 RID: 28323
			ClearTiles = 2
		}
	}
}
