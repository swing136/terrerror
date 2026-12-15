using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameInput;

namespace Terraria.GameContent
{
	// Token: 0x020004DE RID: 1246
	public class DoorOpeningHelper
	{
		// Token: 0x06002EBA RID: 11962 RVA: 0x005AF933 File Offset: 0x005ADB33
		public void AllowOpeningDoorsByVelocityAloneForATime(int timeInFramesToAllow)
		{
			this._timeWeCanOpenDoorsUsingVelocityAlone = timeInFramesToAllow;
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x005AF93C File Offset: 0x005ADB3C
		public void Update(Player player)
		{
			this.LookForDoorsToClose(player);
			if (this.ShouldTryOpeningDoors())
			{
				this.LookForDoorsToOpen(player);
			}
			if (this._timeWeCanOpenDoorsUsingVelocityAlone > 0)
			{
				this._timeWeCanOpenDoorsUsingVelocityAlone--;
			}
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x005AF96C File Offset: 0x005ADB6C
		private bool ShouldTryOpeningDoors()
		{
			switch (DoorOpeningHelper.PreferenceSettings)
			{
			default:
				return false;
			case DoorOpeningHelper.DoorAutoOpeningPreference.EnabledForGamepadOnly:
				return PlayerInput.UsingGamepad;
			case DoorOpeningHelper.DoorAutoOpeningPreference.EnabledForEverything:
				return true;
			}
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x005AF99C File Offset: 0x005ADB9C
		public static void CyclePreferences()
		{
			switch (DoorOpeningHelper.PreferenceSettings)
			{
			case DoorOpeningHelper.DoorAutoOpeningPreference.Disabled:
				DoorOpeningHelper.PreferenceSettings = DoorOpeningHelper.DoorAutoOpeningPreference.EnabledForEverything;
				return;
			case DoorOpeningHelper.DoorAutoOpeningPreference.EnabledForGamepadOnly:
				DoorOpeningHelper.PreferenceSettings = DoorOpeningHelper.DoorAutoOpeningPreference.Disabled;
				return;
			case DoorOpeningHelper.DoorAutoOpeningPreference.EnabledForEverything:
				DoorOpeningHelper.PreferenceSettings = DoorOpeningHelper.DoorAutoOpeningPreference.EnabledForGamepadOnly;
				return;
			default:
				return;
			}
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x005AF9D8 File Offset: 0x005ADBD8
		public void LookForDoorsToClose(Player player)
		{
			DoorOpeningHelper.PlayerInfoForClosingDoors playerInfoForClosingDoor = this.GetPlayerInfoForClosingDoor(player);
			for (int i = this._ongoingOpenDoors.Count - 1; i >= 0; i--)
			{
				DoorOpeningHelper.DoorOpenCloseTogglingInfo doorOpenCloseTogglingInfo = this._ongoingOpenDoors[i];
				DoorOpeningHelper.DoorCloseAttemptResult doorCloseAttemptResult = doorOpenCloseTogglingInfo.handler.TryCloseDoor(doorOpenCloseTogglingInfo, playerInfoForClosingDoor);
				if (doorCloseAttemptResult != DoorOpeningHelper.DoorCloseAttemptResult.StillInDoorArea)
				{
					this._ongoingOpenDoors.RemoveAt(i);
				}
			}
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x005AFA30 File Offset: 0x005ADC30
		private DoorOpeningHelper.PlayerInfoForClosingDoors GetPlayerInfoForClosingDoor(Player player)
		{
			return new DoorOpeningHelper.PlayerInfoForClosingDoors
			{
				hitboxToNotCloseDoor = player.Hitbox
			};
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x005AFA54 File Offset: 0x005ADC54
		public void LookForDoorsToOpen(Player player)
		{
			DoorOpeningHelper.PlayerInfoForOpeningDoors playerInfoForOpeningDoor = this.GetPlayerInfoForOpeningDoor(player);
			if (playerInfoForOpeningDoor.intendedOpeningDirection == 0 && player.velocity.X == 0f)
			{
				return;
			}
			Point tileCoords = default(Point);
			for (int i = playerInfoForOpeningDoor.tileCoordSpaceForCheckingForDoors.Left; i <= playerInfoForOpeningDoor.tileCoordSpaceForCheckingForDoors.Right; i++)
			{
				for (int j = playerInfoForOpeningDoor.tileCoordSpaceForCheckingForDoors.Top; j <= playerInfoForOpeningDoor.tileCoordSpaceForCheckingForDoors.Bottom; j++)
				{
					tileCoords.X = i;
					tileCoords.Y = j;
					this.TryAutoOpeningDoor(tileCoords, playerInfoForOpeningDoor);
				}
			}
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x005AFAE8 File Offset: 0x005ADCE8
		private DoorOpeningHelper.PlayerInfoForOpeningDoors GetPlayerInfoForOpeningDoor(Player player)
		{
			int num = player.controlRight.ToInt() - player.controlLeft.ToInt();
			int playerGravityDirection = (int)player.gravDir;
			Rectangle hitbox = player.Hitbox;
			hitbox.Y -= -1;
			hitbox.Height += -2;
			float num2 = player.GetAutoDoorVelocityContribution();
			if (num == 0 && this._timeWeCanOpenDoorsUsingVelocityAlone == 0)
			{
				num2 = 0f;
			}
			float value = (float)num + num2;
			int num3 = Math.Sign(value) * (int)Math.Ceiling((double)Math.Abs(value));
			hitbox.X += num3;
			if (num == 0)
			{
				num = Math.Sign(value);
			}
			Rectangle hitbox2;
			Rectangle value2 = hitbox2 = player.Hitbox;
			hitbox2.X += num3;
			Rectangle r = Rectangle.Union(value2, hitbox2);
			Point point = r.TopLeft().ToTileCoordinates();
			Point point2 = r.BottomRight().ToTileCoordinates();
			Rectangle tileCoordSpaceForCheckingForDoors = new Rectangle(point.X, point.Y, point2.X - point.X, point2.Y - point.Y);
			return new DoorOpeningHelper.PlayerInfoForOpeningDoors
			{
				hitboxToOpenDoor = hitbox,
				intendedOpeningDirection = num,
				playerGravityDirection = playerGravityDirection,
				tileCoordSpaceForCheckingForDoors = tileCoordSpaceForCheckingForDoors
			};
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x005AFC18 File Offset: 0x005ADE18
		private void TryAutoOpeningDoor(Point tileCoords, DoorOpeningHelper.PlayerInfoForOpeningDoors playerInfo)
		{
			DoorOpeningHelper.DoorAutoHandler doorAutoHandler;
			if (!this.TryGetHandler(tileCoords, out doorAutoHandler))
			{
				return;
			}
			DoorOpeningHelper.DoorOpenCloseTogglingInfo doorOpenCloseTogglingInfo = doorAutoHandler.ProvideInfo(tileCoords);
			if (!doorAutoHandler.TryOpenDoor(doorOpenCloseTogglingInfo, playerInfo))
			{
				return;
			}
			this._ongoingOpenDoors.Add(doorOpenCloseTogglingInfo);
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x005AFC50 File Offset: 0x005ADE50
		private bool TryGetHandler(Point tileCoords, out DoorOpeningHelper.DoorAutoHandler infoProvider)
		{
			infoProvider = null;
			if (!WorldGen.InWorld(tileCoords.X, tileCoords.Y, 3))
			{
				return false;
			}
			Tile tile = Main.tile[tileCoords.X, tileCoords.Y];
			return tile != null && this._handlerByTileType.TryGetValue((int)tile.type, out infoProvider);
		}

		// Token: 0x04005F2C RID: 24364
		public static DoorOpeningHelper.DoorAutoOpeningPreference PreferenceSettings = DoorOpeningHelper.DoorAutoOpeningPreference.EnabledForEverything;

		// Token: 0x04005F2D RID: 24365
		private Dictionary<int, DoorOpeningHelper.DoorAutoHandler> _handlerByTileType = new Dictionary<int, DoorOpeningHelper.DoorAutoHandler>
		{
			{
				10,
				new DoorOpeningHelper.CommonDoorOpeningInfoProvider()
			},
			{
				388,
				new DoorOpeningHelper.TallGateOpeningInfoProvider()
			}
		};

		// Token: 0x04005F2E RID: 24366
		private List<DoorOpeningHelper.DoorOpenCloseTogglingInfo> _ongoingOpenDoors = new List<DoorOpeningHelper.DoorOpenCloseTogglingInfo>();

		// Token: 0x04005F2F RID: 24367
		private int _timeWeCanOpenDoorsUsingVelocityAlone;

		// Token: 0x020004DF RID: 1247
		public enum DoorAutoOpeningPreference
		{
			// Token: 0x04005F31 RID: 24369
			Disabled,
			// Token: 0x04005F32 RID: 24370
			EnabledForGamepadOnly,
			// Token: 0x04005F33 RID: 24371
			EnabledForEverything
		}

		// Token: 0x020004E0 RID: 1248
		private enum DoorCloseAttemptResult
		{
			// Token: 0x04005F35 RID: 24373
			StillInDoorArea,
			// Token: 0x04005F36 RID: 24374
			ClosedDoor,
			// Token: 0x04005F37 RID: 24375
			FailedToCloseDoor,
			// Token: 0x04005F38 RID: 24376
			DoorIsInvalidated
		}

		// Token: 0x020004E1 RID: 1249
		private struct DoorOpenCloseTogglingInfo
		{
			// Token: 0x04005F39 RID: 24377
			public Point tileCoordsForToggling;

			// Token: 0x04005F3A RID: 24378
			public DoorOpeningHelper.DoorAutoHandler handler;
		}

		// Token: 0x020004E2 RID: 1250
		private struct PlayerInfoForOpeningDoors
		{
			// Token: 0x04005F3B RID: 24379
			public Rectangle hitboxToOpenDoor;

			// Token: 0x04005F3C RID: 24380
			public int intendedOpeningDirection;

			// Token: 0x04005F3D RID: 24381
			public int playerGravityDirection;

			// Token: 0x04005F3E RID: 24382
			public Rectangle tileCoordSpaceForCheckingForDoors;
		}

		// Token: 0x020004E3 RID: 1251
		private struct PlayerInfoForClosingDoors
		{
			// Token: 0x04005F3F RID: 24383
			public Rectangle hitboxToNotCloseDoor;
		}

		// Token: 0x020004E4 RID: 1252
		private interface DoorAutoHandler
		{
			// Token: 0x06002EC6 RID: 11974
			DoorOpeningHelper.DoorOpenCloseTogglingInfo ProvideInfo(Point tileCoords);

			// Token: 0x06002EC7 RID: 11975
			bool TryOpenDoor(DoorOpeningHelper.DoorOpenCloseTogglingInfo info, DoorOpeningHelper.PlayerInfoForOpeningDoors playerInfo);

			// Token: 0x06002EC8 RID: 11976
			DoorOpeningHelper.DoorCloseAttemptResult TryCloseDoor(DoorOpeningHelper.DoorOpenCloseTogglingInfo info, DoorOpeningHelper.PlayerInfoForClosingDoors playerInfo);
		}

		// Token: 0x020004E5 RID: 1253
		private class CommonDoorOpeningInfoProvider : DoorOpeningHelper.DoorAutoHandler
		{
			// Token: 0x06002EC9 RID: 11977 RVA: 0x005AFCEC File Offset: 0x005ADEEC
			public DoorOpeningHelper.DoorOpenCloseTogglingInfo ProvideInfo(Point tileCoords)
			{
				Tile tile = Main.tile[tileCoords.X, tileCoords.Y];
				Point tileCoordsForToggling = tileCoords;
				tileCoordsForToggling.Y -= (int)(tile.frameY % 54 / 18);
				return new DoorOpeningHelper.DoorOpenCloseTogglingInfo
				{
					handler = this,
					tileCoordsForToggling = tileCoordsForToggling
				};
			}

			// Token: 0x06002ECA RID: 11978 RVA: 0x005AFD44 File Offset: 0x005ADF44
			public bool TryOpenDoor(DoorOpeningHelper.DoorOpenCloseTogglingInfo doorInfo, DoorOpeningHelper.PlayerInfoForOpeningDoors playerInfo)
			{
				Point tileCoordsForToggling = doorInfo.tileCoordsForToggling;
				int intendedOpeningDirection = playerInfo.intendedOpeningDirection;
				Rectangle rectangle = new Rectangle(doorInfo.tileCoordsForToggling.X * 16, doorInfo.tileCoordsForToggling.Y * 16, 16, 48);
				int playerGravityDirection = playerInfo.playerGravityDirection;
				if (playerGravityDirection != -1)
				{
					if (playerGravityDirection == 1)
					{
						rectangle.Height += 16;
					}
				}
				else
				{
					rectangle.Y -= 16;
					rectangle.Height += 16;
				}
				if (!rectangle.Intersects(playerInfo.hitboxToOpenDoor))
				{
					return false;
				}
				if (playerInfo.hitboxToOpenDoor.Top < rectangle.Top || playerInfo.hitboxToOpenDoor.Bottom > rectangle.Bottom)
				{
					return false;
				}
				WorldGen.OpenDoor(tileCoordsForToggling.X, tileCoordsForToggling.Y, intendedOpeningDirection);
				if (Main.tile[tileCoordsForToggling.X, tileCoordsForToggling.Y].type != 10)
				{
					NetMessage.SendData(19, -1, -1, null, 0, (float)tileCoordsForToggling.X, (float)tileCoordsForToggling.Y, (float)intendedOpeningDirection, 0, 0, 0);
					return true;
				}
				WorldGen.OpenDoor(tileCoordsForToggling.X, tileCoordsForToggling.Y, -intendedOpeningDirection);
				if (Main.tile[tileCoordsForToggling.X, tileCoordsForToggling.Y].type != 10)
				{
					NetMessage.SendData(19, -1, -1, null, 0, (float)tileCoordsForToggling.X, (float)tileCoordsForToggling.Y, (float)(-(float)intendedOpeningDirection), 0, 0, 0);
					return true;
				}
				return false;
			}

			// Token: 0x06002ECB RID: 11979 RVA: 0x005AFEA4 File Offset: 0x005AE0A4
			public DoorOpeningHelper.DoorCloseAttemptResult TryCloseDoor(DoorOpeningHelper.DoorOpenCloseTogglingInfo info, DoorOpeningHelper.PlayerInfoForClosingDoors playerInfo)
			{
				Point tileCoordsForToggling = info.tileCoordsForToggling;
				Tile tile = Main.tile[tileCoordsForToggling.X, tileCoordsForToggling.Y];
				if (!tile.active() || tile.type != 11)
				{
					return DoorOpeningHelper.DoorCloseAttemptResult.DoorIsInvalidated;
				}
				int num = (int)(tile.frameX % 72 / 18);
				Rectangle value = new Rectangle(tileCoordsForToggling.X * 16, tileCoordsForToggling.Y * 16, 16, 48);
				if (num != 1)
				{
					if (num == 2)
					{
						value.X += 16;
					}
				}
				else
				{
					value.X -= 16;
				}
				value.Inflate(1, 0);
				Rectangle rectangle = Rectangle.Intersect(value, playerInfo.hitboxToNotCloseDoor);
				if (rectangle.Width > 0 || rectangle.Height > 0)
				{
					return DoorOpeningHelper.DoorCloseAttemptResult.StillInDoorArea;
				}
				if (WorldGen.CloseDoor(tileCoordsForToggling.X, tileCoordsForToggling.Y, false))
				{
					NetMessage.SendData(13, -1, -1, null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
					NetMessage.SendData(19, -1, -1, null, 1, (float)tileCoordsForToggling.X, (float)tileCoordsForToggling.Y, 1f, 0, 0, 0);
					return DoorOpeningHelper.DoorCloseAttemptResult.ClosedDoor;
				}
				return DoorOpeningHelper.DoorCloseAttemptResult.FailedToCloseDoor;
			}
		}

		// Token: 0x020004E6 RID: 1254
		private class TallGateOpeningInfoProvider : DoorOpeningHelper.DoorAutoHandler
		{
			// Token: 0x06002ECD RID: 11981 RVA: 0x005AFFBC File Offset: 0x005AE1BC
			public DoorOpeningHelper.DoorOpenCloseTogglingInfo ProvideInfo(Point tileCoords)
			{
				Tile tile = Main.tile[tileCoords.X, tileCoords.Y];
				Point tileCoordsForToggling = tileCoords;
				tileCoordsForToggling.Y -= (int)(tile.frameY % 90 / 18);
				return new DoorOpeningHelper.DoorOpenCloseTogglingInfo
				{
					handler = this,
					tileCoordsForToggling = tileCoordsForToggling
				};
			}

			// Token: 0x06002ECE RID: 11982 RVA: 0x005B0014 File Offset: 0x005AE214
			public bool TryOpenDoor(DoorOpeningHelper.DoorOpenCloseTogglingInfo doorInfo, DoorOpeningHelper.PlayerInfoForOpeningDoors playerInfo)
			{
				Point tileCoordsForToggling = doorInfo.tileCoordsForToggling;
				Rectangle rectangle = new Rectangle(doorInfo.tileCoordsForToggling.X * 16, doorInfo.tileCoordsForToggling.Y * 16, 16, 80);
				int playerGravityDirection = playerInfo.playerGravityDirection;
				if (playerGravityDirection != -1)
				{
					if (playerGravityDirection == 1)
					{
						rectangle.Height += 16;
					}
				}
				else
				{
					rectangle.Y -= 16;
					rectangle.Height += 16;
				}
				if (!rectangle.Intersects(playerInfo.hitboxToOpenDoor))
				{
					return false;
				}
				if (playerInfo.hitboxToOpenDoor.Top < rectangle.Top || playerInfo.hitboxToOpenDoor.Bottom > rectangle.Bottom)
				{
					return false;
				}
				bool flag = false;
				if (WorldGen.ShiftTallGate(tileCoordsForToggling.X, tileCoordsForToggling.Y, flag, false))
				{
					NetMessage.SendData(19, -1, -1, null, 4 + flag.ToInt(), (float)tileCoordsForToggling.X, (float)tileCoordsForToggling.Y, 0f, 0, 0, 0);
					return true;
				}
				return false;
			}

			// Token: 0x06002ECF RID: 11983 RVA: 0x005B0108 File Offset: 0x005AE308
			public DoorOpeningHelper.DoorCloseAttemptResult TryCloseDoor(DoorOpeningHelper.DoorOpenCloseTogglingInfo info, DoorOpeningHelper.PlayerInfoForClosingDoors playerInfo)
			{
				Point tileCoordsForToggling = info.tileCoordsForToggling;
				Tile tile = Main.tile[tileCoordsForToggling.X, tileCoordsForToggling.Y];
				if (!tile.active() || tile.type != 389)
				{
					return DoorOpeningHelper.DoorCloseAttemptResult.DoorIsInvalidated;
				}
				short num = tile.frameY % 90 / 18;
				Rectangle value = new Rectangle(tileCoordsForToggling.X * 16, tileCoordsForToggling.Y * 16, 16, 80);
				value.Inflate(1, 0);
				Rectangle rectangle = Rectangle.Intersect(value, playerInfo.hitboxToNotCloseDoor);
				if (rectangle.Width > 0 || rectangle.Height > 0)
				{
					return DoorOpeningHelper.DoorCloseAttemptResult.StillInDoorArea;
				}
				bool flag = true;
				if (WorldGen.ShiftTallGate(tileCoordsForToggling.X, tileCoordsForToggling.Y, flag, false))
				{
					NetMessage.SendData(13, -1, -1, null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
					NetMessage.SendData(19, -1, -1, null, 4 + flag.ToInt(), (float)tileCoordsForToggling.X, (float)tileCoordsForToggling.Y, 0f, 0, 0, 0);
					return DoorOpeningHelper.DoorCloseAttemptResult.ClosedDoor;
				}
				return DoorOpeningHelper.DoorCloseAttemptResult.FailedToCloseDoor;
			}
		}
	}
}
