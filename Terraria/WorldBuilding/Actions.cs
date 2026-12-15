using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Generation.Dungeon;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000173 RID: 371
	public static class Actions
	{
		// Token: 0x06001CBB RID: 7355 RVA: 0x00526AC0 File Offset: 0x00524CC0
		public static GenAction Chain(params GenAction[] actions)
		{
			for (int i = 0; i < actions.Length - 1; i++)
			{
				actions[i].NextAction = actions[i + 1];
			}
			return actions[0];
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00526AED File Offset: 0x00524CED
		public static GenAction Continue(GenAction action)
		{
			return new Actions.ContinueWrapper(action);
		}

		// Token: 0x02000174 RID: 372
		public class ContinueWrapper : GenAction
		{
			// Token: 0x06001CBD RID: 7357 RVA: 0x00526AF5 File Offset: 0x00524CF5
			public ContinueWrapper(GenAction action)
			{
				this._action = action;
			}

			// Token: 0x06001CBE RID: 7358 RVA: 0x00526B04 File Offset: 0x00524D04
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				this._action.Apply(origin, x, y, args);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x04001786 RID: 6022
			private GenAction _action;
		}

		// Token: 0x02000175 RID: 373
		public class Count : GenAction
		{
			// Token: 0x06001CBF RID: 7359 RVA: 0x00526B22 File Offset: 0x00524D22
			public Count(Ref<int> count)
			{
				this._count = count;
			}

			// Token: 0x06001CC0 RID: 7360 RVA: 0x00526B31 File Offset: 0x00524D31
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				this._count.Value++;
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x04001787 RID: 6023
			private Ref<int> _count;
		}

		// Token: 0x02000176 RID: 374
		public class Scanner : GenAction
		{
			// Token: 0x06001CC1 RID: 7361 RVA: 0x00526B51 File Offset: 0x00524D51
			public Scanner(Ref<int> count)
			{
				this._count = count;
			}

			// Token: 0x06001CC2 RID: 7362 RVA: 0x00526B60 File Offset: 0x00524D60
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				this._count.Value++;
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x04001788 RID: 6024
			private Ref<int> _count;
		}

		// Token: 0x02000177 RID: 375
		public class TileScanner : GenAction
		{
			// Token: 0x06001CC3 RID: 7363 RVA: 0x00526B80 File Offset: 0x00524D80
			public TileScanner(params ushort[] tiles)
			{
				this._tileIds = tiles;
				this._tileCounts = new Dictionary<ushort, int>();
				for (int i = 0; i < tiles.Length; i++)
				{
					this._tileCounts[this._tileIds[i]] = 0;
				}
			}

			// Token: 0x06001CC4 RID: 7364 RVA: 0x00526BC8 File Offset: 0x00524DC8
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Tile tile = GenBase._tiles[x, y];
				if (tile.active() && this._tileCounts.ContainsKey(tile.type))
				{
					Dictionary<ushort, int> tileCounts = this._tileCounts;
					ushort type = tile.type;
					int num = tileCounts[type];
					tileCounts[type] = num + 1;
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x06001CC5 RID: 7365 RVA: 0x00526C28 File Offset: 0x00524E28
			public Actions.TileScanner Output(Dictionary<ushort, int> resultsOutput)
			{
				this._tileCounts = resultsOutput;
				for (int i = 0; i < this._tileIds.Length; i++)
				{
					if (!this._tileCounts.ContainsKey(this._tileIds[i]))
					{
						this._tileCounts[this._tileIds[i]] = 0;
					}
				}
				return this;
			}

			// Token: 0x06001CC6 RID: 7366 RVA: 0x00526C79 File Offset: 0x00524E79
			public Dictionary<ushort, int> GetResults()
			{
				return this._tileCounts;
			}

			// Token: 0x06001CC7 RID: 7367 RVA: 0x00526C81 File Offset: 0x00524E81
			public int GetCount(ushort tileId)
			{
				if (!this._tileCounts.ContainsKey(tileId))
				{
					return -1;
				}
				return this._tileCounts[tileId];
			}

			// Token: 0x04001789 RID: 6025
			private ushort[] _tileIds;

			// Token: 0x0400178A RID: 6026
			private Dictionary<ushort, int> _tileCounts;
		}

		// Token: 0x02000178 RID: 376
		public class Blank : GenAction
		{
			// Token: 0x06001CC8 RID: 7368 RVA: 0x00526C9F File Offset: 0x00524E9F
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x02000179 RID: 377
		public class Custom : GenAction
		{
			// Token: 0x06001CCA RID: 7370 RVA: 0x00526CB4 File Offset: 0x00524EB4
			public Custom(GenBase.CustomPerUnitAction perUnit)
			{
				this._perUnit = perUnit;
			}

			// Token: 0x06001CCB RID: 7371 RVA: 0x00526CC3 File Offset: 0x00524EC3
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				return this._perUnit(x, y, args) | base.UnitApply(origin, x, y, args);
			}

			// Token: 0x0400178B RID: 6027
			private GenBase.CustomPerUnitAction _perUnit;
		}

		// Token: 0x0200017A RID: 378
		public class ClearMetadata : GenAction
		{
			// Token: 0x06001CCC RID: 7372 RVA: 0x00526CE0 File Offset: 0x00524EE0
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].ClearMetadata();
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x0200017B RID: 379
		public class Clear : GenAction
		{
			// Token: 0x06001CCE RID: 7374 RVA: 0x00526CFE File Offset: 0x00524EFE
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].ClearEverything();
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x0200017C RID: 380
		public class ClearTile : GenAction
		{
			// Token: 0x06001CD0 RID: 7376 RVA: 0x00526D1C File Offset: 0x00524F1C
			public ClearTile(bool frameNeighbors = false)
			{
				this._frameNeighbors = frameNeighbors;
			}

			// Token: 0x06001CD1 RID: 7377 RVA: 0x00526D2B File Offset: 0x00524F2B
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				WorldUtils.ClearTile(x, y, this._frameNeighbors);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x0400178C RID: 6028
			private bool _frameNeighbors;
		}

		// Token: 0x0200017D RID: 381
		public class ClearWall : GenAction
		{
			// Token: 0x06001CD2 RID: 7378 RVA: 0x00526D45 File Offset: 0x00524F45
			public ClearWall(bool frameNeighbors = false)
			{
				this._frameNeighbors = frameNeighbors;
			}

			// Token: 0x06001CD3 RID: 7379 RVA: 0x00526D54 File Offset: 0x00524F54
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				WorldUtils.ClearWall(x, y, this._frameNeighbors);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x0400178D RID: 6029
			private bool _frameNeighbors;
		}

		// Token: 0x0200017E RID: 382
		public class HalfBlock : GenAction
		{
			// Token: 0x06001CD4 RID: 7380 RVA: 0x00526D6E File Offset: 0x00524F6E
			public HalfBlock(bool value = true)
			{
				this._value = value;
			}

			// Token: 0x06001CD5 RID: 7381 RVA: 0x00526D7D File Offset: 0x00524F7D
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].halfBrick(this._value);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x0400178E RID: 6030
			private bool _value;
		}

		// Token: 0x0200017F RID: 383
		public class SetTile : GenAction
		{
			// Token: 0x06001CD6 RID: 7382 RVA: 0x00526DA1 File Offset: 0x00524FA1
			public SetTile(ushort type, bool setSelfFrames = false, bool setNeighborFrames = true, bool clearTile = true)
			{
				this._type = type;
				this._doFraming = setSelfFrames;
				this._doNeighborFraming = setNeighborFrames;
				this._clearTile = clearTile;
			}

			// Token: 0x06001CD7 RID: 7383 RVA: 0x00526DC8 File Offset: 0x00524FC8
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Tile tile = GenBase._tiles[x, y];
				if (this._clearTile)
				{
					tile.Clear(~(TileDataType.Wiring | TileDataType.Actuator));
				}
				tile.type = this._type;
				tile.active(true);
				if (this._doFraming)
				{
					WorldUtils.TileFrame(x, y, this._doNeighborFraming);
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x0400178F RID: 6031
			private ushort _type;

			// Token: 0x04001790 RID: 6032
			private bool _doFraming;

			// Token: 0x04001791 RID: 6033
			private bool _doNeighborFraming;

			// Token: 0x04001792 RID: 6034
			private bool _clearTile;
		}

		// Token: 0x02000180 RID: 384
		public class SetWall : GenAction
		{
			// Token: 0x06001CD8 RID: 7384 RVA: 0x00526E25 File Offset: 0x00525025
			public SetWall(ushort type, bool setSelfFrames = false, bool setNeighborFrames = true, bool clearTile = true)
			{
				this._type = type;
				this._doFraming = setSelfFrames;
				this._doNeighborFraming = setNeighborFrames;
				this._clearTile = clearTile;
			}

			// Token: 0x06001CD9 RID: 7385 RVA: 0x00526E4C File Offset: 0x0052504C
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Tile tile = GenBase._tiles[x, y];
				if (this._clearTile)
				{
					tile.Clear(~(TileDataType.Wiring | TileDataType.Actuator));
				}
				tile.wall = this._type;
				if (this._doFraming)
				{
					WorldUtils.WallFrame(x, y, this._doNeighborFraming);
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x04001793 RID: 6035
			private ushort _type;

			// Token: 0x04001794 RID: 6036
			private bool _doFraming;

			// Token: 0x04001795 RID: 6037
			private bool _doNeighborFraming;

			// Token: 0x04001796 RID: 6038
			private bool _clearTile;
		}

		// Token: 0x02000181 RID: 385
		public class SetTileKeepWall : GenAction
		{
			// Token: 0x06001CDA RID: 7386 RVA: 0x00526EA2 File Offset: 0x005250A2
			public SetTileKeepWall(ushort type, bool setSelfFrames = false, bool setNeighborFrames = true)
			{
				this._type = type;
				this._doFraming = setSelfFrames;
				this._doNeighborFraming = setNeighborFrames;
			}

			// Token: 0x06001CDB RID: 7387 RVA: 0x00526EC0 File Offset: 0x005250C0
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				ushort wall = GenBase._tiles[x, y].wall;
				int wallFrameX = GenBase._tiles[x, y].wallFrameX();
				int wallFrameY = GenBase._tiles[x, y].wallFrameY();
				GenBase._tiles[x, y].Clear(~(TileDataType.Wiring | TileDataType.Actuator));
				GenBase._tiles[x, y].type = this._type;
				GenBase._tiles[x, y].active(true);
				if (wall > 0)
				{
					GenBase._tiles[x, y].wall = wall;
					GenBase._tiles[x, y].wallFrameX(wallFrameX);
					GenBase._tiles[x, y].wallFrameY(wallFrameY);
				}
				if (this._doFraming)
				{
					WorldUtils.TileFrame(x, y, this._doNeighborFraming);
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x04001797 RID: 6039
			private ushort _type;

			// Token: 0x04001798 RID: 6040
			private bool _doFraming;

			// Token: 0x04001799 RID: 6041
			private bool _doNeighborFraming;
		}

		// Token: 0x02000182 RID: 386
		public class UpdateBounds : GenAction
		{
			// Token: 0x06001CDC RID: 7388 RVA: 0x00526F99 File Offset: 0x00525199
			public UpdateBounds(DungeonBounds bounds)
			{
				this._bounds = bounds;
			}

			// Token: 0x06001CDD RID: 7389 RVA: 0x00526FA8 File Offset: 0x005251A8
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				this._bounds.UpdateBounds(x, y);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x0400179A RID: 6042
			private DungeonBounds _bounds;
		}

		// Token: 0x02000183 RID: 387
		public class DebugDraw : GenAction
		{
			// Token: 0x06001CDE RID: 7390 RVA: 0x00526FC2 File Offset: 0x005251C2
			public DebugDraw(SpriteBatch spriteBatch, Color color = default(Color))
			{
				this._spriteBatch = spriteBatch;
				this._color = color;
			}

			// Token: 0x06001CDF RID: 7391 RVA: 0x00526FD8 File Offset: 0x005251D8
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				this._spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((x << 4) - (int)Main.screenPosition.X, (y << 4) - (int)Main.screenPosition.Y, 16, 16), this._color);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x0400179B RID: 6043
			private Color _color;

			// Token: 0x0400179C RID: 6044
			private SpriteBatch _spriteBatch;
		}

		// Token: 0x02000184 RID: 388
		public class SetSlope : GenAction
		{
			// Token: 0x06001CE0 RID: 7392 RVA: 0x00527032 File Offset: 0x00525232
			public SetSlope(int slope)
			{
				this._slope = slope;
			}

			// Token: 0x06001CE1 RID: 7393 RVA: 0x00527041 File Offset: 0x00525241
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				WorldGen.SlopeTile(x, y, this._slope, false, true);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x0400179D RID: 6045
			private int _slope;
		}

		// Token: 0x02000185 RID: 389
		public class SetHalfTile : GenAction
		{
			// Token: 0x06001CE2 RID: 7394 RVA: 0x0052705E File Offset: 0x0052525E
			public SetHalfTile(bool halfTile)
			{
				this._halfTile = halfTile;
			}

			// Token: 0x06001CE3 RID: 7395 RVA: 0x0052706D File Offset: 0x0052526D
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].halfBrick(this._halfTile);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x0400179E RID: 6046
			private bool _halfTile;
		}

		// Token: 0x02000186 RID: 390
		public class SetTilePaint : GenAction
		{
			// Token: 0x06001CE4 RID: 7396 RVA: 0x00527091 File Offset: 0x00525291
			public SetTilePaint(byte? paintID) : this((paintID != null) ? paintID.Value : 0)
			{
			}

			// Token: 0x06001CE5 RID: 7397 RVA: 0x005270AC File Offset: 0x005252AC
			public SetTilePaint(byte paintID)
			{
				this.paintID = paintID;
			}

			// Token: 0x06001CE6 RID: 7398 RVA: 0x005270BB File Offset: 0x005252BB
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this.paintID != 0)
				{
					GenBase._tiles[x, y].color(this.paintID);
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x0400179F RID: 6047
			private byte paintID;
		}

		// Token: 0x02000187 RID: 391
		public class ClearTilePaint : GenAction
		{
			// Token: 0x06001CE8 RID: 7400 RVA: 0x005270E7 File Offset: 0x005252E7
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].color(0);
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x02000188 RID: 392
		public class SetWallPaint : GenAction
		{
			// Token: 0x06001CE9 RID: 7401 RVA: 0x00527106 File Offset: 0x00525306
			public SetWallPaint(byte? paintID) : this((paintID != null) ? paintID.Value : 0)
			{
			}

			// Token: 0x06001CEA RID: 7402 RVA: 0x00527121 File Offset: 0x00525321
			public SetWallPaint(byte paintID)
			{
				this.paintID = paintID;
			}

			// Token: 0x06001CEB RID: 7403 RVA: 0x00527130 File Offset: 0x00525330
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this.paintID != 0)
				{
					GenBase._tiles[x, y].wallColor(this.paintID);
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017A0 RID: 6048
			private byte paintID;
		}

		// Token: 0x02000189 RID: 393
		public class ClearWallPaint : GenAction
		{
			// Token: 0x06001CED RID: 7405 RVA: 0x0052715C File Offset: 0x0052535C
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].wallColor(0);
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x0200018A RID: 394
		public class SetTileAndWallPaint : GenAction
		{
			// Token: 0x06001CEE RID: 7406 RVA: 0x0052717B File Offset: 0x0052537B
			public SetTileAndWallPaint(byte paintID)
			{
				this.paintID = paintID;
			}

			// Token: 0x06001CEF RID: 7407 RVA: 0x0052718C File Offset: 0x0052538C
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this.paintID == 0)
				{
					return base.Fail();
				}
				if (GenBase._tiles[x, y].active())
				{
					GenBase._tiles[x, y].color(this.paintID);
				}
				if (GenBase._tiles[x, y].wall != 0)
				{
					GenBase._tiles[x, y].wallColor(this.paintID);
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017A1 RID: 6049
			private byte paintID;
		}

		// Token: 0x0200018B RID: 395
		public class ClearTileAndWallPaint : GenAction
		{
			// Token: 0x06001CF1 RID: 7409 RVA: 0x00527207 File Offset: 0x00525407
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].color(0);
				GenBase._tiles[x, y].wallColor(0);
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x0200018C RID: 396
		public class SetTileAndWallRainbowPaint : GenAction
		{
			// Token: 0x06001CF3 RID: 7411 RVA: 0x00527238 File Offset: 0x00525438
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				byte rainbowPaintIDForPosition = WorldGen.GetRainbowPaintIDForPosition(x, y, false);
				if (GenBase._tiles[x, y].active())
				{
					GenBase._tiles[x, y].color(rainbowPaintIDForPosition);
				}
				if (GenBase._tiles[x, y].wall != 0)
				{
					GenBase._tiles[x, y].wallColor(rainbowPaintIDForPosition);
				}
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x0200018D RID: 397
		public class PlaceTile : GenAction
		{
			// Token: 0x06001CF4 RID: 7412 RVA: 0x005272A3 File Offset: 0x005254A3
			public PlaceTile(ushort type, int style = 0)
			{
				this._type = type;
				this._style = style;
			}

			// Token: 0x06001CF5 RID: 7413 RVA: 0x005272B9 File Offset: 0x005254B9
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				WorldGen.PlaceTile(x, y, (int)this._type, true, false, -1, this._style);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017A2 RID: 6050
			private ushort _type;

			// Token: 0x040017A3 RID: 6051
			private int _style;
		}

		// Token: 0x0200018E RID: 398
		public class RemoveWall : GenAction
		{
			// Token: 0x06001CF6 RID: 7414 RVA: 0x005272DD File Offset: 0x005254DD
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].wall = 0;
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x0200018F RID: 399
		public class PlaceWall : GenAction
		{
			// Token: 0x06001CF8 RID: 7416 RVA: 0x005272FC File Offset: 0x005254FC
			public PlaceWall(ushort type, bool neighbors = true)
			{
				this._type = type;
				this._neighbors = neighbors;
			}

			// Token: 0x06001CF9 RID: 7417 RVA: 0x00527314 File Offset: 0x00525514
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].wall = this._type;
				WorldGen.SquareWallFrame(x, y, true);
				if (this._neighbors)
				{
					WorldGen.SquareWallFrame(x + 1, y, true);
					WorldGen.SquareWallFrame(x - 1, y, true);
					WorldGen.SquareWallFrame(x, y - 1, true);
					WorldGen.SquareWallFrame(x, y + 1, true);
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017A4 RID: 6052
			private ushort _type;

			// Token: 0x040017A5 RID: 6053
			private bool _neighbors;
		}

		// Token: 0x02000190 RID: 400
		public class SetLiquid : GenAction
		{
			// Token: 0x06001CFA RID: 7418 RVA: 0x0052737B File Offset: 0x0052557B
			public SetLiquid(int type = 0, byte value = 255)
			{
				this._value = value;
				this._type = type;
			}

			// Token: 0x06001CFB RID: 7419 RVA: 0x00527391 File Offset: 0x00525591
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].liquidType(this._type);
				GenBase._tiles[x, y].liquid = this._value;
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017A6 RID: 6054
			private int _type;

			// Token: 0x040017A7 RID: 6055
			private byte _value;
		}

		// Token: 0x02000191 RID: 401
		public class SwapSolidTile : GenAction
		{
			// Token: 0x06001CFC RID: 7420 RVA: 0x005273CC File Offset: 0x005255CC
			public SwapSolidTile(ushort type)
			{
				this._type = type;
			}

			// Token: 0x06001CFD RID: 7421 RVA: 0x005273DC File Offset: 0x005255DC
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Tile tile = GenBase._tiles[x, y];
				if (WorldGen.SolidTile(tile))
				{
					tile.ResetToType(this._type);
					return base.UnitApply(origin, x, y, args);
				}
				return base.Fail();
			}

			// Token: 0x040017A8 RID: 6056
			private ushort _type;
		}

		// Token: 0x02000192 RID: 402
		public class SetFrames : GenAction
		{
			// Token: 0x06001CFE RID: 7422 RVA: 0x0052741C File Offset: 0x0052561C
			public SetFrames(bool frameNeighbors = false)
			{
				this._frameNeighbors = frameNeighbors;
			}

			// Token: 0x06001CFF RID: 7423 RVA: 0x0052742B File Offset: 0x0052562B
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				WorldUtils.TileFrame(x, y, this._frameNeighbors);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017A9 RID: 6057
			private bool _frameNeighbors;
		}

		// Token: 0x02000193 RID: 403
		public class Smooth : GenAction
		{
			// Token: 0x06001D00 RID: 7424 RVA: 0x00527445 File Offset: 0x00525645
			public Smooth(bool applyToNeighbors = false)
			{
				this._applyToNeighbors = applyToNeighbors;
			}

			// Token: 0x06001D01 RID: 7425 RVA: 0x00527454 File Offset: 0x00525654
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Tile.SmoothSlope(x, y, this._applyToNeighbors, false);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040017AA RID: 6058
			private bool _applyToNeighbors;
		}
	}
}
