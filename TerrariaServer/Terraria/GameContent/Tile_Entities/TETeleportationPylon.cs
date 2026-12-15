using System;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020006E3 RID: 1763
	public class TETeleportationPylon : TileEntityType<TETeleportationPylon>
	{
		// Token: 0x06003D05 RID: 15621 RVA: 0x00623BE4 File Offset: 0x00621DE4
		public override void NetPlaceEntityAttempt(int x, int y)
		{
			TeleportPylonType pylonType;
			if (!this.TryGetPylonTypeFromTileCoords(x, y, out pylonType))
			{
				TETeleportationPylon.RejectPlacementFromNet(x, y);
				return;
			}
			if (Main.PylonSystem.HasPylonOfType(pylonType))
			{
				TETeleportationPylon.RejectPlacementFromNet(x, y);
				return;
			}
			base.NetPlaceEntityAttempt(x, y);
		}

		// Token: 0x06003D06 RID: 15622 RVA: 0x00623C22 File Offset: 0x00621E22
		public bool TryGetPylonType(out TeleportPylonType pylonType)
		{
			return this.TryGetPylonTypeFromTileCoords((int)this.Position.X, (int)this.Position.Y, out pylonType);
		}

		// Token: 0x06003D07 RID: 15623 RVA: 0x00623C44 File Offset: 0x00621E44
		private static void RejectPlacementFromNet(int x, int y)
		{
			WorldGen.KillTile(x, y, false, false, false);
			if (Main.netMode == 2)
			{
				NetMessage.SendData(17, -1, -1, null, 0, (float)x, (float)y, 0f, 0, 0, 0);
			}
		}

		// Token: 0x06003D08 RID: 15624 RVA: 0x00623C7A File Offset: 0x00621E7A
		public override void OnPlaced()
		{
			Main.PylonSystem.RequestImmediateUpdate();
		}

		// Token: 0x06003D09 RID: 15625 RVA: 0x00623C7A File Offset: 0x00621E7A
		public override void OnRemoved()
		{
			Main.PylonSystem.RequestImmediateUpdate();
		}

		// Token: 0x06003D0A RID: 15626 RVA: 0x00623C88 File Offset: 0x00621E88
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				this.Position.X,
				"x  ",
				this.Position.Y,
				"y"
			});
		}

		// Token: 0x06003D0B RID: 15627 RVA: 0x00623CD8 File Offset: 0x00621ED8
		public static void Framing_CheckTile(int callX, int callY)
		{
			if (WorldGen.destroyObject)
			{
				return;
			}
			Tile tileSafely = Framing.GetTileSafely(callX, callY);
			int num = callX - (int)(tileSafely.frameX / 18 % 3);
			int num2 = callY - (int)(tileSafely.frameY / 18 % 4);
			int pylonStyleFromTile = TETeleportationPylon.GetPylonStyleFromTile(tileSafely);
			bool flag = false;
			for (int i = num; i < num + 3; i++)
			{
				for (int j = num2; j < num2 + 4; j++)
				{
					Tile tile = Main.tile[i, j];
					if (tile == null)
					{
						return;
					}
					if (!tile.active() || tile.type != 597)
					{
						flag = true;
					}
				}
			}
			if (!WorldGen.SolidTileAllowBottomSlope(num, num2 + 4) || !WorldGen.SolidTileAllowBottomSlope(num + 1, num2 + 4) || !WorldGen.SolidTileAllowBottomSlope(num + 2, num2 + 4))
			{
				flag = true;
			}
			if (flag)
			{
				TileEntityType<TETeleportationPylon>.Kill(num, num2);
				int pylonItemTypeFromTileStyle = TETeleportationPylon.GetPylonItemTypeFromTileStyle(pylonStyleFromTile);
				Item.NewItem(new EntitySource_TileBreak(num, num2), num * 16, num2 * 16, 48, 64, pylonItemTypeFromTileStyle, 1, false, 0, NewItemOwnership.None, null, null);
				WorldGen.destroyObject = true;
				for (int k = num; k < num + 3; k++)
				{
					for (int l = num2; l < num2 + 4; l++)
					{
						if (Main.tile[k, l].active() && Main.tile[k, l].type == 597)
						{
							WorldGen.KillTile(k, l, false, false, false);
						}
					}
				}
				WorldGen.destroyObject = false;
			}
		}

		// Token: 0x06003D0C RID: 15628 RVA: 0x00623E45 File Offset: 0x00622045
		public static int GetPylonStyleFromTile(Tile tile)
		{
			return (int)(tile.frameX / 54);
		}

		// Token: 0x06003D0D RID: 15629 RVA: 0x00623E50 File Offset: 0x00622050
		public static int GetPylonItemTypeFromTileStyle(int style)
		{
			switch (style)
			{
			case 1:
				return 4875;
			case 2:
				return 4916;
			case 3:
				return 4917;
			case 4:
				return 4918;
			case 5:
				return 4919;
			case 6:
				return 4920;
			case 7:
				return 4921;
			case 8:
				return 4951;
			case 9:
				return 5652;
			case 10:
				return 5653;
			default:
				return 4876;
			}
		}

		// Token: 0x06003D0E RID: 15630 RVA: 0x00623ED0 File Offset: 0x006220D0
		public override bool IsTileValidForEntity(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 597 && Main.tile[x, y].frameY == 0 && Main.tile[x, y].frameX % 54 == 0;
		}

		// Token: 0x06003D0F RID: 15631 RVA: 0x00623F34 File Offset: 0x00622134
		public static int PlacementPreviewHook_AfterPlacement(int x, int y, int type = 597, int style = 0, int direction = 1, int alternate = 0)
		{
			if (Main.netMode == 1)
			{
				NetMessage.SendTileSquare(Main.myPlayer, x - 1, y - 3, 3, 4, TileChangeType.None);
				NetMessage.SendData(87, -1, -1, null, x + -1, (float)(y + -3), (float)TileEntityType<TETeleportationPylon>.EntityTypeID, 0f, 0, 0, 0);
				return -1;
			}
			return TileEntityType<TETeleportationPylon>.Place(x + -1, y + -3);
		}

		// Token: 0x06003D10 RID: 15632 RVA: 0x00623F8C File Offset: 0x0062218C
		public static int PlacementPreviewHook_CheckIfCanPlace(int x, int y, int type = 597, int style = 0, int direction = 1, int alternate = 0)
		{
			TeleportPylonType pylonTypeFromPylonTileStyle = TETeleportationPylon.GetPylonTypeFromPylonTileStyle(style);
			if (Main.PylonSystem.HasPylonOfType(pylonTypeFromPylonTileStyle))
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06003D11 RID: 15633 RVA: 0x00623FB0 File Offset: 0x006221B0
		private bool TryGetPylonTypeFromTileCoords(int x, int y, out TeleportPylonType pylonType)
		{
			pylonType = TeleportPylonType.SurfacePurity;
			Tile tile = Main.tile[x, y];
			if (tile == null || !tile.active() || tile.type != 597)
			{
				return false;
			}
			int pylonStyle = (int)(tile.frameX / 54);
			pylonType = TETeleportationPylon.GetPylonTypeFromPylonTileStyle(pylonStyle);
			return true;
		}

		// Token: 0x06003D12 RID: 15634 RVA: 0x00623FFA File Offset: 0x006221FA
		private static TeleportPylonType GetPylonTypeFromPylonTileStyle(int pylonStyle)
		{
			return (TeleportPylonType)pylonStyle;
		}

		// Token: 0x04006B1D RID: 27421
		private const int MyTileID = 597;

		// Token: 0x04006B1E RID: 27422
		public const int entityTileWidth = 3;

		// Token: 0x04006B1F RID: 27423
		public const int entityTileHeight = 4;
	}
}
