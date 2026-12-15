using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Biomes.CaveHouse
{
	// Token: 0x02000A2F RID: 2607
	public class WoodHouseBuilder : HouseBuilder
	{
		// Token: 0x06004DAE RID: 19886 RVA: 0x006D0958 File Offset: 0x006CEB58
		public WoodHouseBuilder(IEnumerable<Rectangle> rooms) : base(HouseType.Wood, rooms)
		{
			base.TileType = 30;
			base.WallType = 27;
			base.BeamType = 124;
			base.PlatformStyle = 0;
			base.DoorStyle = 0;
			base.TableStyle = 0;
			base.WorkbenchStyle = 0;
			base.PianoStyle = 0;
			base.BookcaseStyle = 0;
			base.ChairStyle = 0;
			base.ChestStyle = 1;
			base.PotentiallyConvertToSeedHouse();
			base.PotentiallyConvertToRainbowBrick();
			base.PotentiallyConvertToRainbowMossBlock();
		}

		// Token: 0x06004DAF RID: 19887 RVA: 0x006D09D0 File Offset: 0x006CEBD0
		protected override void AgeRoom(Rectangle room)
		{
			for (int i = 0; i < room.Width * room.Height / 16; i++)
			{
				int x = WorldGen.genRand.Next(1, room.Width - 1) + room.X;
				int y = WorldGen.genRand.Next(1, room.Height - 1) + room.Y;
				WorldUtils.Gen(new Point(x, y), new Shapes.Rectangle(2, 2), Actions.Chain(new GenAction[]
				{
					new Modifiers.Dither(0.5),
					new Modifiers.Blotches(2, 2, 0.3),
					new Modifiers.IsEmpty(),
					new Actions.SetTile(51, true, true, true)
				}));
			}
			WorldUtils.Gen(new Point(room.X, room.Y), new Shapes.Rectangle(room.Width, room.Height), Actions.Chain(new GenAction[]
			{
				new Modifiers.Dither(0.85),
				new Modifiers.Blotches(2, 0.3),
				new Modifiers.OnlyWalls(new ushort[]
				{
					base.WallType
				}),
				new Modifiers.SkipTiles(this.SkipTilesDuringWallAging),
				((double)room.Y > Main.worldSurface) ? new Actions.ClearWall(true) : new Actions.PlaceWall(2, true)
			}));
			WorldUtils.Gen(new Point(room.X, room.Y), new Shapes.Rectangle(room.Width, room.Height), Actions.Chain(new GenAction[]
			{
				new Modifiers.Dither(0.95),
				new Modifiers.OnlyTiles(new ushort[]
				{
					30,
					321,
					158
				}),
				new Actions.ClearTile(true)
			}));
		}

		// Token: 0x06004DB0 RID: 19888 RVA: 0x006D0B8B File Offset: 0x006CED8B
		public override void Place(HouseBuilderContext context, StructureMap structures)
		{
			base.Place(context, structures);
			base.RainbowifyOnTenthAnniversaryWorlds();
		}
	}
}
