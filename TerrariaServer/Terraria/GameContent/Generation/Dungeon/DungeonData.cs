using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.GameContent.Generation.Dungeon.Entrances;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.GameContent.Generation.Dungeon.Halls;
using Terraria.GameContent.Generation.Dungeon.Rooms;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000874 RID: 2164
	public class DungeonData
	{
		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x060043F5 RID: 17397 RVA: 0x0064C477 File Offset: 0x0064A677
		public DungeonGenVars genVars
		{
			get
			{
				return GenVars.dungeonGenVars[this.Iteration];
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x060043F6 RID: 17398 RVA: 0x0064C489 File Offset: 0x0064A689
		public double HallSizeScalar
		{
			get
			{
				return (this.hallStrengthScalar + this.hallStepScalar) / 2.0;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x060043F7 RID: 17399 RVA: 0x0064C4A2 File Offset: 0x0064A6A2
		public double RoomSizeScalar
		{
			get
			{
				return (this.roomStrengthScalar + this.roomStepScalar) / 2.0;
			}
		}

		// Token: 0x060043F8 RID: 17400 RVA: 0x0064C4BC File Offset: 0x0064A6BC
		public bool CanGenerateFeatureInArea(IDungeonFeature feature, int x, int y, int fluff)
		{
			DungeonBounds dungeonBounds = new DungeonBounds();
			dungeonBounds.SetBounds(x - fluff, y - fluff, x + fluff, y + fluff);
			dungeonBounds.CalculateHitbox();
			return this.CanGenerateFeatureInArea(feature, dungeonBounds);
		}

		// Token: 0x060043F9 RID: 17401 RVA: 0x0064C4F4 File Offset: 0x0064A6F4
		public bool CanGenerateFeatureInArea(IDungeonFeature feature, DungeonBounds bounds)
		{
			return bounds.HasHitbox() && this.CanGenerateFeatureInArea(feature, bounds.Hitbox);
		}

		// Token: 0x060043FA RID: 17402 RVA: 0x0064C510 File Offset: 0x0064A710
		public bool CanGenerateFeatureInArea(IDungeonFeature feature, Rectangle hitbox)
		{
			for (int i = hitbox.Left; i <= hitbox.Right; i++)
			{
				for (int j = hitbox.Top; j <= hitbox.Bottom; j++)
				{
					if (!this.CanGenerateFeatureAt(feature, i, j))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x060043FB RID: 17403 RVA: 0x0064C55C File Offset: 0x0064A75C
		public bool CanGenerateFeatureAt(IDungeonFeature feature, int x, int y)
		{
			if (!WorldGen.InWorld(x, y, 5))
			{
				return false;
			}
			if (Main.tile[x, y].wall == 350)
			{
				return false;
			}
			if (this.dungeonEntrance.Bounds.Contains(x, y) && !this.dungeonEntrance.CanGenerateFeatureAt(this, feature, x, y))
			{
				return false;
			}
			for (int i = 0; i < this.protectedDungeonBounds.Count; i++)
			{
				if (this.protectedDungeonBounds[i].Contains(x, y))
				{
					return false;
				}
			}
			for (int j = 0; j < this.dungeonFeatures.Count; j++)
			{
				IDungeonFeature dungeonFeature = this.dungeonFeatures[j];
				if (dungeonFeature is DungeonFeature)
				{
					DungeonFeature dungeonFeature2 = (DungeonFeature)dungeonFeature;
					if (dungeonFeature2.generated && dungeonFeature2.Bounds.Contains(x, y) && !dungeonFeature2.CanGenerateFeatureAt(this, feature, x, y))
					{
						return false;
					}
				}
			}
			for (int k = 0; k < this.dungeonRooms.Count; k++)
			{
				DungeonRoom dungeonRoom = this.dungeonRooms[k];
				if (dungeonRoom.generated && dungeonRoom.OuterBounds.Contains(x, y) && !dungeonRoom.CanGenerateFeatureAt(this, feature, x, y))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060043FC RID: 17404 RVA: 0x0064C68C File Offset: 0x0064A88C
		public bool IsAnyRoomInSpot(out DungeonRoom roomFound, int x, int y, DungeonRoomSearchSettings settings)
		{
			roomFound = null;
			for (int i = 0; i < this.dungeonRooms.Count; i++)
			{
				DungeonRoom dungeonRoom = this.dungeonRooms[i];
				if (DungeonUtils.RoomCanBeChosen(dungeonRoom, settings))
				{
					if (settings.UseOuterBounds)
					{
						if (!dungeonRoom.OuterBounds.ContainsWithFluff(x, y, settings.Fluff))
						{
							goto IL_5A;
						}
					}
					else if (!dungeonRoom.InnerBounds.ContainsWithFluff(x, y, settings.Fluff))
					{
						goto IL_5A;
					}
					roomFound = dungeonRoom;
					return true;
				}
				IL_5A:;
			}
			return false;
		}

		// Token: 0x060043FD RID: 17405 RVA: 0x0064C708 File Offset: 0x0064A908
		public bool IsAnyRoomInBounds(out DungeonRoom roomFound, DungeonBounds bounds, DungeonRoomSearchSettings settings)
		{
			roomFound = null;
			for (int i = 0; i < this.dungeonRooms.Count; i++)
			{
				DungeonRoom dungeonRoom = this.dungeonRooms[i];
				if (DungeonUtils.RoomCanBeChosen(dungeonRoom, settings))
				{
					if (settings.UseOuterBounds)
					{
						if (!dungeonRoom.OuterBounds.Intersects(bounds))
						{
							goto IL_48;
						}
					}
					else if (!dungeonRoom.InnerBounds.Intersects(bounds))
					{
						goto IL_48;
					}
					roomFound = dungeonRoom;
					return true;
				}
				IL_48:;
			}
			return false;
		}

		// Token: 0x04006F2A RID: 28458
		public DungeonType Type;

		// Token: 0x04006F2B RID: 28459
		public int Iteration;

		// Token: 0x04006F2C RID: 28460
		public DungeonEntrance dungeonEntrance;

		// Token: 0x04006F2D RID: 28461
		public List<DungeonRoom> dungeonRooms = new List<DungeonRoom>();

		// Token: 0x04006F2E RID: 28462
		public List<DungeonHall> dungeonHalls = new List<DungeonHall>();

		// Token: 0x04006F2F RID: 28463
		public List<IDungeonFeature> dungeonFeatures = new List<IDungeonFeature>();

		// Token: 0x04006F30 RID: 28464
		public List<DungeonDoorData> dungeonDoorData = new List<DungeonDoorData>();

		// Token: 0x04006F31 RID: 28465
		public List<DungeonPlatformData> dungeonPlatformData = new List<DungeonPlatformData>();

		// Token: 0x04006F32 RID: 28466
		public List<DungeonBounds> protectedDungeonBounds = new List<DungeonBounds>();

		// Token: 0x04006F33 RID: 28467
		public bool makeNextPitTrapFlooded;

		// Token: 0x04006F34 RID: 28468
		public bool useSkewedDungeonEntranceHalls;

		// Token: 0x04006F35 RID: 28469
		public bool createdDungeonEntranceOnSurface;

		// Token: 0x04006F36 RID: 28470
		public double dungeonEntranceStrengthX;

		// Token: 0x04006F37 RID: 28471
		public double dungeonEntranceStrengthY;

		// Token: 0x04006F38 RID: 28472
		public double dungeonEntranceStrengthX2;

		// Token: 0x04006F39 RID: 28473
		public double dungeonEntranceStrengthY2;

		// Token: 0x04006F3A RID: 28474
		public Vector2D lastDungeonHall = Vector2D.Zero;

		// Token: 0x04006F3B RID: 28475
		public DungeonBounds dungeonBounds = new DungeonBounds();

		// Token: 0x04006F3C RID: 28476
		public DungeonBounds[] outerProgressionBounds = new DungeonBounds[0];

		// Token: 0x04006F3D RID: 28477
		public int[] wallVariants = new int[3];

		// Token: 0x04006F3E RID: 28478
		public int chandelierItemType;

		// Token: 0x04006F3F RID: 28479
		public int platformItemType;

		// Token: 0x04006F40 RID: 28480
		public int doorItemType;

		// Token: 0x04006F41 RID: 28481
		public int[] lanternStyles = new int[3];

		// Token: 0x04006F42 RID: 28482
		public int[] shelfStyles = new int[3];

		// Token: 0x04006F43 RID: 28483
		public int[] bannerStyles = new int[6];

		// Token: 0x04006F44 RID: 28484
		public double globalFeatureScalar = 1.0;

		// Token: 0x04006F45 RID: 28485
		public double dungeonStepScalar = 1.0;

		// Token: 0x04006F46 RID: 28486
		public double hallStrengthScalar = 1.0;

		// Token: 0x04006F47 RID: 28487
		public double hallStepScalar = 1.0;

		// Token: 0x04006F48 RID: 28488
		public double hallInteriorToExteriorRatio = 0.5;

		// Token: 0x04006F49 RID: 28489
		public double hallSlantVariantScalar = 1.0;

		// Token: 0x04006F4A RID: 28490
		public double roomStrengthScalar = 1.0;

		// Token: 0x04006F4B RID: 28491
		public double roomStepScalar = 1.0;

		// Token: 0x04006F4C RID: 28492
		public double roomInteriorToExteriorRatio = 0.5;

		// Token: 0x04006F4D RID: 28493
		public double roomSlantVariantScalar = 1.0;
	}
}
