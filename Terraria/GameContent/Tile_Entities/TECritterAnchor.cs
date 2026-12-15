using System;
using Terraria.DataStructures;
using Terraria.GameContent.LeashedEntities;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x0200089D RID: 2205
	public class TECritterAnchor : TELeashedEntityAnchorWithItem
	{
		// Token: 0x0600449F RID: 17567 RVA: 0x0064EC3E File Offset: 0x0064CE3E
		public TECritterAnchor()
		{
			this.type = TECritterAnchor._myEntityID;
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x0064EC51 File Offset: 0x0064CE51
		public override void RegisterTileEntityID(int assignedID)
		{
			this.type = (TECritterAnchor._myEntityID = (byte)assignedID);
		}

		// Token: 0x060044A1 RID: 17569 RVA: 0x0064EC64 File Offset: 0x0064CE64
		public override bool IsTileValidForEntity(int x, int y)
		{
			Tile tile = Main.tile[x, y];
			return tile.active() && tile.type == 724;
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x0064EC95 File Offset: 0x0064CE95
		public override TileEntity GenerateInstance()
		{
			return new TECritterAnchor();
		}

		// Token: 0x060044A3 RID: 17571 RVA: 0x0064EC9C File Offset: 0x0064CE9C
		public static void Kill(int x, int y)
		{
			TileEntity.Kill(x, y, (int)TECritterAnchor._myEntityID);
		}

		// Token: 0x060044A4 RID: 17572 RVA: 0x0064ECAA File Offset: 0x0064CEAA
		public static int Hook_AfterPlacement(int x, int y, int type, int style, int direction, int alternate)
		{
			return TELeashedEntityAnchorWithItem.PlaceFromPlayerPlacementHook(x, y, (int)TECritterAnchor._myEntityID);
		}

		// Token: 0x060044A5 RID: 17573 RVA: 0x0064ECB8 File Offset: 0x0064CEB8
		public override bool FitsItem(int itemType)
		{
			return ContentSamples.ItemsByType[itemType].makeNPC > 0;
		}

		// Token: 0x060044A6 RID: 17574 RVA: 0x0064ECCD File Offset: 0x0064CECD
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

		// Token: 0x060044A7 RID: 17575 RVA: 0x0064ECFC File Offset: 0x0064CEFC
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

		// Token: 0x060044A8 RID: 17576 RVA: 0x0064EF28 File Offset: 0x0064D128
		public static void SetPrototypeCollection(LeashedCritter instance, params int[] targetIds)
		{
			foreach (int num in targetIds)
			{
				TECritterAnchor.CritterPrototypes[num] = instance;
			}
		}

		// Token: 0x060044A9 RID: 17577 RVA: 0x0064EF51 File Offset: 0x0064D151
		public static LeashedCritter GetLeashedCritterPrototype(int itemType)
		{
			return TECritterAnchor.CritterPrototypes[(int)ContentSamples.ItemsByType[itemType].makeNPC];
		}

		// Token: 0x04006F61 RID: 28513
		private static byte _myEntityID;

		// Token: 0x04006F62 RID: 28514
		public static LeashedCritter[] CritterPrototypes = NPCID.Sets.Factory.CreateCustomSet<LeashedCritter>(WalkerLeashedCritter.Prototype, new object[0]);
	}
}
