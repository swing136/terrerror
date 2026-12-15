using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Generation.Dungeon;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000111 RID: 273
	public static class Actions
	{
		// Token: 0x06001859 RID: 6233 RVA: 0x004F2164 File Offset: 0x004F0364
		public static GenAction Chain(params GenAction[] actions)
		{
			for (int i = 0; i < actions.Length - 1; i++)
			{
				actions[i].NextAction = actions[i + 1];
			}
			return actions[0];
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x004F2191 File Offset: 0x004F0391
		public static GenAction Continue(GenAction action)
		{
			return new Actions.ContinueWrapper(action);
		}

		// Token: 0x02000112 RID: 274
		public class ContinueWrapper : GenAction
		{
			// Token: 0x0600185B RID: 6235 RVA: 0x004F2199 File Offset: 0x004F0399
			public ContinueWrapper(GenAction action)
			{
				this._action = action;
			}

			// Token: 0x0600185C RID: 6236 RVA: 0x004F21A8 File Offset: 0x004F03A8
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				this._action.Apply(origin, x, y, args);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014A1 RID: 5281
			private GenAction _action;
		}

		// Token: 0x02000113 RID: 275
		public class Count : GenAction
		{
			// Token: 0x0600185D RID: 6237 RVA: 0x004F21C6 File Offset: 0x004F03C6
			public Count(Ref<int> count)
			{
				this._count = count;
			}

			// Token: 0x0600185E RID: 6238 RVA: 0x004F21D5 File Offset: 0x004F03D5
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				this._count.Value++;
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014A2 RID: 5282
			private Ref<int> _count;
		}

		// Token: 0x02000114 RID: 276
		public class Scanner : GenAction
		{
			// Token: 0x0600185F RID: 6239 RVA: 0x004F21F5 File Offset: 0x004F03F5
			public Scanner(Ref<int> count)
			{
				this._count = count;
			}

			// Token: 0x06001860 RID: 6240 RVA: 0x004F2204 File Offset: 0x004F0404
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				this._count.Value++;
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014A3 RID: 5283
			private Ref<int> _count;
		}

		// Token: 0x02000115 RID: 277
		public class TileScanner : GenAction
		{
			// Token: 0x06001861 RID: 6241 RVA: 0x004F2224 File Offset: 0x004F0424
			public TileScanner(params ushort[] tiles)
			{
				this._tileIds = tiles;
				this._tileCounts = new Dictionary<ushort, int>();
				for (int i = 0; i < tiles.Length; i++)
				{
					this._tileCounts[this._tileIds[i]] = 0;
				}
			}

			// Token: 0x06001862 RID: 6242 RVA: 0x004F226C File Offset: 0x004F046C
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

			// Token: 0x06001863 RID: 6243 RVA: 0x004F22CC File Offset: 0x004F04CC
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

			// Token: 0x06001864 RID: 6244 RVA: 0x004F231D File Offset: 0x004F051D
			public Dictionary<ushort, int> GetResults()
			{
				return this._tileCounts;
			}

			// Token: 0x06001865 RID: 6245 RVA: 0x004F2325 File Offset: 0x004F0525
			public int GetCount(ushort tileId)
			{
				if (!this._tileCounts.ContainsKey(tileId))
				{
					return -1;
				}
				return this._tileCounts[tileId];
			}

			// Token: 0x040014A4 RID: 5284
			private ushort[] _tileIds;

			// Token: 0x040014A5 RID: 5285
			private Dictionary<ushort, int> _tileCounts;
		}

		// Token: 0x02000116 RID: 278
		public class Blank : GenAction
		{
			// Token: 0x06001866 RID: 6246 RVA: 0x004F2343 File Offset: 0x004F0543
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x02000117 RID: 279
		public class Custom : GenAction
		{
			// Token: 0x06001868 RID: 6248 RVA: 0x004F2358 File Offset: 0x004F0558
			public Custom(GenBase.CustomPerUnitAction perUnit)
			{
				this._perUnit = perUnit;
			}

			// Token: 0x06001869 RID: 6249 RVA: 0x004F2367 File Offset: 0x004F0567
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				return this._perUnit(x, y, args) | base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014A6 RID: 5286
			private GenBase.CustomPerUnitAction _perUnit;
		}

		// Token: 0x02000118 RID: 280
		public class ClearMetadata : GenAction
		{
			// Token: 0x0600186A RID: 6250 RVA: 0x004F2384 File Offset: 0x004F0584
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].ClearMetadata();
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x02000119 RID: 281
		public class Clear : GenAction
		{
			// Token: 0x0600186C RID: 6252 RVA: 0x004F23A2 File Offset: 0x004F05A2
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].ClearEverything();
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x0200011A RID: 282
		public class ClearTile : GenAction
		{
			// Token: 0x0600186E RID: 6254 RVA: 0x004F23C0 File Offset: 0x004F05C0
			public ClearTile(bool frameNeighbors = false)
			{
				this._frameNeighbors = frameNeighbors;
			}

			// Token: 0x0600186F RID: 6255 RVA: 0x004F23CF File Offset: 0x004F05CF
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				WorldUtils.ClearTile(x, y, this._frameNeighbors);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014A7 RID: 5287
			private bool _frameNeighbors;
		}

		// Token: 0x0200011B RID: 283
		public class ClearWall : GenAction
		{
			// Token: 0x06001870 RID: 6256 RVA: 0x004F23E9 File Offset: 0x004F05E9
			public ClearWall(bool frameNeighbors = false)
			{
				this._frameNeighbors = frameNeighbors;
			}

			// Token: 0x06001871 RID: 6257 RVA: 0x004F23F8 File Offset: 0x004F05F8
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				WorldUtils.ClearWall(x, y, this._frameNeighbors);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014A8 RID: 5288
			private bool _frameNeighbors;
		}

		// Token: 0x0200011C RID: 284
		public class HalfBlock : GenAction
		{
			// Token: 0x06001872 RID: 6258 RVA: 0x004F2412 File Offset: 0x004F0612
			public HalfBlock(bool value = true)
			{
				this._value = value;
			}

			// Token: 0x06001873 RID: 6259 RVA: 0x004F2421 File Offset: 0x004F0621
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].halfBrick(this._value);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014A9 RID: 5289
			private bool _value;
		}

		// Token: 0x0200011D RID: 285
		public class SetTile : GenAction
		{
			// Token: 0x06001874 RID: 6260 RVA: 0x004F2445 File Offset: 0x004F0645
			public SetTile(ushort type, bool setSelfFrames = false, bool setNeighborFrames = true, bool clearTile = true)
			{
				this._type = type;
				this._doFraming = setSelfFrames;
				this._doNeighborFraming = setNeighborFrames;
				this._clearTile = clearTile;
			}

			// Token: 0x06001875 RID: 6261 RVA: 0x004F246C File Offset: 0x004F066C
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

			// Token: 0x040014AA RID: 5290
			private ushort _type;

			// Token: 0x040014AB RID: 5291
			private bool _doFraming;

			// Token: 0x040014AC RID: 5292
			private bool _doNeighborFraming;

			// Token: 0x040014AD RID: 5293
			private bool _clearTile;
		}

		// Token: 0x0200011E RID: 286
		public class SetWall : GenAction
		{
			// Token: 0x06001876 RID: 6262 RVA: 0x004F24C9 File Offset: 0x004F06C9
			public SetWall(ushort type, bool setSelfFrames = false, bool setNeighborFrames = true, bool clearTile = true)
			{
				this._type = type;
				this._doFraming = setSelfFrames;
				this._doNeighborFraming = setNeighborFrames;
				this._clearTile = clearTile;
			}

			// Token: 0x06001877 RID: 6263 RVA: 0x004F24F0 File Offset: 0x004F06F0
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

			// Token: 0x040014AE RID: 5294
			private ushort _type;

			// Token: 0x040014AF RID: 5295
			private bool _doFraming;

			// Token: 0x040014B0 RID: 5296
			private bool _doNeighborFraming;

			// Token: 0x040014B1 RID: 5297
			private bool _clearTile;
		}

		// Token: 0x0200011F RID: 287
		public class SetTileKeepWall : GenAction
		{
			// Token: 0x06001878 RID: 6264 RVA: 0x004F2546 File Offset: 0x004F0746
			public SetTileKeepWall(ushort type, bool setSelfFrames = false, bool setNeighborFrames = true)
			{
				this._type = type;
				this._doFraming = setSelfFrames;
				this._doNeighborFraming = setNeighborFrames;
			}

			// Token: 0x06001879 RID: 6265 RVA: 0x004F2564 File Offset: 0x004F0764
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

			// Token: 0x040014B2 RID: 5298
			private ushort _type;

			// Token: 0x040014B3 RID: 5299
			private bool _doFraming;

			// Token: 0x040014B4 RID: 5300
			private bool _doNeighborFraming;
		}

		// Token: 0x02000120 RID: 288
		public class UpdateBounds : GenAction
		{
			// Token: 0x0600187A RID: 6266 RVA: 0x004F263D File Offset: 0x004F083D
			public UpdateBounds(DungeonBounds bounds)
			{
				this._bounds = bounds;
			}

			// Token: 0x0600187B RID: 6267 RVA: 0x004F264C File Offset: 0x004F084C
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				this._bounds.UpdateBounds(x, y);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014B5 RID: 5301
			private DungeonBounds _bounds;
		}

		// Token: 0x02000121 RID: 289
		public class DebugDraw : GenAction
		{
			// Token: 0x0600187C RID: 6268 RVA: 0x004F2666 File Offset: 0x004F0866
			public DebugDraw(SpriteBatch spriteBatch, Color color = default(Color))
			{
				this._spriteBatch = spriteBatch;
				this._color = color;
			}

			// Token: 0x0600187D RID: 6269 RVA: 0x004F267C File Offset: 0x004F087C
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				this._spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((x << 4) - (int)Main.screenPosition.X, (y << 4) - (int)Main.screenPosition.Y, 16, 16), this._color);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014B6 RID: 5302
			private Color _color;

			// Token: 0x040014B7 RID: 5303
			private SpriteBatch _spriteBatch;
		}

		// Token: 0x02000122 RID: 290
		public class SetSlope : GenAction
		{
			// Token: 0x0600187E RID: 6270 RVA: 0x004F26D6 File Offset: 0x004F08D6
			public SetSlope(int slope)
			{
				this._slope = slope;
			}

			// Token: 0x0600187F RID: 6271 RVA: 0x004F26E5 File Offset: 0x004F08E5
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				WorldGen.SlopeTile(x, y, this._slope, false, true);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014B8 RID: 5304
			private int _slope;
		}

		// Token: 0x02000123 RID: 291
		public class SetHalfTile : GenAction
		{
			// Token: 0x06001880 RID: 6272 RVA: 0x004F2702 File Offset: 0x004F0902
			public SetHalfTile(bool halfTile)
			{
				this._halfTile = halfTile;
			}

			// Token: 0x06001881 RID: 6273 RVA: 0x004F2711 File Offset: 0x004F0911
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].halfBrick(this._halfTile);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014B9 RID: 5305
			private bool _halfTile;
		}

		// Token: 0x02000124 RID: 292
		public class SetTilePaint : GenAction
		{
			// Token: 0x06001882 RID: 6274 RVA: 0x004F2735 File Offset: 0x004F0935
			public SetTilePaint(byte? paintID) : this((paintID != null) ? paintID.Value : 0)
			{
			}

			// Token: 0x06001883 RID: 6275 RVA: 0x004F2750 File Offset: 0x004F0950
			public SetTilePaint(byte paintID)
			{
				this.paintID = paintID;
			}

			// Token: 0x06001884 RID: 6276 RVA: 0x004F275F File Offset: 0x004F095F
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this.paintID != 0)
				{
					GenBase._tiles[x, y].color(this.paintID);
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014BA RID: 5306
			private byte paintID;
		}

		// Token: 0x02000125 RID: 293
		public class ClearTilePaint : GenAction
		{
			// Token: 0x06001886 RID: 6278 RVA: 0x004F278B File Offset: 0x004F098B
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].color(0);
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x02000126 RID: 294
		public class SetWallPaint : GenAction
		{
			// Token: 0x06001887 RID: 6279 RVA: 0x004F27AA File Offset: 0x004F09AA
			public SetWallPaint(byte? paintID) : this((paintID != null) ? paintID.Value : 0)
			{
			}

			// Token: 0x06001888 RID: 6280 RVA: 0x004F27C5 File Offset: 0x004F09C5
			public SetWallPaint(byte paintID)
			{
				this.paintID = paintID;
			}

			// Token: 0x06001889 RID: 6281 RVA: 0x004F27D4 File Offset: 0x004F09D4
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				if (this.paintID != 0)
				{
					GenBase._tiles[x, y].wallColor(this.paintID);
				}
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014BB RID: 5307
			private byte paintID;
		}

		// Token: 0x02000127 RID: 295
		public class ClearWallPaint : GenAction
		{
			// Token: 0x0600188B RID: 6283 RVA: 0x004F2800 File Offset: 0x004F0A00
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].wallColor(0);
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x02000128 RID: 296
		public class SetTileAndWallPaint : GenAction
		{
			// Token: 0x0600188C RID: 6284 RVA: 0x004F281F File Offset: 0x004F0A1F
			public SetTileAndWallPaint(byte paintID)
			{
				this.paintID = paintID;
			}

			// Token: 0x0600188D RID: 6285 RVA: 0x004F2830 File Offset: 0x004F0A30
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

			// Token: 0x040014BC RID: 5308
			private byte paintID;
		}

		// Token: 0x02000129 RID: 297
		public class ClearTileAndWallPaint : GenAction
		{
			// Token: 0x0600188F RID: 6287 RVA: 0x004F28AB File Offset: 0x004F0AAB
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].color(0);
				GenBase._tiles[x, y].wallColor(0);
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x0200012A RID: 298
		public class SetTileAndWallRainbowPaint : GenAction
		{
			// Token: 0x06001891 RID: 6289 RVA: 0x004F28DC File Offset: 0x004F0ADC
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

		// Token: 0x0200012B RID: 299
		public class PlaceTile : GenAction
		{
			// Token: 0x06001892 RID: 6290 RVA: 0x004F2947 File Offset: 0x004F0B47
			public PlaceTile(ushort type, int style = 0)
			{
				this._type = type;
				this._style = style;
			}

			// Token: 0x06001893 RID: 6291 RVA: 0x004F295D File Offset: 0x004F0B5D
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				WorldGen.PlaceTile(x, y, (int)this._type, true, false, -1, this._style);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014BD RID: 5309
			private ushort _type;

			// Token: 0x040014BE RID: 5310
			private int _style;
		}

		// Token: 0x0200012C RID: 300
		public class RemoveWall : GenAction
		{
			// Token: 0x06001894 RID: 6292 RVA: 0x004F2981 File Offset: 0x004F0B81
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].wall = 0;
				return base.UnitApply(origin, x, y, args);
			}
		}

		// Token: 0x0200012D RID: 301
		public class PlaceWall : GenAction
		{
			// Token: 0x06001896 RID: 6294 RVA: 0x004F29A0 File Offset: 0x004F0BA0
			public PlaceWall(ushort type, bool neighbors = true)
			{
				this._type = type;
				this._neighbors = neighbors;
			}

			// Token: 0x06001897 RID: 6295 RVA: 0x004F29B8 File Offset: 0x004F0BB8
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

			// Token: 0x040014BF RID: 5311
			private ushort _type;

			// Token: 0x040014C0 RID: 5312
			private bool _neighbors;
		}

		// Token: 0x0200012E RID: 302
		public class SetLiquid : GenAction
		{
			// Token: 0x06001898 RID: 6296 RVA: 0x004F2A1F File Offset: 0x004F0C1F
			public SetLiquid(int type = 0, byte value = 255)
			{
				this._value = value;
				this._type = type;
			}

			// Token: 0x06001899 RID: 6297 RVA: 0x004F2A35 File Offset: 0x004F0C35
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				GenBase._tiles[x, y].liquidType(this._type);
				GenBase._tiles[x, y].liquid = this._value;
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014C1 RID: 5313
			private int _type;

			// Token: 0x040014C2 RID: 5314
			private byte _value;
		}

		// Token: 0x0200012F RID: 303
		public class SwapSolidTile : GenAction
		{
			// Token: 0x0600189A RID: 6298 RVA: 0x004F2A70 File Offset: 0x004F0C70
			public SwapSolidTile(ushort type)
			{
				this._type = type;
			}

			// Token: 0x0600189B RID: 6299 RVA: 0x004F2A80 File Offset: 0x004F0C80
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

			// Token: 0x040014C3 RID: 5315
			private ushort _type;
		}

		// Token: 0x02000130 RID: 304
		public class SetFrames : GenAction
		{
			// Token: 0x0600189C RID: 6300 RVA: 0x004F2AC0 File Offset: 0x004F0CC0
			public SetFrames(bool frameNeighbors = false)
			{
				this._frameNeighbors = frameNeighbors;
			}

			// Token: 0x0600189D RID: 6301 RVA: 0x004F2ACF File Offset: 0x004F0CCF
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				WorldUtils.TileFrame(x, y, this._frameNeighbors);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014C4 RID: 5316
			private bool _frameNeighbors;
		}

		// Token: 0x02000131 RID: 305
		public class Smooth : GenAction
		{
			// Token: 0x0600189E RID: 6302 RVA: 0x004F2AE9 File Offset: 0x004F0CE9
			public Smooth(bool applyToNeighbors = false)
			{
				this._applyToNeighbors = applyToNeighbors;
			}

			// Token: 0x0600189F RID: 6303 RVA: 0x004F2AF8 File Offset: 0x004F0CF8
			public override bool Apply(Point origin, int x, int y, params object[] args)
			{
				Tile.SmoothSlope(x, y, this._applyToNeighbors, false);
				return base.UnitApply(origin, x, y, args);
			}

			// Token: 0x040014C5 RID: 5317
			private bool _applyToNeighbors;
		}
	}
}
