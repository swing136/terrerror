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
	// Token: 0x02000979 RID: 2425
	public class DungeonData
	{
		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060049FD RID: 18941 RVA: 0x0069AE43 File Offset: 0x00699043
		public DungeonGenVars genVars
		{
			get
			{
				return GenVars.dungeonGenVars[this.Iteration];
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060049FE RID: 18942 RVA: 0x0069AE55 File Offset: 0x00699055
		public double HallSizeScalar
		{
			get
			{
				return (this.hallStrengthScalar + this.hallStepScalar) / 2.0;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060049FF RID: 18943 RVA: 0x0069AE6E File Offset: 0x0069906E
		public double RoomSizeScalar
		{
			get
			{
				return (this.roomStrengthScalar + this.roomStepScalar) / 2.0;
			}
		}

		// Token: 0x06004A00 RID: 18944 RVA: 0x0069AE88 File Offset: 0x00699088
		public bool CanGenerateFeatureInArea(IDungeonFeature feature, int x, int y, int fluff)
		{
			DungeonBounds dungeonBounds = new DungeonBounds();
			dungeonBounds.SetBounds(x - fluff, y - fluff, x + fluff, y + fluff);
			dungeonBounds.CalculateHitbox();
			return this.CanGenerateFeatureInArea(feature, dungeonBounds);
		}

		// Token: 0x06004A01 RID: 18945 RVA: 0x0069AEC0 File Offset: 0x006990C0
		public bool CanGenerateFeatureInArea(IDungeonFeature feature, DungeonBounds bounds)
		{
			return bounds.HasHitbox() && this.CanGenerateFeatureInArea(feature, bounds.Hitbox);
		}

		// Token: 0x06004A02 RID: 18946 RVA: 0x0069AEDC File Offset: 0x006990DC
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

		// Token: 0x06004A03 RID: 18947 RVA: 0x0069AF28 File Offset: 0x00699128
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

		// Token: 0x06004A04 RID: 18948 RVA: 0x0069B058 File Offset: 0x00699258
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

		// Token: 0x06004A05 RID: 18949 RVA: 0x0069B0D4 File Offset: 0x006992D4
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

		// Token: 0x0400733F RID: 29503
		public DungeonType Type;

		// Token: 0x04007340 RID: 29504
		public int Iteration;

		// Token: 0x04007341 RID: 29505
		public DungeonEntrance dungeonEntrance;

		// Token: 0x04007342 RID: 29506
		public List<DungeonRoom> dungeonRooms = new List<DungeonRoom>();

		// Token: 0x04007343 RID: 29507
		public List<DungeonHall> dungeonHalls = new List<DungeonHall>();

		// Token: 0x04007344 RID: 29508
		public List<IDungeonFeature> dungeonFeatures = new List<IDungeonFeature>();

		// Token: 0x04007345 RID: 29509
		public List<DungeonDoorData> dungeonDoorData = new List<DungeonDoorData>();

		// Token: 0x04007346 RID: 29510
		public List<DungeonPlatformData> dungeonPlatformData = new List<DungeonPlatformData>();

		// Token: 0x04007347 RID: 29511
		public List<DungeonBounds> protectedDungeonBounds = new List<DungeonBounds>();

		// Token: 0x04007348 RID: 29512
		public bool makeNextPitTrapFlooded;

		// Token: 0x04007349 RID: 29513
		public bool useSkewedDungeonEntranceHalls;

		// Token: 0x0400734A RID: 29514
		public bool createdDungeonEntranceOnSurface;

		// Token: 0x0400734B RID: 29515
		public double dungeonEntranceStrengthX;

		// Token: 0x0400734C RID: 29516
		public double dungeonEntranceStrengthY;

		// Token: 0x0400734D RID: 29517
		public double dungeonEntranceStrengthX2;

		// Token: 0x0400734E RID: 29518
		public double dungeonEntranceStrengthY2;

		// Token: 0x0400734F RID: 29519
		public Vector2D lastDungeonHall = Vector2D.Zero;

		// Token: 0x04007350 RID: 29520
		public DungeonBounds dungeonBounds = new DungeonBounds();

		// Token: 0x04007351 RID: 29521
		public DungeonBounds[] outerProgressionBounds = new DungeonBounds[0];

		// Token: 0x04007352 RID: 29522
		public int[] wallVariants = new int[3];

		// Token: 0x04007353 RID: 29523
		public int chandelierItemType;

		// Token: 0x04007354 RID: 29524
		public int platformItemType;

		// Token: 0x04007355 RID: 29525
		public int doorItemType;

		// Token: 0x04007356 RID: 29526
		public int[] lanternStyles = new int[3];

		// Token: 0x04007357 RID: 29527
		public int[] shelfStyles = new int[3];

		// Token: 0x04007358 RID: 29528
		public int[] bannerStyles = new int[6];

		// Token: 0x04007359 RID: 29529
		public double globalFeatureScalar = 1.0;

		// Token: 0x0400735A RID: 29530
		public double dungeonStepScalar = 1.0;

		// Token: 0x0400735B RID: 29531
		public double hallStrengthScalar = 1.0;

		// Token: 0x0400735C RID: 29532
		public double hallStepScalar = 1.0;

		// Token: 0x0400735D RID: 29533
		public double hallInteriorToExteriorRatio = 0.5;

		// Token: 0x0400735E RID: 29534
		public double hallSlantVariantScalar = 1.0;

		// Token: 0x0400735F RID: 29535
		public double roomStrengthScalar = 1.0;

		// Token: 0x04007360 RID: 29536
		public double roomStepScalar = 1.0;

		// Token: 0x04007361 RID: 29537
		public double roomInteriorToExteriorRatio = 0.5;

		// Token: 0x04007362 RID: 29538
		public double roomSlantVariantScalar = 1.0;
	}
}
