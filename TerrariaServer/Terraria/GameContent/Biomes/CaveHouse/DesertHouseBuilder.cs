using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Generation;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Biomes.CaveHouse
{
	// Token: 0x02000980 RID: 2432
	public class DesertHouseBuilder : HouseBuilder
	{
		// Token: 0x06004A7B RID: 19067 RVA: 0x006AD92C File Offset: 0x006ABB2C
		public DesertHouseBuilder(IEnumerable<Rectangle> rooms) : base(HouseType.Desert, rooms)
		{
			base.TileType = 396;
			base.WallType = 187;
			base.BeamType = 577;
			base.PlatformStyle = 42;
			base.DoorStyle = 43;
			base.TableStyle = 7;
			base.UsesTables2 = true;
			base.WorkbenchStyle = 39;
			base.PianoStyle = 38;
			base.BookcaseStyle = 39;
			base.ChairStyle = 43;
			base.ChestStyle = 10;
			base.UsesContainers2 = true;
			base.PotentiallyConvertToSeedHouse();
		}

		// Token: 0x06004A7C RID: 19068 RVA: 0x006AD9B8 File Offset: 0x006ABBB8
		protected override void AgeRoom(Rectangle room)
		{
			WorldUtils.Gen(new Point(room.X, room.Y), new Shapes.Rectangle(room.Width, room.Height), Actions.Chain(new GenAction[]
			{
				new Modifiers.Dither(0.8),
				new Modifiers.Blotches(2, 0.2),
				new Modifiers.OnlyTiles(new ushort[]
				{
					base.TileType
				}),
				new Actions.SetTileKeepWall(396, true, true),
				new Modifiers.Dither(0.5),
				new Actions.SetTileKeepWall(397, true, true)
			}));
			WorldUtils.Gen(new Point(room.X + 1, room.Y), new Shapes.Rectangle(room.Width - 2, 1), Actions.Chain(new GenAction[]
			{
				new Modifiers.Dither(0.5),
				new Modifiers.OnlyTiles(new ushort[]
				{
					397,
					396
				}),
				new Modifiers.Offset(0, 1),
				new ActionStalagtite()
			}));
			WorldUtils.Gen(new Point(room.X + 1, room.Y + room.Height - 1), new Shapes.Rectangle(room.Width - 2, 1), Actions.Chain(new GenAction[]
			{
				new Modifiers.Dither(0.5),
				new Modifiers.OnlyTiles(new ushort[]
				{
					397,
					396
				}),
				new Modifiers.Offset(0, 1),
				new ActionStalagtite()
			}));
			WorldUtils.Gen(new Point(room.X, room.Y), new Shapes.Rectangle(room.Width, room.Height), Actions.Chain(new GenAction[]
			{
				new Modifiers.Dither(0.8),
				new Modifiers.Blotches(2, 0.3),
				new Modifiers.OnlyWalls(new ushort[]
				{
					base.WallType
				}),
				new Actions.PlaceWall(216, true)
			}));
		}
	}
}
