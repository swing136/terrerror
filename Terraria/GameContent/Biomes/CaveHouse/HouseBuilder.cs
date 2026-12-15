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
	// Token: 0x02000A27 RID: 2599
	public class HouseBuilder
	{
		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06004D63 RID: 19811 RVA: 0x006CDE9C File Offset: 0x006CC09C
		// (set) Token: 0x06004D64 RID: 19812 RVA: 0x006CDEA4 File Offset: 0x006CC0A4
		public double ChestChance { get; set; }

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06004D65 RID: 19813 RVA: 0x006CDEAD File Offset: 0x006CC0AD
		// (set) Token: 0x06004D66 RID: 19814 RVA: 0x006CDEB5 File Offset: 0x006CC0B5
		public ushort TileType { get; protected set; }

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06004D67 RID: 19815 RVA: 0x006CDEBE File Offset: 0x006CC0BE
		// (set) Token: 0x06004D68 RID: 19816 RVA: 0x006CDEC6 File Offset: 0x006CC0C6
		public ushort WallType { get; protected set; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06004D69 RID: 19817 RVA: 0x006CDECF File Offset: 0x006CC0CF
		// (set) Token: 0x06004D6A RID: 19818 RVA: 0x006CDED7 File Offset: 0x006CC0D7
		public ushort BeamType { get; protected set; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06004D6B RID: 19819 RVA: 0x006CDEE0 File Offset: 0x006CC0E0
		// (set) Token: 0x06004D6C RID: 19820 RVA: 0x006CDEE8 File Offset: 0x006CC0E8
		public byte BeamPaint { get; protected set; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06004D6D RID: 19821 RVA: 0x006CDEF1 File Offset: 0x006CC0F1
		// (set) Token: 0x06004D6E RID: 19822 RVA: 0x006CDEF9 File Offset: 0x006CC0F9
		public int PlatformStyle { get; protected set; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06004D6F RID: 19823 RVA: 0x006CDF02 File Offset: 0x006CC102
		// (set) Token: 0x06004D70 RID: 19824 RVA: 0x006CDF0A File Offset: 0x006CC10A
		public int DoorStyle { get; protected set; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06004D71 RID: 19825 RVA: 0x006CDF13 File Offset: 0x006CC113
		// (set) Token: 0x06004D72 RID: 19826 RVA: 0x006CDF1B File Offset: 0x006CC11B
		public int TableStyle { get; protected set; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06004D73 RID: 19827 RVA: 0x006CDF24 File Offset: 0x006CC124
		// (set) Token: 0x06004D74 RID: 19828 RVA: 0x006CDF2C File Offset: 0x006CC12C
		public bool UsesTables2 { get; protected set; }

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06004D75 RID: 19829 RVA: 0x006CDF35 File Offset: 0x006CC135
		// (set) Token: 0x06004D76 RID: 19830 RVA: 0x006CDF3D File Offset: 0x006CC13D
		public int WorkbenchStyle { get; protected set; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06004D77 RID: 19831 RVA: 0x006CDF46 File Offset: 0x006CC146
		// (set) Token: 0x06004D78 RID: 19832 RVA: 0x006CDF4E File Offset: 0x006CC14E
		public int PianoStyle { get; protected set; }

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06004D79 RID: 19833 RVA: 0x006CDF57 File Offset: 0x006CC157
		// (set) Token: 0x06004D7A RID: 19834 RVA: 0x006CDF5F File Offset: 0x006CC15F
		public int BookcaseStyle { get; protected set; }

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06004D7B RID: 19835 RVA: 0x006CDF68 File Offset: 0x006CC168
		// (set) Token: 0x06004D7C RID: 19836 RVA: 0x006CDF70 File Offset: 0x006CC170
		public int ChairStyle { get; protected set; }

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06004D7D RID: 19837 RVA: 0x006CDF79 File Offset: 0x006CC179
		// (set) Token: 0x06004D7E RID: 19838 RVA: 0x006CDF81 File Offset: 0x006CC181
		public int ChestStyle { get; protected set; }

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06004D7F RID: 19839 RVA: 0x006CDF8A File Offset: 0x006CC18A
		// (set) Token: 0x06004D80 RID: 19840 RVA: 0x006CDF92 File Offset: 0x006CC192
		public bool UsesContainers2 { get; protected set; }

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06004D81 RID: 19841 RVA: 0x006CDF9B File Offset: 0x006CC19B
		// (set) Token: 0x06004D82 RID: 19842 RVA: 0x006CDFA3 File Offset: 0x006CC1A3
		public ReadOnlyCollection<Rectangle> Rooms { get; private set; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06004D83 RID: 19843 RVA: 0x006CDFAC File Offset: 0x006CC1AC
		public Rectangle TopRoom
		{
			get
			{
				return this.Rooms.First<Rectangle>();
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06004D84 RID: 19844 RVA: 0x006CDFB9 File Offset: 0x006CC1B9
		public Rectangle BottomRoom
		{
			get
			{
				return this.Rooms.Last<Rectangle>();
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06004D85 RID: 19845 RVA: 0x0052746F File Offset: 0x0052566F
		private UnifiedRandom _random
		{
			get
			{
				return WorldGen.genRand;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06004D86 RID: 19846 RVA: 0x00527476 File Offset: 0x00525676
		private Tile[,] _tiles
		{
			get
			{
				return Main.tile;
			}
		}

		// Token: 0x06004D87 RID: 19847 RVA: 0x006CDFC6 File Offset: 0x006CC1C6
		private HouseBuilder()
		{
			this.IsValid = false;
		}

		// Token: 0x06004D88 RID: 19848 RVA: 0x006CDFEC File Offset: 0x006CC1EC
		protected HouseBuilder(HouseType type, IEnumerable<Rectangle> rooms)
		{
			this.Type = type;
			this.IsValid = true;
			List<Rectangle> list = rooms.ToList<Rectangle>();
			list.Sort((Rectangle lhs, Rectangle rhs) => lhs.Top.CompareTo(rhs.Top));
			this.Rooms = list.AsReadOnly();
		}

		// Token: 0x06004D89 RID: 19849 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void AgeRoom(Rectangle room)
		{
		}

		// Token: 0x06004D8A RID: 19850 RVA: 0x006CE05C File Offset: 0x006CC25C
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

		// Token: 0x06004D8B RID: 19851 RVA: 0x006CE0A8 File Offset: 0x006CC2A8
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

		// Token: 0x06004D8C RID: 19852 RVA: 0x006CE104 File Offset: 0x006CC304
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

		// Token: 0x06004D8D RID: 19853 RVA: 0x006CE19C File Offset: 0x006CC39C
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

		// Token: 0x06004D8E RID: 19854 RVA: 0x006CE8C0 File Offset: 0x006CCAC0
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

		// Token: 0x06004D8F RID: 19855 RVA: 0x006CE9DC File Offset: 0x006CCBDC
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

		// Token: 0x06004D90 RID: 19856 RVA: 0x006CEAA4 File Offset: 0x006CCCA4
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

		// Token: 0x06004D91 RID: 19857 RVA: 0x006CEB90 File Offset: 0x006CCD90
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

		// Token: 0x06004D92 RID: 19858 RVA: 0x006CEEE8 File Offset: 0x006CD0E8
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

		// Token: 0x06004D93 RID: 19859 RVA: 0x006CF040 File Offset: 0x006CD240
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

		// Token: 0x06004D94 RID: 19860 RVA: 0x006CF150 File Offset: 0x006CD350
		private void PlaceDoors()
		{
			foreach (Point point in this.CreateDoorList())
			{
				WorldUtils.Gen(point, new Shapes.Rectangle(1, 3), new Actions.ClearTile(true));
				WorldGen.PlaceTile(point.X, point.Y, 10, true, true, -1, this.DoorStyle);
			}
		}

		// Token: 0x06004D95 RID: 19861 RVA: 0x006CF1D0 File Offset: 0x006CD3D0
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

		// Token: 0x06004D96 RID: 19862 RVA: 0x006CF2A4 File Offset: 0x006CD4A4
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

		// Token: 0x06004D97 RID: 19863 RVA: 0x006CF328 File Offset: 0x006CD528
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

		// Token: 0x06004D98 RID: 19864 RVA: 0x006CF3CC File Offset: 0x006CD5CC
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

		// Token: 0x06004D99 RID: 19865 RVA: 0x006CF4D4 File Offset: 0x006CD6D4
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

		// Token: 0x06004D9A RID: 19866 RVA: 0x006CF6B8 File Offset: 0x006CD8B8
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

		// Token: 0x06004D9B RID: 19867 RVA: 0x006CF724 File Offset: 0x006CD924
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

		// Token: 0x06004D9C RID: 19868 RVA: 0x006CF790 File Offset: 0x006CD990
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

		// Token: 0x06004D9D RID: 19869 RVA: 0x006CFA74 File Offset: 0x006CDC74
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

		// Token: 0x06004D9E RID: 19870 RVA: 0x006CFCDC File Offset: 0x006CDEDC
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

		// Token: 0x040075A0 RID: 30112
		private const int VERTICAL_EXIT_WIDTH = 3;

		// Token: 0x040075A1 RID: 30113
		public static readonly HouseBuilder Invalid = new HouseBuilder();

		// Token: 0x040075A2 RID: 30114
		public readonly HouseType Type;

		// Token: 0x040075A3 RID: 30115
		public readonly bool IsValid;

		// Token: 0x040075B4 RID: 30132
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
