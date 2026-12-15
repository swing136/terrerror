using System;
using Terraria.DataStructures;
using Terraria.GameContent.LeashedEntities;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020006E2 RID: 1762
	public class TECritterAnchor : TELeashedEntityAnchorWithItem
	{
		// Token: 0x06003CF9 RID: 15609 RVA: 0x006238AE File Offset: 0x00621AAE
		public TECritterAnchor()
		{
			this.type = TECritterAnchor._myEntityID;
		}

		// Token: 0x06003CFA RID: 15610 RVA: 0x006238C1 File Offset: 0x00621AC1
		public override void RegisterTileEntityID(int assignedID)
		{
			this.type = (TECritterAnchor._myEntityID = (byte)assignedID);
		}

		// Token: 0x06003CFB RID: 15611 RVA: 0x006238D4 File Offset: 0x00621AD4
		public override bool IsTileValidForEntity(int x, int y)
		{
			Tile tile = Main.tile[x, y];
			return tile.active() && tile.type == 724;
		}

		// Token: 0x06003CFC RID: 15612 RVA: 0x00623905 File Offset: 0x00621B05
		public override TileEntity GenerateInstance()
		{
			return new TECritterAnchor();
		}

		// Token: 0x06003CFD RID: 15613 RVA: 0x0062390C File Offset: 0x00621B0C
		public static void Kill(int x, int y)
		{
			TileEntity.Kill(x, y, (int)TECritterAnchor._myEntityID);
		}

		// Token: 0x06003CFE RID: 15614 RVA: 0x0062391A File Offset: 0x00621B1A
		public static int Hook_AfterPlacement(int x, int y, int type, int style, int direction, int alternate)
		{
			return TELeashedEntityAnchorWithItem.PlaceFromPlayerPlacementHook(x, y, (int)TECritterAnchor._myEntityID);
		}

		// Token: 0x06003CFF RID: 15615 RVA: 0x00623928 File Offset: 0x00621B28
		public override bool FitsItem(int itemType)
		{
			return ContentSamples.ItemsByType[itemType].makeNPC > 0;
		}

		// Token: 0x06003D00 RID: 15616 RVA: 0x0062393D File Offset: 0x00621B3D
		public override LeashedEntity CreateLeashedEntity()
		{
			if (this.itemType <= 0)
			{
				return null;
			}
			LeashedCritter leashedCritter = (LeashedCritter)TECritterAnchor.GetLeashedCritterPrototype(this.itemType).NewInstance();
			leashedCritter.SetDefaults(this.itemType);
			return leashedCritter;
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x0062396C File Offset: 0x00621B6C
		static TECritterAnchor()
		{
			TECritterAnchor.SetPrototypeCollection(FlyerLeashedCritter.Prototype, new int[]
			{
				444,
				653,
				661
			});
			TECritterAnchor.SetPrototypeCollection(NormalButterflyLeashedCritter.Prototype, new int[]
			{
				356
			});
			TECritterAnchor.SetPrototypeCollection(EmpressButterflyLeashedCritter.Prototype, new int[]
			{
				661
			});
			TECritterAnchor.SetPrototypeCollection(HellButterflyLeashedCritter.Prototype, new int[]
			{
				653
			});
			TECritterAnchor.SetPrototypeCollection(FireflyLeashedCritter.Prototype, new int[]
			{
				355,
				358,
				654
			});
			TECritterAnchor.SetPrototypeCollection(ShimmerFlyLeashedCritter.Prototype, new int[]
			{
				677
			});
			TECritterAnchor.SetPrototypeCollection(DragonflyLeashedCritter.Prototype, new int[]
			{
				595,
				596,
				601,
				597,
				598,
				599,
				600
			});
			TECritterAnchor.SetPrototypeCollection(CrawlingFlyLeashedCritter.Prototype, new int[]
			{
				604,
				605,
				669
			});
			TECritterAnchor.SetPrototypeCollection(FairyLeashedCritter.Prototype, new int[]
			{
				585,
				584,
				583
			});
			TECritterAnchor.SetPrototypeCollection(AquaticWalkerLeashedCritter.Prototype, new int[]
			{
				361,
				445,
				148,
				149
			});
			TECritterAnchor.SetPrototypeCollection(CrawlerLeashedCritter.Prototype, new int[]
			{
				357,
				448,
				484,
				485,
				486,
				487,
				606
			});
			TECritterAnchor.SetPrototypeCollection(SnailLeashedCritter.Prototype, new int[]
			{
				359,
				360,
				655
			});
			TECritterAnchor.SetPrototypeCollection(TurtleLeashedCritter.Prototype, new int[]
			{
				616,
				617
			});
			TECritterAnchor.SetPrototypeCollection(RunnerLeashedCritter.Prototype, new int[]
			{
				300,
				447,
				610
			});
			TECritterAnchor.SetPrototypeCollection(BirdLeashedCritter.Prototype, new int[]
			{
				74,
				297,
				298,
				442,
				611,
				671,
				672,
				673,
				675,
				674
			});
			TECritterAnchor.SetPrototypeCollection(WaterfowlLeashedCritter.Prototype, new int[]
			{
				362,
				364,
				602,
				608
			});
			TECritterAnchor.SetPrototypeCollection(FishLeashedCritter.Prototype, new int[]
			{
				55,
				592,
				607,
				626,
				627,
				688
			});
			TECritterAnchor.SetPrototypeCollection(JumperLeashedCritter.Prototype, new int[]
			{
				377,
				446
			});
			TECritterAnchor.SetPrototypeCollection(WaterStriderLeashedCritter.Prototype, new int[]
			{
				612,
				613
			});
		}

		// Token: 0x06003D02 RID: 15618 RVA: 0x00623B98 File Offset: 0x00621D98
		public static void SetPrototypeCollection(LeashedCritter instance, params int[] targetIds)
		{
			foreach (int num in targetIds)
			{
				TECritterAnchor.CritterPrototypes[num] = instance;
			}
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x00623BC1 File Offset: 0x00621DC1
		public static LeashedCritter GetLeashedCritterPrototype(int itemType)
		{
			return TECritterAnchor.CritterPrototypes[(int)ContentSamples.ItemsByType[itemType].makeNPC];
		}

		// Token: 0x04006B1B RID: 27419
		private static byte _myEntityID;

		// Token: 0x04006B1C RID: 27420
		public static LeashedCritter[] CritterPrototypes = NPCID.Sets.Factory.CreateCustomSet<LeashedCritter>(WalkerLeashedCritter.Prototype, new object[0]);
	}
}
