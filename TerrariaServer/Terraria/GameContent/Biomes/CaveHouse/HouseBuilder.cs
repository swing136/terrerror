using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Generation;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Biomes.CaveHouse
{
	// Token: 0x02000982 RID: 2434
	public class HouseBuilder
	{
		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06004A7F RID: 19071 RVA: 0x006ADE10 File Offset: 0x006AC010
		// (set) Token: 0x06004A80 RID: 19072 RVA: 0x006ADE18 File Offset: 0x006AC018
		public double ChestChance { get; set; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06004A81 RID: 19073 RVA: 0x006ADE21 File Offset: 0x006AC021
		// (set) Token: 0x06004A82 RID: 19074 RVA: 0x006ADE29 File Offset: 0x006AC029
		public ushort TileType { get; protected set; }

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06004A83 RID: 19075 RVA: 0x006ADE32 File Offset: 0x006AC032
		// (set) Token: 0x06004A84 RID: 19076 RVA: 0x006ADE3A File Offset: 0x006AC03A
		public ushort WallType { get; protected set; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06004A85 RID: 19077 RVA: 0x006ADE43 File Offset: 0x006AC043
		// (set) Token: 0x06004A86 RID: 19078 RVA: 0x006ADE4B File Offset: 0x006AC04B
		public ushort BeamType { get; protected set; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06004A87 RID: 19079 RVA: 0x006ADE54 File Offset: 0x006AC054
		// (set) Token: 0x06004A88 RID: 19080 RVA: 0x006ADE5C File Offset: 0x006AC05C
		public byte BeamPaint { get; protected set; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06004A89 RID: 19081 RVA: 0x006ADE65 File Offset: 0x006AC065
		// (set) Token: 0x06004A8A RID: 19082 RVA: 0x006ADE6D File Offset: 0x006AC06D
		public int PlatformStyle { get; protected set; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06004A8B RID: 19083 RVA: 0x006ADE76 File Offset: 0x006AC076
		// (set) Token: 0x06004A8C RID: 19084 RVA: 0x006ADE7E File Offset: 0x006AC07E
		public int DoorStyle { get; protected set; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06004A8D RID: 19085 RVA: 0x006ADE87 File Offset: 0x006AC087
		// (set) Token: 0x06004A8E RID: 19086 RVA: 0x006ADE8F File Offset: 0x006AC08F
		public int TableStyle { get; protected set; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06004A8F RID: 19087 RVA: 0x006ADE98 File Offset: 0x006AC098
		// (set) Token: 0x06004A90 RID: 19088 RVA: 0x006ADEA0 File Offset: 0x006AC0A0
		public bool UsesTables2 { get; protected set; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06004A91 RID: 19089 RVA: 0x006ADEA9 File Offset: 0x006AC0A9
		// (set) Token: 0x06004A92 RID: 19090 RVA: 0x006ADEB1 File Offset: 0x006AC0B1
		public int WorkbenchStyle { get; protected set; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06004A93 RID: 19091 RVA: 0x006ADEBA File Offset: 0x006AC0BA
		// (set) Token: 0x06004A94 RID: 19092 RVA: 0x006ADEC2 File Offset: 0x006AC0C2
		public int PianoStyle { get; protected set; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06004A95 RID: 19093 RVA: 0x006ADECB File Offset: 0x006AC0CB
		// (set) Token: 0x06004A96 RID: 19094 RVA: 0x006ADED3 File Offset: 0x006AC0D3
		public int BookcaseStyle { get; protected set; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06004A97 RID: 19095 RVA: 0x006ADEDC File Offset: 0x006AC0DC
		// (set) Token: 0x06004A98 RID: 19096 RVA: 0x006ADEE4 File Offset: 0x006AC0E4
		public int ChairStyle { get; protected set; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06004A99 RID: 19097 RVA: 0x006ADEED File Offset: 0x006AC0ED
		// (set) Token: 0x06004A9A RID: 19098 RVA: 0x006ADEF5 File Offset: 0x006AC0F5
		public int ChestStyle { get; protected set; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06004A9B RID: 19099 RVA: 0x006ADEFE File Offset: 0x006AC0FE
		// (set) Token: 0x06004A9C RID: 19100 RVA: 0x006ADF06 File Offset: 0x006AC106
		public bool UsesContainers2 { get; protected set; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06004A9D RID: 19101 RVA: 0x006ADF0F File Offset: 0x006AC10F
		// (set) Token: 0x06004A9E RID: 19102 RVA: 0x006ADF17 File Offset: 0x006AC117
		public ReadOnlyCollection<Rectangle> Rooms { get; private set; }

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06004A9F RID: 19103 RVA: 0x006ADF20 File Offset: 0x006AC120
		public Rectangle TopRoom
		{
			get
			{
				return this.Rooms.First<Rectangle>();
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06004AA0 RID: 19104 RVA: 0x006ADF2D File Offset: 0x006AC12D
		public Rectangle BottomRoom
		{
			get
			{
				return this.Rooms.Last<Rectangle>();
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06004AA1 RID: 19105 RVA: 0x004F2B13 File Offset: 0x004F0D13
		private UnifiedRandom _random
		{
			get
			{
				return WorldGen.genRand;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06004AA2 RID: 19106 RVA: 0x004F2B1A File Offset: 0x004F0D1A
		private Tile[,] _tiles
		{
			get
			{
				return Main.tile;
			}
		}

		// Token: 0x06004AA3 RID: 19107 RVA: 0x006ADF3A File Offset: 0x006AC13A
		private HouseBuilder()
		{
			this.IsValid = false;
		}

		// Token: 0x06004AA4 RID: 19108 RVA: 0x006ADF60 File Offset: 0x006AC160
		protected HouseBuilder(HouseType type, IEnumerable<Rectangle> rooms)
		{
			this.Type = type;
			this.IsValid = true;
			List<Rectangle> list = rooms.ToList<Rectangle>();
			list.Sort((Rectangle lhs, Rectangle rhs) => lhs.Top.CompareTo(rhs.Top));
			this.Rooms = list.AsReadOnly();
		}

		// Token: 0x06004AA5 RID: 19109 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void AgeRoom(Rectangle room)
		{
		}

		// Token: 0x06004AA6 RID: 19110 RVA: 0x006ADFD0 File Offset: 0x006AC1D0
		public void PotentiallyConvertToRainbowMossBlock()
		{
			if (WorldGen.SecretSeed.rainbowStuff.Enabled && WorldGen.genRand.Next(2) == 0)
			{
				this.TileType = 692;
				this.WallType = 346;
				this.PlatformStyle = 43;
				this.DoorStyle = 44;
			}
		}

		// Token: 0x06004AA7 RID: 19111 RVA: 0x006AE01C File Offset: 0x006AC21C
		public void PotentiallyConvertToRainbowBrick()
		{
			if (Main.tenthAnniversaryWorld)
			{
				if (Main.getGoodWorld)
				{
					if (WorldGen.genRand.Next(7) == 0)
					{
						this.TileType = 160;
						this.WallType = 44;
						return;
					}
				}
				else if (WorldGen.genRand.Next(2) == 0)
				{
					this.TileType = 160;
					this.WallType = 44;
				}
			}
		}

		// Token: 0x06004AA8 RID: 19112 RVA: 0x006AE078 File Offset: 0x006AC278
		public void RainbowifyOnTenthAnniversaryWorlds()
		{
			if (!Main.tenthAnniversaryWorld || (this.TileType == 160 && WorldGen.genRand.Next(2) == 0))
			{
				return;
			}
			foreach (Rectangle rectangle in this.Rooms)
			{
				WorldUtils.Gen(new Point(rectangle.X, rectangle.Y), new Shapes.Rectangle(rectangle.Width, rectangle.Height), new Actions.SetTileAndWallRainbowPaint());
			}
		}

		// Token: 0x06004AA9 RID: 19113 RVA: 0x006AE110 File Offset: 0x006AC310
		public void PotentiallyConvertToSeedHouse()
		{
			if (WorldGen.SecretSeed.errorWorld.Enabled)
			{
				this.PlatformStyle = WorldGen.genRand.Next(49);
				this.DoorStyle = WorldGen.genRand.Next(49);
				this.TableStyle = WorldGen.genRand.Next(35);
				this.WorkbenchStyle = WorldGen.genRand.Next(44);
				this.PianoStyle = WorldGen.genRand.Next(39);
				this.BookcaseStyle = WorldGen.genRand.Next(40);
				this.ChairStyle = WorldGen.genRand.Next(44);
				switch (WorldGen.genRand.Next(20))
				{
				default:
					this.TileType = 159;
					this.WallType = 43;
					return;
				case 1:
					this.TileType = 422;
					this.WallType = 225;
					return;
				case 2:
					this.TileType = 194;
					this.WallType = 75;
					return;
				case 3:
					this.TileType = 541;
					this.WallType = 318;
					this.PlatformStyle = 48;
					return;
				case 4:
					this.TileType = 137;
					this.WallType = 147;
					return;
				case 5:
					this.TileType = 48;
					this.WallType = 245;
					return;
				case 6:
					this.TileType = 370;
					this.WallType = 182;
					return;
				case 7:
					this.TileType = 140;
					this.WallType = 33;
					return;
				case 8:
					this.TileType = 347;
					this.WallType = 174;
					return;
				case 9:
					this.TileType = 508;
					this.WallType = 243;
					return;
				case 10:
					this.TileType = 507;
					this.WallType = 242;
					return;
				case 11:
					this.TileType = 546;
					this.WallType = 167;
					return;
				case 12:
					this.TileType = 329;
					this.WallType = 169;
					return;
				case 13:
					this.TileType = 326;
					this.WallType = 136;
					return;
				case 14:
					this.TileType = 327;
					this.WallType = 137;
					return;
				case 15:
					this.TileType = 345;
					this.WallType = 172;
					return;
				case 16:
					this.TileType = 708;
					this.WallType = 347;
					return;
				case 17:
					this.TileType = 501;
					this.WallType = 238;
					return;
				case 18:
					this.TileType = 272;
					this.WallType = 225;
					return;
				case 19:
					this.TileType = 421;
					this.WallType = 225;
					return;
				}
			}
			else
			{
				if (WorldGen.genRand.NextFloat() > 0.4f)
				{
					return;
				}
				bool flag = this.Type == HouseType.Wood;
				bool flag2 = this.Type == HouseType.Desert;
				bool flag3 = this.Type == HouseType.Jungle;
				bool flag4 = this.Type == HouseType.Ice;
				List<ushort> list = new List<ushort>();
				if (flag3 && Main.notTheBeesWorld && Main.tenthAnniversaryWorld)
				{
					list.Add(562);
					list.Add(563);
					list.Add(229);
				}
				if ((flag || flag4) && Main.drunkWorld && Main.tenthAnniversaryWorld)
				{
					if (flag4)
					{
						list.Add(197);
					}
					else
					{
						list.Add(193);
					}
				}
				if (flag4 && WorldGen.SecretSeed.worldIsFrozen.Enabled && WorldGen.genRand.Next(3) == 0)
				{
					list.Add(145);
					list.Add(146);
				}
				if (flag2 && Main.remixWorld && Main.getGoodWorld)
				{
					list.Add(188);
				}
				if (list.Count <= 0)
				{
					return;
				}
				ushort num = list[WorldGen.genRand.Next(list.Count)];
				if (num <= 193)
				{
					if (num <= 146)
					{
						if (num == 145)
						{
							this.TileType = num;
							this.WallType = 29;
							this.BeamType = 574;
							this.BeamPaint = 26;
							return;
						}
						if (num != 146)
						{
							return;
						}
						this.TileType = num;
						this.WallType = 30;
						this.BeamType = 574;
						this.BeamPaint = 26;
						return;
					}
					else
					{
						if (num == 188)
						{
							this.TileType = num;
							this.WallType = 72;
							this.BeamType = 124;
							this.BeamPaint = 17;
							this.PlatformStyle = 25;
							this.DoorStyle = 4;
							this.TableStyle = 30;
							this.UsesTables2 = false;
							this.WorkbenchStyle = 5;
							this.PianoStyle = 17;
							this.BookcaseStyle = 6;
							this.ChairStyle = 6;
							this.ChestStyle = 42;
							this.UsesContainers2 = false;
							return;
						}
						if (num != 193)
						{
							return;
						}
						this.TileType = num;
						this.WallType = 76;
						this.BeamType = 124;
						this.BeamPaint = 19;
						this.PlatformStyle = 20;
						this.DoorStyle = 31;
						this.TableStyle = 29;
						this.UsesTables2 = false;
						this.WorkbenchStyle = 8;
						this.PianoStyle = 24;
						this.BookcaseStyle = 26;
						this.ChairStyle = 31;
						this.ChestStyle = 34;
						this.UsesContainers2 = false;
						return;
					}
				}
				else if (num <= 229)
				{
					if (num == 197)
					{
						this.TileType = num;
						this.WallType = 76;
						this.BeamType = 574;
						this.BeamPaint = 26;
						this.PlatformStyle = 20;
						this.DoorStyle = 31;
						this.TableStyle = 29;
						this.UsesTables2 = false;
						this.WorkbenchStyle = 8;
						this.PianoStyle = 24;
						this.BookcaseStyle = 26;
						this.ChairStyle = 31;
						this.ChestStyle = 34;
						this.UsesContainers2 = false;
						return;
					}
					if (num != 229)
					{
						return;
					}
					this.TileType = num;
					this.WallType = 86;
					this.BeamType = 575;
					this.BeamPaint = 15;
					this.PlatformStyle = 24;
					this.DoorStyle = 22;
					this.TableStyle = 19;
					this.UsesTables2 = false;
					this.WorkbenchStyle = 19;
					this.PianoStyle = 9;
					this.BookcaseStyle = 9;
					this.ChairStyle = 22;
					this.ChestStyle = 29;
					this.UsesContainers2 = false;
					return;
				}
				else
				{
					if (num == 562)
					{
						this.TileType = num;
						this.WallType = 312;
						this.BeamType = 575;
						this.BeamPaint = 16;
						this.PlatformStyle = 44;
						this.DoorStyle = 45;
						this.TableStyle = 8;
						this.UsesTables2 = true;
						this.WorkbenchStyle = 40;
						this.PianoStyle = 39;
						this.BookcaseStyle = 40;
						this.ChairStyle = 44;
						this.ChestStyle = 11;
						this.UsesContainers2 = true;
						return;
					}
					if (num != 563)
					{
						return;
					}
					this.TileType = num;
					this.WallType = 313;
					this.BeamType = 575;
					this.BeamPaint = 16;
					this.PlatformStyle = 44;
					this.DoorStyle = 45;
					this.TableStyle = 8;
					this.UsesTables2 = true;
					this.WorkbenchStyle = 40;
					this.PianoStyle = 39;
					this.BookcaseStyle = 40;
					this.ChairStyle = 44;
					this.ChestStyle = 11;
					this.UsesContainers2 = true;
					return;
				}
			}
		}

		// Token: 0x06004AAA RID: 19114 RVA: 0x006AE834 File Offset: 0x006ACA34
		public void PaintSeedHouses()
		{
			if (this.TileType == 197 && Main.drunkWorld && Main.tenthAnniversaryWorld)
			{
				foreach (Rectangle rectangle in this.Rooms)
				{
					WorldUtils.Gen(new Point(rectangle.X, rectangle.Y), new Shapes.Rectangle(rectangle.Width, rectangle.Height), Actions.Chain(new GenAction[]
					{
						new Modifiers.OnlyTiles(new ushort[]
						{
							19,
							10,
							11,
							14,
							18,
							87,
							101,
							15,
							21
						}),
						new Actions.SetTilePaint(7)
					}));
					WorldUtils.Gen(new Point(rectangle.X, rectangle.Y), new Shapes.Rectangle(rectangle.Width, rectangle.Height), Actions.Chain(new GenAction[]
					{
						new Modifiers.OnlyWalls(new ushort[]
						{
							this.WallType
						}),
						new Actions.SetWallPaint(7)
					}));
				}
			}
		}

		// Token: 0x06004AAB RID: 19115 RVA: 0x006AE950 File Offset: 0x006ACB50
		public virtual void Place(HouseBuilderContext context, StructureMap structures)
		{
			this.PlaceEmptyRooms();
			foreach (Rectangle area in this.Rooms)
			{
				structures.AddProtectedStructure(area, 8);
			}
			this.PlaceStairs();
			this.PlaceDoors();
			this.PlacePlatforms();
			this.PlaceSupportBeams();
			this.PlaceBiomeSpecificPriorityTool(context);
			this.FillRooms();
			foreach (Rectangle room in this.Rooms)
			{
				this.AgeRoom(room);
			}
			this.PlaceChests();
			this.PlaceBiomeSpecificTool(context);
			this.PaintSeedHouses();
		}

		// Token: 0x06004AAC RID: 19116 RVA: 0x006AEA18 File Offset: 0x006ACC18
		private void PlaceEmptyRooms()
		{
			foreach (Rectangle rectangle in this.Rooms)
			{
				WorldUtils.Gen(new Point(rectangle.X, rectangle.Y), new Shapes.Rectangle(rectangle.Width, rectangle.Height), Actions.Chain(new GenAction[]
				{
					new Actions.SetTileKeepWall(this.TileType, false, true),
					new Actions.SetFrames(true)
				}));
				WorldUtils.Gen(new Point(rectangle.X + 1, rectangle.Y + 1), new Shapes.Rectangle(rectangle.Width - 2, rectangle.Height - 2), Actions.Chain(new GenAction[]
				{
					new Actions.ClearTile(true),
					new Actions.PlaceWall(this.WallType, true)
				}));
			}
		}

		// Token: 0x06004AAD RID: 19117 RVA: 0x006AEB04 File Offset: 0x006ACD04
		private void FillRooms()
		{
			int x = 14;
			if (this.UsesTables2)
			{
				x = 469;
			}
			Point[] choices = new Point[]
			{
				new Point(x, this.TableStyle),
				new Point(16, 0),
				new Point(18, this.WorkbenchStyle),
				new Point(86, 0),
				new Point(87, this.PianoStyle),
				new Point(94, 0),
				new Point(101, this.BookcaseStyle)
			};
			foreach (Rectangle rectangle in this.Rooms)
			{
				int num = rectangle.Width / 8;
				int num2 = rectangle.Width / (num + 1);
				int num3 = this._random.Next(2);
				for (int i = 0; i < num; i++)
				{
					int num4 = (i + 1) * num2 + rectangle.X;
					int num5 = i + num3 % 2;
					if (num5 != 0)
					{
						if (num5 == 1)
						{
							int num6 = rectangle.Y + 1;
							WorldGen.PlaceTile(num4, num6, 34, true, false, -1, this._random.Next(6));
							for (int j = -1; j < 2; j++)
							{
								for (int k = 0; k < 3; k++)
								{
									Tile tile = this._tiles[j + num4, k + num6];
									tile.frameX += 54;
								}
							}
						}
					}
					else
					{
						int num6 = rectangle.Y + Math.Min(rectangle.Height / 2, rectangle.Height - 5);
						PaintingEntry paintingEntry = (this.Type == HouseType.Desert) ? WorldGen.RandHousePictureDesert() : WorldGen.RandHousePicture();
						WorldGen.PlaceTile(num4, num6, paintingEntry.tileType, true, false, -1, paintingEntry.style);
					}
				}
				int l = rectangle.Width / 8 + 3;
				WorldGen.SetupStatueList();
				while (l > 0)
				{
					int num7 = this._random.Next(rectangle.Width - 3) + 1 + rectangle.X;
					int num8 = rectangle.Y + rectangle.Height - 2;
					switch (this._random.Next(4))
					{
					case 0:
						WorldGen.PlaceSmallPile(num7, num8, this._random.Next(31, 34), 1, 185);
						break;
					case 1:
						WorldGen.PlaceTile(num7, num8, 186, true, false, -1, this._random.Next(22, 26));
						break;
					case 2:
					{
						int num9 = this._random.Next(2, GenVars.statueList.Length);
						WorldGen.PlaceTile(num7, num8, (int)GenVars.statueList[num9].X, true, false, -1, (int)GenVars.statueList[num9].Y);
						if (GenVars.StatuesWithTraps.Contains(num9))
						{
							WorldGen.PlaceStatueTrap(num7, num8);
						}
						break;
					}
					case 3:
					{
						Point point = Utils.SelectRandom<Point>(this._random, choices);
						WorldGen.PlaceTile(num7, num8, point.X, true, false, -1, point.Y);
						break;
					}
					}
					l--;
				}
			}
		}

		// Token: 0x06004AAE RID: 19118 RVA: 0x006AEE5C File Offset: 0x006AD05C
		private void PlaceStairs()
		{
			foreach (Tuple<Point, Point> tuple in this.CreateStairsList())
			{
				Point item = tuple.Item1;
				Point item2 = tuple.Item2;
				int num = (item2.X > item.X) ? 1 : -1;
				ShapeData shapeData = new ShapeData();
				for (int i = 0; i < item2.Y - item.Y; i++)
				{
					shapeData.Add(num * (i + 1), i);
				}
				WorldUtils.Gen(item, new ModShapes.All(shapeData), Actions.Chain(new GenAction[]
				{
					new Actions.PlaceTile(19, this.PlatformStyle),
					new Actions.SetSlope((num == 1) ? 1 : 2),
					new Actions.SetFrames(true)
				}));
				WorldUtils.Gen(new Point(item.X + ((num == 1) ? 1 : -4), item.Y - 1), new Shapes.Rectangle(4, 1), Actions.Chain(new GenAction[]
				{
					new Actions.Clear(),
					new Actions.PlaceWall(this.WallType, true),
					new Actions.PlaceTile(19, this.PlatformStyle),
					new Actions.SetFrames(true)
				}));
			}
		}

		// Token: 0x06004AAF RID: 19119 RVA: 0x006AEFB4 File Offset: 0x006AD1B4
		private List<Tuple<Point, Point>> CreateStairsList()
		{
			List<Tuple<Point, Point>> list = new List<Tuple<Point, Point>>();
			for (int i = 1; i < this.Rooms.Count; i++)
			{
				Rectangle rectangle = this.Rooms[i];
				Rectangle rectangle2 = this.Rooms[i - 1];
				int num = rectangle2.X - rectangle.X;
				int num2 = rectangle.X + rectangle.Width - (rectangle2.X + rectangle2.Width);
				if (num > num2)
				{
					list.Add(new Tuple<Point, Point>(new Point(rectangle.X + rectangle.Width - 1, rectangle.Y + 1), new Point(rectangle.X + rectangle.Width - rectangle.Height + 1, rectangle.Y + rectangle.Height - 1)));
				}
				else
				{
					list.Add(new Tuple<Point, Point>(new Point(rectangle.X, rectangle.Y + 1), new Point(rectangle.X + rectangle.Height - 1, rectangle.Y + rectangle.Height - 1)));
				}
			}
			return list;
		}

		// Token: 0x06004AB0 RID: 19120 RVA: 0x006AF0C4 File Offset: 0x006AD2C4
		private void PlaceDoors()
		{
			foreach (Point point in this.CreateDoorList())
			{
				WorldUtils.Gen(point, new Shapes.Rectangle(1, 3), new Actions.ClearTile(true));
				WorldGen.PlaceTile(point.X, point.Y, 10, true, true, -1, this.DoorStyle);
			}
		}

		// Token: 0x06004AB1 RID: 19121 RVA: 0x006AF144 File Offset: 0x006AD344
		private List<Point> CreateDoorList()
		{
			List<Point> list = new List<Point>();
			foreach (Rectangle rectangle in this.Rooms)
			{
				int y;
				if (HouseBuilder.FindSideExit(new Rectangle(rectangle.X + rectangle.Width, rectangle.Y + 1, 1, rectangle.Height - 2), false, out y))
				{
					list.Add(new Point(rectangle.X + rectangle.Width - 1, y));
				}
				if (HouseBuilder.FindSideExit(new Rectangle(rectangle.X, rectangle.Y + 1, 1, rectangle.Height - 2), true, out y))
				{
					list.Add(new Point(rectangle.X, y));
				}
			}
			return list;
		}

		// Token: 0x06004AB2 RID: 19122 RVA: 0x006AF218 File Offset: 0x006AD418
		private void PlacePlatforms()
		{
			foreach (Point origin in this.CreatePlatformsList())
			{
				WorldUtils.Gen(origin, new Shapes.Rectangle(3, 1), Actions.Chain(new GenAction[]
				{
					new Actions.ClearMetadata(),
					new Actions.PlaceTile(19, this.PlatformStyle),
					new Actions.SetFrames(true)
				}));
			}
		}

		// Token: 0x06004AB3 RID: 19123 RVA: 0x006AF29C File Offset: 0x006AD49C
		private List<Point> CreatePlatformsList()
		{
			List<Point> list = new List<Point>();
			Rectangle topRoom = this.TopRoom;
			Rectangle bottomRoom = this.BottomRoom;
			int x;
			if (HouseBuilder.FindVerticalExit(new Rectangle(topRoom.X + 2, topRoom.Y, topRoom.Width - 4, 1), true, out x))
			{
				list.Add(new Point(x, topRoom.Y));
			}
			if (HouseBuilder.FindVerticalExit(new Rectangle(bottomRoom.X + 2, bottomRoom.Y + bottomRoom.Height - 1, bottomRoom.Width - 4, 1), false, out x))
			{
				list.Add(new Point(x, bottomRoom.Y + bottomRoom.Height - 1));
			}
			return list;
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x006AF340 File Offset: 0x006AD540
		private void PlaceSupportBeams()
		{
			foreach (Rectangle rectangle in this.CreateSupportBeamList())
			{
				if (rectangle.Height > 1 && this._tiles[rectangle.X, rectangle.Y - 1].type != 19)
				{
					WorldUtils.Gen(new Point(rectangle.X, rectangle.Y), new Shapes.Rectangle(rectangle.Width, rectangle.Height), Actions.Chain(new GenAction[]
					{
						new Actions.SetTileKeepWall(this.BeamType, false, true),
						new Actions.SetFrames(true),
						new Actions.SetTilePaint(this.BeamPaint)
					}));
					Tile tile = this._tiles[rectangle.X, rectangle.Y + rectangle.Height];
					tile.slope(0);
					tile.halfBrick(false);
				}
			}
		}

		// Token: 0x06004AB5 RID: 19125 RVA: 0x006AF448 File Offset: 0x006AD648
		private List<Rectangle> CreateSupportBeamList()
		{
			List<Rectangle> list = new List<Rectangle>();
			int num = this.Rooms.Min((Rectangle room) => room.Left);
			int num2 = this.Rooms.Max((Rectangle room) => room.Right) - 1;
			int num3 = 6;
			while (num3 > 4 && (num2 - num) % num3 != 0)
			{
				num3--;
			}
			for (int i = num; i <= num2; i += num3)
			{
				for (int j = 0; j < this.Rooms.Count; j++)
				{
					Rectangle rectangle = this.Rooms[j];
					if (i >= rectangle.X && i < rectangle.X + rectangle.Width)
					{
						int num4 = rectangle.Y + rectangle.Height;
						int num5 = 50;
						for (int k = j + 1; k < this.Rooms.Count; k++)
						{
							if (i >= this.Rooms[k].X && i < this.Rooms[k].X + this.Rooms[k].Width)
							{
								num5 = Math.Min(num5, this.Rooms[k].Y - num4);
							}
						}
						if (num5 > 0)
						{
							Point point;
							bool flag = WorldUtils.Find(new Point(i, num4), Searches.Chain(new Searches.Down(num5), new GenCondition[]
							{
								new Conditions.IsSolid()
							}), out point);
							if (num5 < 50 && !WorldGen.SecretSeed.GenerateBiggerAbandonedHouses)
							{
								flag = true;
								point = new Point(i, num4 + num5);
							}
							if (flag)
							{
								list.Add(new Rectangle(i, num4, 1, point.Y - num4));
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06004AB6 RID: 19126 RVA: 0x006AF62C File Offset: 0x006AD82C
		private static bool FindVerticalExit(Rectangle wall, bool isUp, out int exitX)
		{
			Point point;
			bool result = WorldUtils.Find(new Point(wall.X + wall.Width - 3, wall.Y + (isUp ? -5 : 0)), Searches.Chain(new Searches.Left(wall.Width - 3), new GenCondition[]
			{
				new Conditions.IsSolid().Not().AreaOr(3, 5)
			}), out point);
			exitX = point.X;
			return result;
		}

		// Token: 0x06004AB7 RID: 19127 RVA: 0x006AF698 File Offset: 0x006AD898
		private static bool FindSideExit(Rectangle wall, bool isLeft, out int exitY)
		{
			Point point;
			bool result = WorldUtils.Find(new Point(wall.X + (isLeft ? -4 : 0), wall.Y + wall.Height - 3), Searches.Chain(new Searches.Up(wall.Height - 3), new GenCondition[]
			{
				new Conditions.IsSolid().Not().AreaOr(4, 3)
			}), out point);
			exitY = point.Y;
			return result;
		}

		// Token: 0x06004AB8 RID: 19128 RVA: 0x006AF704 File Offset: 0x006AD904
		private void PlaceChests()
		{
			if (this._random.NextDouble() > this.ChestChance)
			{
				return;
			}
			bool flag = false;
			foreach (Rectangle rectangle in this.Rooms)
			{
				int num = rectangle.Height - 1 + rectangle.Y;
				bool flag2 = num > (int)Main.worldSurface;
				ushort chestTileType = (flag2 && this.UsesContainers2) ? 467 : 21;
				int chestStyle = flag2 ? this.ChestStyle : 0;
				int num2 = 0;
				while (num2 < 10 && !(flag = WorldGen.AddBuriedChest(this._random.Next(2, rectangle.Width - 2) + rectangle.X, num, 0, false, chestStyle, false, chestTileType)))
				{
					num2++;
				}
				if (flag)
				{
					break;
				}
				int num3 = rectangle.X + 2;
				while (num3 <= rectangle.X + rectangle.Width - 2 && !(flag = WorldGen.AddBuriedChest(num3, num, 0, false, chestStyle, false, chestTileType)))
				{
					num3++;
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				foreach (Rectangle rectangle2 in this.Rooms)
				{
					int num4 = rectangle2.Y - 1;
					bool flag3 = num4 > (int)Main.worldSurface;
					ushort chestTileType2 = (flag3 && this.UsesContainers2) ? 467 : 21;
					int chestStyle2 = flag3 ? this.ChestStyle : 0;
					int num5 = 0;
					while (num5 < 10 && !(flag = WorldGen.AddBuriedChest(this._random.Next(2, rectangle2.Width - 2) + rectangle2.X, num4, 0, false, chestStyle2, false, chestTileType2)))
					{
						num5++;
					}
					if (flag)
					{
						break;
					}
					int num6 = rectangle2.X + 2;
					while (num6 <= rectangle2.X + rectangle2.Width - 2 && !(flag = WorldGen.AddBuriedChest(num6, num4, 0, false, chestStyle2, false, chestTileType2)))
					{
						num6++;
					}
					if (flag)
					{
						break;
					}
				}
			}
			if (!flag)
			{
				for (int i = 0; i < 1000; i++)
				{
					int i2 = this._random.Next(this.Rooms[0].X - 30, this.Rooms[0].X + 30);
					int num7 = this._random.Next(this.Rooms[0].Y - 30, this.Rooms[0].Y + 30);
					bool flag4 = num7 > (int)Main.worldSurface;
					ushort chestTileType3 = (flag4 && this.UsesContainers2) ? 467 : 21;
					int chestStyle3 = flag4 ? this.ChestStyle : 0;
					if (flag = WorldGen.AddBuriedChest(i2, num7, 0, false, chestStyle3, false, chestTileType3))
					{
						break;
					}
				}
			}
		}

		// Token: 0x06004AB9 RID: 19129 RVA: 0x006AF9E8 File Offset: 0x006ADBE8
		private void PlaceBiomeSpecificPriorityTool(HouseBuilderContext context)
		{
			if (this.Type == HouseType.Desert && GenVars.extraBastStatueCount < GenVars.extraBastStatueCountMax)
			{
				bool flag = false;
				foreach (Rectangle rectangle in this.Rooms)
				{
					int num = rectangle.Height - 2 + rectangle.Y;
					if (WorldGen.remixWorldGen && (double)num > Main.rockLayer)
					{
						return;
					}
					for (int i = 0; i < 10; i++)
					{
						int num2 = this._random.Next(2, rectangle.Width - 2) + rectangle.X;
						WorldGen.PlaceTile(num2, num, 506, true, true, -1, 0);
						if (flag = (this._tiles[num2, num].active() && this._tiles[num2, num].type == 506))
						{
							break;
						}
					}
					if (flag)
					{
						break;
					}
					int num3 = rectangle.X + 2;
					while (num3 <= rectangle.X + rectangle.Width - 2 && !(flag = WorldGen.PlaceTile(num3, num, 506, true, true, -1, 0)))
					{
						num3++;
					}
					if (flag)
					{
						break;
					}
				}
				if (!flag)
				{
					foreach (Rectangle rectangle2 in this.Rooms)
					{
						int num4 = rectangle2.Y - 1;
						for (int j = 0; j < 10; j++)
						{
							int num5 = this._random.Next(2, rectangle2.Width - 2) + rectangle2.X;
							WorldGen.PlaceTile(num5, num4, 506, true, true, -1, 0);
							if (flag = (this._tiles[num5, num4].active() && this._tiles[num5, num4].type == 506))
							{
								break;
							}
						}
						if (flag)
						{
							break;
						}
						int num6 = rectangle2.X + 2;
						while (num6 <= rectangle2.X + rectangle2.Width - 2 && !(flag = WorldGen.PlaceTile(num6, num4, 506, true, true, -1, 0)))
						{
							num6++;
						}
						if (flag)
						{
							break;
						}
					}
				}
				if (flag)
				{
					GenVars.extraBastStatueCount++;
				}
			}
		}

		// Token: 0x06004ABA RID: 19130 RVA: 0x006AFC50 File Offset: 0x006ADE50
		private void PlaceBiomeSpecificTool(HouseBuilderContext context)
		{
			if (this.Type == HouseType.Jungle && context.SharpenerCount < this._random.Next(2, 5))
			{
				bool flag = false;
				foreach (Rectangle rectangle in this.Rooms)
				{
					int num = rectangle.Height - 2 + rectangle.Y;
					for (int i = 0; i < 10; i++)
					{
						int num2 = this._random.Next(2, rectangle.Width - 2) + rectangle.X;
						WorldGen.PlaceTile(num2, num, 377, true, true, -1, 0);
						if (flag = (this._tiles[num2, num].active() && this._tiles[num2, num].type == 377))
						{
							break;
						}
					}
					if (flag)
					{
						break;
					}
					int num3 = rectangle.X + 2;
					while (num3 <= rectangle.X + rectangle.Width - 2 && !(flag = WorldGen.PlaceTile(num3, num, 377, true, true, -1, 0)))
					{
						num3++;
					}
					if (flag)
					{
						break;
					}
				}
				if (flag)
				{
					context.SharpenerCount++;
				}
			}
			if (this.Type == HouseType.Desert && context.ExtractinatorCount < this._random.Next(2, 5))
			{
				ushort num4 = 219;
				if (WorldGen.SecretSeed.errorWorld.Enabled)
				{
					num4 = 642;
				}
				bool flag2 = false;
				foreach (Rectangle rectangle2 in this.Rooms)
				{
					int num5 = rectangle2.Height - 2 + rectangle2.Y;
					for (int j = 0; j < 10; j++)
					{
						int num6 = this._random.Next(2, rectangle2.Width - 2) + rectangle2.X;
						WorldGen.PlaceTile(num6, num5, (int)num4, true, true, -1, 0);
						if (flag2 = (this._tiles[num6, num5].active() && this._tiles[num6, num5].type == num4))
						{
							break;
						}
					}
					if (flag2)
					{
						break;
					}
					int num7 = rectangle2.X + 2;
					while (num7 <= rectangle2.X + rectangle2.Width - 2 && !(flag2 = WorldGen.PlaceTile(num7, num5, (int)num4, true, true, -1, 0)))
					{
						num7++;
					}
					if (flag2)
					{
						break;
					}
				}
				if (flag2)
				{
					context.ExtractinatorCount++;
				}
			}
		}

		// Token: 0x0400731A RID: 29466
		private const int VERTICAL_EXIT_WIDTH = 3;

		// Token: 0x0400731B RID: 29467
		public static readonly HouseBuilder Invalid = new HouseBuilder();

		// Token: 0x0400731C RID: 29468
		public readonly HouseType Type;

		// Token: 0x0400731D RID: 29469
		public readonly bool IsValid;

		// Token: 0x0400732E RID: 29486
		protected ushort[] SkipTilesDuringWallAging = new ushort[]
		{
			245,
			246,
			240,
			241,
			242
		};
	}
}
