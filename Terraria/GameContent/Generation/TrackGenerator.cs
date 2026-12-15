using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Generation.Dungeon;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation
{
	// Token: 0x02000967 RID: 2407
	public class TrackGenerator
	{
		// Token: 0x060049A8 RID: 18856 RVA: 0x00697A60 File Offset: 0x00695C60
		public bool Place(Point origin, int minLength, int maxLength)
		{
			if (!TrackGenerator.FindSuitableOrigin(ref origin))
			{
				return false;
			}
			this.CreateTrackStart(origin);
			if (!this.FindPath(minLength, maxLength))
			{
				return false;
			}
			this.PlacePath();
			return true;
		}

		// Token: 0x060049A9 RID: 18857 RVA: 0x00697A88 File Offset: 0x00695C88
		private void PlacePath()
		{
			bool[] array = new bool[this._length];
			for (int i = 0; i < this._length; i++)
			{
				if (WorldGen.genRand.Next(7) == 0)
				{
					this.playerHeight = WorldGen.genRand.Next(5, 9);
				}
				for (int j = 0; j < this.playerHeight; j++)
				{
					TrackGenerator.TrackHistory trackHistory = this._history[i];
					if (Main.tile[(int)trackHistory.X, (int)trackHistory.Y - j - 1].wall == 244)
					{
						Main.tile[(int)trackHistory.X, (int)trackHistory.Y - j - 1].wall = 0;
					}
					if (Main.tile[(int)trackHistory.X, (int)trackHistory.Y - j].wall == 244)
					{
						Main.tile[(int)trackHistory.X, (int)trackHistory.Y - j].wall = 0;
					}
					if (Main.tile[(int)trackHistory.X, (int)trackHistory.Y - j + 1].wall == 244)
					{
						Main.tile[(int)trackHistory.X, (int)trackHistory.Y - j + 1].wall = 0;
					}
					if (Main.tile[(int)trackHistory.X, (int)trackHistory.Y - j].active() && Main.tile[(int)trackHistory.X, (int)trackHistory.Y - j].type == 135)
					{
						array[i] = true;
					}
					if (Main.tile[(int)trackHistory.X, (int)trackHistory.Y - j].type != 379)
					{
						WorldGen.KillTile((int)trackHistory.X, (int)trackHistory.Y - j, false, false, true);
					}
				}
			}
			for (int k = 0; k < this._length; k++)
			{
				if (WorldGen.genRand.Next(7) == 0)
				{
					this.playerHeight = WorldGen.genRand.Next(5, 9);
				}
				TrackGenerator.TrackHistory trackHistory2 = this._history[k];
				Tile.SmoothSlope((int)trackHistory2.X, (int)(trackHistory2.Y + 1), true, false);
				if (!Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y - this.playerHeight].active() || Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y - this.playerHeight].type != 379)
				{
					Tile.SmoothSlope((int)trackHistory2.X, (int)trackHistory2.Y - this.playerHeight, true, false);
				}
				bool wire = Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y].wire();
				bool wire2 = Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y].wire2();
				bool wire3 = Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y].wire3();
				bool wire4 = Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y].wire4();
				if (array[k] && k < this._length && k > 0 && this._history[k - 1].Y == trackHistory2.Y && this._history[k + 1].Y == trackHistory2.Y)
				{
					Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y].ClearEverything();
					WorldGen.PlaceTile((int)trackHistory2.X, (int)trackHistory2.Y, 314, false, true, -1, 1);
				}
				else
				{
					Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y].ResetToType(314);
				}
				Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y].wire(wire);
				Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y].wire2(wire2);
				Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y].wire3(wire3);
				Main.tile[(int)trackHistory2.X, (int)trackHistory2.Y].wire4(wire4);
				if (k != 0)
				{
					for (int l = 0; l < 8; l++)
					{
						WorldUtils.TileFrame((int)this._history[k - 1].X, (int)this._history[k - 1].Y - l, true);
					}
					if (k == this._length - 1)
					{
						for (int m = 0; m < this.playerHeight; m++)
						{
							WorldUtils.TileFrame((int)trackHistory2.X, (int)trackHistory2.Y - m, true);
						}
					}
				}
			}
		}

		// Token: 0x060049AA RID: 18858 RVA: 0x00697F40 File Offset: 0x00696140
		private void CreateTrackStart(Point origin)
		{
			this._xDirection = ((origin.X > Main.maxTilesX / 2) ? -1 : 1);
			this._length = 1;
			for (int i = 0; i < this._history.Length; i++)
			{
				this._history[i] = new TrackGenerator.TrackHistory(origin.X + i * this._xDirection, origin.Y + i, TrackGenerator.TrackSlope.Down);
			}
		}

		// Token: 0x060049AB RID: 18859 RVA: 0x00697FAC File Offset: 0x006961AC
		private bool FindPath(int minLength, int maxLength)
		{
			int length = this._length;
			while (this._length < this._history.Length - 100)
			{
				TrackGenerator.TrackSlope slope = (this._history[this._length - 1].Slope == TrackGenerator.TrackSlope.Up) ? TrackGenerator.TrackSlope.Straight : TrackGenerator.TrackSlope.Down;
				this.AppendToHistory(slope, TrackGenerator.TrackMode.Normal);
				TrackGenerator.TrackPlacementState trackPlacementState = this.TryRewriteHistoryToAvoidTiles();
				if (trackPlacementState == TrackGenerator.TrackPlacementState.Invalid)
				{
					break;
				}
				length = this._length;
				TrackGenerator.TrackPlacementState trackPlacementState2 = trackPlacementState;
				while (trackPlacementState2 != TrackGenerator.TrackPlacementState.Available)
				{
					trackPlacementState2 = this.CreateTunnel();
					if (trackPlacementState2 == TrackGenerator.TrackPlacementState.Invalid)
					{
						break;
					}
					length = this._length;
				}
				if (this._length >= maxLength)
				{
					break;
				}
			}
			this._length = Math.Min(maxLength, length);
			if (this._length < minLength)
			{
				return false;
			}
			this.SmoothTrack();
			return this.GetHistorySegmentPlacementState(0, this._length) != TrackGenerator.TrackPlacementState.Invalid;
		}

		// Token: 0x060049AC RID: 18860 RVA: 0x00698064 File Offset: 0x00696264
		private TrackGenerator.TrackPlacementState CreateTunnel()
		{
			TrackGenerator.TrackSlope trackSlope = TrackGenerator.TrackSlope.Straight;
			int num = 10;
			TrackGenerator.TrackPlacementState trackPlacementState = TrackGenerator.TrackPlacementState.Invalid;
			int x = (int)this._history[this._length - 1].X;
			int y = (int)this._history[this._length - 1].Y;
			for (TrackGenerator.TrackSlope trackSlope2 = TrackGenerator.TrackSlope.Up; trackSlope2 <= TrackGenerator.TrackSlope.Down; trackSlope2 += 1)
			{
				TrackGenerator.TrackPlacementState trackPlacementState2 = TrackGenerator.TrackPlacementState.Invalid;
				for (int i = 1; i < num; i++)
				{
					trackPlacementState2 = TrackGenerator.CalculateStateForLocation(x + i * this._xDirection, y + i * (int)trackSlope2);
					if (trackPlacementState2 == TrackGenerator.TrackPlacementState.Invalid)
					{
						break;
					}
					if (trackPlacementState2 != TrackGenerator.TrackPlacementState.Obstructed)
					{
						trackSlope = trackSlope2;
						num = i;
						trackPlacementState = trackPlacementState2;
						break;
					}
				}
				if (trackPlacementState != TrackGenerator.TrackPlacementState.Available && trackPlacementState2 == TrackGenerator.TrackPlacementState.Obstructed && (trackPlacementState != TrackGenerator.TrackPlacementState.Obstructed || trackSlope != TrackGenerator.TrackSlope.Straight))
				{
					trackSlope = trackSlope2;
					num = 10;
					trackPlacementState = trackPlacementState2;
				}
			}
			if (this._length == 0 || !TrackGenerator.CanSlopesTouch(this._history[this._length - 1].Slope, trackSlope))
			{
				this.RewriteSlopeDirection(this._length - 1, TrackGenerator.TrackSlope.Straight);
			}
			this._history[this._length - 1].Mode = TrackGenerator.TrackMode.Tunnel;
			for (int j = 1; j < num; j++)
			{
				this.AppendToHistory(trackSlope, TrackGenerator.TrackMode.Tunnel);
			}
			return trackPlacementState;
		}

		// Token: 0x060049AD RID: 18861 RVA: 0x00698180 File Offset: 0x00696380
		private void AppendToHistory(TrackGenerator.TrackSlope slope, TrackGenerator.TrackMode mode = TrackGenerator.TrackMode.Normal)
		{
			this._history[this._length] = new TrackGenerator.TrackHistory((int)this._history[this._length - 1].X + this._xDirection, (int)((sbyte)this._history[this._length - 1].Y + slope), slope);
			this._history[this._length].Mode = mode;
			this._length++;
		}

		// Token: 0x060049AE RID: 18862 RVA: 0x00698204 File Offset: 0x00696404
		private TrackGenerator.TrackPlacementState TryRewriteHistoryToAvoidTiles()
		{
			int i = this._length - 1;
			int num = Math.Min(this._length, this._rewriteHistory.Length);
			for (int j = 0; j < num; j++)
			{
				this._rewriteHistory[j] = this._history[i - j];
			}
			while (i >= this._length - num)
			{
				if (this._history[i].Slope == TrackGenerator.TrackSlope.Down)
				{
					TrackGenerator.TrackPlacementState historySegmentPlacementState = this.GetHistorySegmentPlacementState(i, this._length - i);
					if (historySegmentPlacementState == TrackGenerator.TrackPlacementState.Available)
					{
						return historySegmentPlacementState;
					}
					this.RewriteSlopeDirection(i, TrackGenerator.TrackSlope.Straight);
				}
				i--;
			}
			if (this.GetHistorySegmentPlacementState(i + 1, this._length - (i + 1)) == TrackGenerator.TrackPlacementState.Available)
			{
				return TrackGenerator.TrackPlacementState.Available;
			}
			for (i = this._length - 1; i >= this._length - num + 1; i--)
			{
				if (this._history[i].Slope == TrackGenerator.TrackSlope.Straight)
				{
					TrackGenerator.TrackPlacementState historySegmentPlacementState2 = this.GetHistorySegmentPlacementState(this._length - num, num);
					if (historySegmentPlacementState2 == TrackGenerator.TrackPlacementState.Available)
					{
						return historySegmentPlacementState2;
					}
					this.RewriteSlopeDirection(i, TrackGenerator.TrackSlope.Up);
				}
			}
			for (int k = 0; k < num; k++)
			{
				this._history[this._length - 1 - k] = this._rewriteHistory[k];
			}
			this.RewriteSlopeDirection(this._length - 1, TrackGenerator.TrackSlope.Straight);
			return this.GetHistorySegmentPlacementState(i + 1, this._length - (i + 1));
		}

		// Token: 0x060049AF RID: 18863 RVA: 0x00698354 File Offset: 0x00696554
		private void RewriteSlopeDirection(int index, TrackGenerator.TrackSlope slope)
		{
			int num = (int)(slope - this._history[index].Slope);
			this._history[index].Slope = slope;
			for (int i = index; i < this._length; i++)
			{
				TrackGenerator.TrackHistory[] history = this._history;
				int num2 = i;
				history[num2].Y = history[num2].Y + (short)num;
			}
		}

		// Token: 0x060049B0 RID: 18864 RVA: 0x006983B4 File Offset: 0x006965B4
		private TrackGenerator.TrackPlacementState GetHistorySegmentPlacementState(int startIndex, int length)
		{
			TrackGenerator.TrackPlacementState result = TrackGenerator.TrackPlacementState.Available;
			for (int i = startIndex; i < startIndex + length; i++)
			{
				TrackGenerator.TrackPlacementState trackPlacementState = TrackGenerator.CalculateStateForLocation((int)this._history[i].X, (int)this._history[i].Y);
				if (trackPlacementState != TrackGenerator.TrackPlacementState.Obstructed)
				{
					if (trackPlacementState == TrackGenerator.TrackPlacementState.Invalid)
					{
						return trackPlacementState;
					}
				}
				else if (this._history[i].Mode != TrackGenerator.TrackMode.Tunnel)
				{
					result = trackPlacementState;
				}
			}
			return result;
		}

		// Token: 0x060049B1 RID: 18865 RVA: 0x0069841C File Offset: 0x0069661C
		private void SmoothTrack()
		{
			int num = this._length - 1;
			bool flag = false;
			for (int i = this._length - 1; i >= 0; i--)
			{
				if (flag)
				{
					num = Math.Min(i + 15, num);
					if (this._history[i].Y >= this._history[num].Y)
					{
						int num2 = i + 1;
						while (this._history[num2].Y > this._history[i].Y)
						{
							this._history[num2].Y = this._history[i].Y;
							this._history[num2].Slope = TrackGenerator.TrackSlope.Straight;
							num2++;
						}
						if (this._history[i].Y == this._history[num].Y)
						{
							flag = false;
						}
					}
				}
				else if (this._history[i].Y > this._history[num].Y)
				{
					flag = true;
				}
				else
				{
					num = i;
				}
			}
		}

		// Token: 0x060049B2 RID: 18866 RVA: 0x00698539 File Offset: 0x00696739
		private static bool CanSlopesTouch(TrackGenerator.TrackSlope leftSlope, TrackGenerator.TrackSlope rightSlope)
		{
			return leftSlope == rightSlope || leftSlope == TrackGenerator.TrackSlope.Straight || rightSlope == TrackGenerator.TrackSlope.Straight;
		}

		// Token: 0x060049B3 RID: 18867 RVA: 0x00698548 File Offset: 0x00696748
		private static bool FindSuitableOrigin(ref Point origin)
		{
			TrackGenerator.TrackPlacementState trackPlacementState;
			while ((trackPlacementState = TrackGenerator.CalculateStateForLocation(origin.X, origin.Y)) != TrackGenerator.TrackPlacementState.Obstructed)
			{
				origin.Y++;
				if (trackPlacementState == TrackGenerator.TrackPlacementState.Invalid)
				{
					return false;
				}
			}
			origin.Y--;
			return TrackGenerator.CalculateStateForLocation(origin.X, origin.Y) == TrackGenerator.TrackPlacementState.Available;
		}

		// Token: 0x060049B4 RID: 18868 RVA: 0x006985A0 File Offset: 0x006967A0
		private static TrackGenerator.TrackPlacementState CalculateStateForLocation(int x, int y)
		{
			for (int i = 0; i < 6; i++)
			{
				if (TrackGenerator.IsLocationInvalid(x, y - i))
				{
					return TrackGenerator.TrackPlacementState.Invalid;
				}
			}
			for (int j = 0; j < 6; j++)
			{
				if (TrackGenerator.IsMinecartTrack(x, y + j))
				{
					return TrackGenerator.TrackPlacementState.Invalid;
				}
			}
			for (int k = 0; k < 6; k++)
			{
				if (WorldGen.SolidTile(x, y - k, false))
				{
					return TrackGenerator.TrackPlacementState.Obstructed;
				}
			}
			if (WorldGen.IsTileNearby(x, y, 314, 30))
			{
				return TrackGenerator.TrackPlacementState.Invalid;
			}
			return TrackGenerator.TrackPlacementState.Available;
		}

		// Token: 0x060049B5 RID: 18869 RVA: 0x0069860C File Offset: 0x0069680C
		private static bool IsMinecartTrack(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 314;
		}

		// Token: 0x060049B6 RID: 18870 RVA: 0x0069863C File Offset: 0x0069683C
		private static bool IsLocationInvalid(int x, int y)
		{
			if (y > Main.UnderworldLayer || x < 5 || y < (int)Main.worldSurface || x > Main.maxTilesX - 5)
			{
				return true;
			}
			if (Math.Abs((double)x - GenVars.shimmerPosition.X) < (double)(WorldGen.shimmerSafetyDistance / 2) && Math.Abs((double)y - GenVars.shimmerPosition.Y) < (double)(WorldGen.shimmerSafetyDistance / 2))
			{
				return true;
			}
			if (WorldGen.oceanDepths(x, y))
			{
				return true;
			}
			if (WorldGen.SecretSeed.dualDungeons.Enabled && DungeonUtils.InAnyPotentialDungeonBounds(x, y, 0, false))
			{
				return true;
			}
			ushort wall = Main.tile[x, y].wall;
			for (int i = 0; i < TrackGenerator.InvalidWalls.Length; i++)
			{
				if (wall == TrackGenerator.InvalidWalls[i] && (!WorldGen.notTheBees || wall != 108))
				{
					return true;
				}
			}
			int num = Main.tile[x, y].active() ? ((int)Main.tile[x, y].type) : -1;
			for (int j = 0; j < TrackGenerator.InvalidTiles.Length; j++)
			{
				if (num == (int)TrackGenerator.InvalidTiles[j])
				{
					return true;
				}
			}
			for (int k = -1; k <= 1; k++)
			{
				if (Main.tile[x + k, y].active() && (Main.tile[x + k, y].type == 314 || !TileID.Sets.GeneralPlacementTiles[(int)Main.tile[x + k, y].type]) && (!WorldGen.notTheBees || Main.tile[x + k, y].type != 225))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060049B7 RID: 18871 RVA: 0x0000B7AA File Offset: 0x000099AA
		[Conditional("DEBUG")]
		private void DrawPause()
		{
		}

		// Token: 0x040072CD RID: 29389
		private static readonly ushort[] InvalidWalls = new ushort[]
		{
			7,
			94,
			95,
			8,
			98,
			99,
			9,
			96,
			97,
			3,
			83,
			68,
			62,
			78,
			87,
			86,
			42,
			74,
			27,
			149
		};

		// Token: 0x040072CE RID: 29390
		private static readonly ushort[] InvalidTiles = new ushort[]
		{
			383,
			384,
			15,
			304,
			30,
			321,
			245,
			246,
			240,
			241,
			242,
			16,
			34,
			158,
			377,
			94,
			10,
			19,
			86,
			219,
			484,
			190,
			664,
			665,
			41,
			43,
			44,
			226,
			237,
			711,
			712,
			713,
			714,
			715,
			716,
			379,
			314,
			141,
			411,
			21,
			467,
			88
		};

		// Token: 0x040072CF RID: 29391
		private readonly TrackGenerator.TrackHistory[] _history = new TrackGenerator.TrackHistory[4096];

		// Token: 0x040072D0 RID: 29392
		private readonly TrackGenerator.TrackHistory[] _rewriteHistory = new TrackGenerator.TrackHistory[25];

		// Token: 0x040072D1 RID: 29393
		private int _xDirection;

		// Token: 0x040072D2 RID: 29394
		private int _length;

		// Token: 0x040072D3 RID: 29395
		private int playerHeight = 6;

		// Token: 0x02000968 RID: 2408
		private enum TrackPlacementState
		{
			// Token: 0x040072D5 RID: 29397
			Available,
			// Token: 0x040072D6 RID: 29398
			Obstructed,
			// Token: 0x040072D7 RID: 29399
			Invalid
		}

		// Token: 0x02000969 RID: 2409
		private enum TrackSlope : sbyte
		{
			// Token: 0x040072D9 RID: 29401
			Up = -1,
			// Token: 0x040072DA RID: 29402
			Straight,
			// Token: 0x040072DB RID: 29403
			Down
		}

		// Token: 0x0200096A RID: 2410
		private enum TrackMode : byte
		{
			// Token: 0x040072DD RID: 29405
			Normal,
			// Token: 0x040072DE RID: 29406
			Tunnel
		}

		// Token: 0x0200096B RID: 2411
		[DebuggerDisplay("X = {X}, Y = {Y}, Slope = {Slope}")]
		private struct TrackHistory
		{
			// Token: 0x060049BA RID: 18874 RVA: 0x00698828 File Offset: 0x00696A28
			public TrackHistory(int x, int y, TrackGenerator.TrackSlope slope)
			{
				this.X = (short)x;
				this.Y = (short)y;
				this.Slope = slope;
				this.Mode = TrackGenerator.TrackMode.Normal;
			}

			// Token: 0x040072DF RID: 29407
			public short X;

			// Token: 0x040072E0 RID: 29408
			public short Y;

			// Token: 0x040072E1 RID: 29409
			public TrackGenerator.TrackSlope Slope;

			// Token: 0x040072E2 RID: 29410
			public TrackGenerator.TrackMode Mode;
		}
	}
}
