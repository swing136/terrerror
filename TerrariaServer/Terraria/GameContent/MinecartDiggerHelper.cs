using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Achievements;

namespace Terraria.GameContent
{
	// Token: 0x02000517 RID: 1303
	public class MinecartDiggerHelper
	{
		// Token: 0x06002FD9 RID: 12249 RVA: 0x005B7228 File Offset: 0x005B5428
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

		// Token: 0x06002FDA RID: 12250 RVA: 0x005B73A6 File Offset: 0x005B55A6
		private bool CanConsumeATrackItem(Player player)
		{
			return this.FindMinecartTrackItem(player) != null;
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x005B73B4 File Offset: 0x005B55B4
		private void ConsumeATrackItem(Player player)
		{
			Item item = this.FindMinecartTrackItem(player);
			item.stack--;
			if (item.stack == 0)
			{
				item.TurnToAir();
			}
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x005B73E8 File Offset: 0x005B55E8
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

		// Token: 0x06002FDD RID: 12253 RVA: 0x005B744C File Offset: 0x005B564C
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

		// Token: 0x06002FDE RID: 12254 RVA: 0x005B74BC File Offset: 0x005B56BC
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

		// Token: 0x06002FDF RID: 12255 RVA: 0x005B7530 File Offset: 0x005B5730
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

		// Token: 0x06002FE0 RID: 12256 RVA: 0x005B75B1 File Offset: 0x005B57B1
		private bool DoTheTracksConnectProperly(Point tileCoordsOfFrontWheel, Point tileCoordsWeWantToReach)
		{
			return this.AlreadyLeadsIntoWantedTrack(tileCoordsOfFrontWheel, tileCoordsWeWantToReach);
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x005B75BC File Offset: 0x005B57BC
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

		// Token: 0x06002FE2 RID: 12258 RVA: 0x005B7626 File Offset: 0x005B5826
		private bool HasPickPower(Player player, int x, int y)
		{
			return player.HasEnoughPickPowerToHurtTile(x, y);
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x005B7638 File Offset: 0x005B5838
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

		// Token: 0x06002FE4 RID: 12260 RVA: 0x005B7690 File Offset: 0x005B5890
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

		// Token: 0x06002FE5 RID: 12261 RVA: 0x005B76CC File Offset: 0x005B58CC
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

		// Token: 0x04006007 RID: 24583
		public static MinecartDiggerHelper Instance = new MinecartDiggerHelper();
	}
}
