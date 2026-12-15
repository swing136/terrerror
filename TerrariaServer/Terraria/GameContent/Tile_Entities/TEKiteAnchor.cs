using System;
using Terraria.DataStructures;
using Terraria.GameContent.LeashedEntities;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020006E1 RID: 1761
	public class TEKiteAnchor : TELeashedEntityAnchorWithItem
	{
		// Token: 0x06003CF0 RID: 15600 RVA: 0x006237AD File Offset: 0x006219AD
		public TEKiteAnchor()
		{
			this.type = TEKiteAnchor._myEntityID;
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x006237C0 File Offset: 0x006219C0
		public override void RegisterTileEntityID(int assignedID)
		{
			this.type = (TEKiteAnchor._myEntityID = (byte)assignedID);
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x006237D0 File Offset: 0x006219D0
		public override bool IsTileValidForEntity(int x, int y)
		{
			Tile tile = Main.tile[x, y];
			return tile.active() && tile.type == 723;
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x00623801 File Offset: 0x00621A01
		public override TileEntity GenerateInstance()
		{
			return new TEKiteAnchor();
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x00623808 File Offset: 0x00621A08
		public static void Kill(int x, int y)
		{
			TileEntity.Kill(x, y, (int)TEKiteAnchor._myEntityID);
		}

		// Token: 0x06003CF5 RID: 15605 RVA: 0x00623816 File Offset: 0x00621A16
		public static int Hook_AfterPlacement(int x, int y, int type, int style, int direction, int alternate)
		{
			return TELeashedEntityAnchorWithItem.PlaceFromPlayerPlacementHook(x, y, (int)TEKiteAnchor._myEntityID);
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x00623824 File Offset: 0x00621A24
		public override bool FitsItem(int itemType)
		{
			return ItemID.Sets.IsAKite[itemType];
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x0062382D File Offset: 0x00621A2D
		public override LeashedEntity CreateLeashedEntity()
		{
			if (this.itemType <= 0)
			{
				return null;
			}
			LeashedKite leashedKite = (LeashedKite)LeashedKite.Prototype.NewInstance();
			leashedKite.SetDefaults(ContentSamples.ItemsByType[this.itemType].shoot);
			return leashedKite;
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x00623864 File Offset: 0x00621A64
		public static void DebugPlace(int x, int y, int itemType)
		{
			int key = TileEntity.Place(x, y, (int)TEKiteAnchor._myEntityID);
			((TEKiteAnchor)TileEntity.ByID[key]).InsertItem(itemType);
			NetMessage.SendData(156, -1, -1, null, x, (float)y, (float)itemType, 0f, 0, 0, 0);
		}

		// Token: 0x04006B1A RID: 27418
		private static byte _myEntityID;
	}
}
