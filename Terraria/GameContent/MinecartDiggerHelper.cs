using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Achievements;

namespace Terraria.GameContent
{
	// Token: 0x02000567 RID: 1383
	public class MinecartDiggerHelper
	{
		// Token: 0x0600312B RID: 12587 RVA: 0x005BED98 File Offset: 0x005BCF98
		public void TryDigging(Player player, Vector2 trackWorldPosition, int digDirectionX, int digDirectionY)
		{
			digDirectionY = 0;
			Point point = trackWorldPosition.ToTileCoordinates();
			if (Framing.GetTileSafely(point).type != 314)
			{
				return;
			}
			if ((double)point.Y < Main.worldSurface)
			{
				return;
			}
			Point point2 = point;
			point2.X += digDirectionX;
			point2.Y += digDirectionY;
			if (this.AlreadyLeadsIntoWantedTrack(point, point2))
			{
				return;
			}
			if (digDirectionY == 0)
			{
				if (this.AlreadyLeadsIntoWantedTrack(point, new Point(point2.X, point2.Y - 1)))
				{
					return;
				}
				if (this.AlreadyLeadsIntoWantedTrack(point, new Point(point2.X, point2.Y + 1)))
				{
					return;
				}
			}
			int num = 5;
			if (digDirectionY != 0)
			{
				num = 5;
			}
			Point point3 = point2;
			Point point4 = point3;
			point4.Y -= num - 1;
			int x = point4.X;
			for (int i = point4.Y; i <= point3.Y; i++)
			{
				if (!this.CanGetPastTile(x, i) || !this.HasPickPower(player, x, i))
				{
					return;
				}
			}
			if (!this.CanConsumeATrackItem(player))
			{
				return;
			}
			int x2 = point4.X;
			for (int j = point4.Y; j <= point3.Y; j++)
			{
				this.MineTheTileIfNecessary(x2, j);
			}
			this.ConsumeATrackItem(player);
			this.PlaceATrack(point2.X, point2.Y);
			player.velocity.X = MathHelper.Clamp(player.velocity.X, -1f, 1f);
			if (!this.DoTheTracksConnectProperly(point, point2))
			{
				this.CorrectTrackConnections(point, point2);
			}
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x005BEF16 File Offset: 0x005BD116
		private bool CanConsumeATrackItem(Player player)
		{
			return this.FindMinecartTrackItem(player) != null;
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x005BEF24 File Offset: 0x005BD124
		private void ConsumeATrackItem(Player player)
		{
			Item item = this.FindMinecartTrackItem(player);
			item.stack--;
			if (item.stack == 0)
			{
				item.TurnToAir();
			}
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x005BEF58 File Offset: 0x005BD158
		private Item FindMinecartTrackItem(Player player)
		{
			Item result = null;
			for (int i = 0; i < 58; i++)
			{
				if (player.selectedItem != i || (player.itemAnimation <= 0 && player.reuseDelay <= 0 && player.itemTime <= 0))
				{
					Item item = player.inventory[i];
					if (item.type == 2340 && item.stack > 0)
					{
						result = item;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x005BEFBC File Offset: 0x005BD1BC
		private void PoundTrack(Point spot)
		{
			if (Main.tile[spot.X, spot.Y].type != 314)
			{
				return;
			}
			if (Minecart.FrameTrack(spot.X, spot.Y, true, false) && Main.netMode == 1)
			{
				NetMessage.SendData(17, -1, -1, null, 15, (float)spot.X, (float)spot.Y, 1f, 0, 0, 0);
			}
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x005BF02C File Offset: 0x005BD22C
		private bool AlreadyLeadsIntoWantedTrack(Point tileCoordsOfFrontWheel, Point tileCoordsWeWantToReach)
		{
			Tile tileSafely = Framing.GetTileSafely(tileCoordsOfFrontWheel);
			Tile tileSafely2 = Framing.GetTileSafely(tileCoordsWeWantToReach);
			if (!tileSafely.active() || tileSafely.type != 314)
			{
				return false;
			}
			if (!tileSafely2.active() || tileSafely2.type != 314)
			{
				return false;
			}
			int? expectedYOffsetForLeft;
			int? expectedYOffsetForRight;
			int? expectedYOffsetForLeft2;
			int? expectedYOffsetForRight2;
			MinecartDiggerHelper.GetExpectedDirections(tileCoordsOfFrontWheel, tileCoordsWeWantToReach, out expectedYOffsetForLeft, out expectedYOffsetForRight, out expectedYOffsetForLeft2, out expectedYOffsetForRight2);
			return Minecart.GetAreExpectationsForSidesMet(tileCoordsOfFrontWheel, expectedYOffsetForLeft, expectedYOffsetForRight) && Minecart.GetAreExpectationsForSidesMet(tileCoordsWeWantToReach, expectedYOffsetForLeft2, expectedYOffsetForRight2);
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x005BF0A0 File Offset: 0x005BD2A0
		private static void GetExpectedDirections(Point startCoords, Point endCoords, out int? expectedStartLeft, out int? expectedStartRight, out int? expectedEndLeft, out int? expectedEndRight)
		{
			int num = endCoords.Y - startCoords.Y;
			int num2 = endCoords.X - startCoords.X;
			expectedStartLeft = null;
			expectedStartRight = null;
			expectedEndLeft = null;
			expectedEndRight = null;
			if (num2 == -1)
			{
				expectedStartLeft = new int?(num);
				expectedEndRight = new int?(-num);
			}
			if (num2 == 1)
			{
				expectedStartRight = new int?(num);
				expectedEndLeft = new int?(-num);
			}
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x005BF121 File Offset: 0x005BD321
		private bool DoTheTracksConnectProperly(Point tileCoordsOfFrontWheel, Point tileCoordsWeWantToReach)
		{
			return this.AlreadyLeadsIntoWantedTrack(tileCoordsOfFrontWheel, tileCoordsWeWantToReach);
		}

		// Token: 0x06003133 RID: 12595 RVA: 0x005BF12C File Offset: 0x005BD32C
		private void CorrectTrackConnections(Point startCoords, Point endCoords)
		{
			int? expectedYOffsetForLeft;
			int? expectedYOffsetForRight;
			int? expectedYOffsetForLeft2;
			int? expectedYOffsetForRight2;
			MinecartDiggerHelper.GetExpectedDirections(startCoords, endCoords, out expectedYOffsetForLeft, out expectedYOffsetForRight, out expectedYOffsetForLeft2, out expectedYOffsetForRight2);
			Tile tileSafely = Framing.GetTileSafely(startCoords);
			Tile tileSafely2 = Framing.GetTileSafely(endCoords);
			if (tileSafely.active() && tileSafely.type == 314)
			{
				Minecart.TryFittingTileOrientation(startCoords, expectedYOffsetForLeft, expectedYOffsetForRight);
			}
			if (tileSafely2.active() && tileSafely2.type == 314)
			{
				Minecart.TryFittingTileOrientation(endCoords, expectedYOffsetForLeft2, expectedYOffsetForRight2);
			}
		}

		// Token: 0x06003134 RID: 12596 RVA: 0x005BF196 File Offset: 0x005BD396
		private bool HasPickPower(Player player, int x, int y)
		{
			return player.HasEnoughPickPowerToHurtTile(x, y);
		}

		// Token: 0x06003135 RID: 12597 RVA: 0x005BF1A8 File Offset: 0x005BD3A8
		private bool CanGetPastTile(int x, int y)
		{
			if (WorldGen.CheckTileBreakability(x, y) != 0)
			{
				return false;
			}
			if (WorldGen.CheckTileBreakability2_ShouldTileSurvive(x, y))
			{
				return false;
			}
			Tile tile = Main.tile[x, y];
			return !tile.active() || ((tile.type != 26 || Main.hardMode) && WorldGen.CanKillTile(x, y));
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x005BF200 File Offset: 0x005BD400
		private void PlaceATrack(int x, int y)
		{
			int num = 314;
			int num2 = 0;
			if (!WorldGen.PlaceTile(x, y, num, false, false, Main.myPlayer, num2))
			{
				return;
			}
			NetMessage.SendData(17, -1, -1, null, 1, (float)x, (float)y, (float)num, num2, 0, 0);
		}

		// Token: 0x06003137 RID: 12599 RVA: 0x005BF23C File Offset: 0x005BD43C
		private void MineTheTileIfNecessary(int x, int y)
		{
			AchievementsHelper.CurrentlyMining = true;
			if (Main.tile[x, y].active())
			{
				WorldGen.KillTile(x, y, false, false, false);
				NetMessage.SendData(17, -1, -1, null, 0, (float)x, (float)y, 0f, 0, 0, 0);
			}
			AchievementsHelper.CurrentlyMining = false;
		}

		// Token: 0x040060F4 RID: 24820
		public static MinecartDiggerHelper Instance = new MinecartDiggerHelper();
	}
}
