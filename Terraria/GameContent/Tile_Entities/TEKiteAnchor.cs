using System;
using Terraria.DataStructures;
using Terraria.GameContent.LeashedEntities;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x0200089C RID: 2204
	public class TEKiteAnchor : TELeashedEntityAnchorWithItem
	{
		// Token: 0x06004496 RID: 17558 RVA: 0x0064EB3D File Offset: 0x0064CD3D
		public TEKiteAnchor()
		{
			this.type = TEKiteAnchor._myEntityID;
		}

		// Token: 0x06004497 RID: 17559 RVA: 0x0064EB50 File Offset: 0x0064CD50
		public override void RegisterTileEntityID(int assignedID)
		{
			this.type = (TEKiteAnchor._myEntityID = (byte)assignedID);
		}

		// Token: 0x06004498 RID: 17560 RVA: 0x0064EB60 File Offset: 0x0064CD60
		public override bool IsTileValidForEntity(int x, int y)
		{
			Tile tile = Main.tile[x, y];
			return tile.active() && tile.type == 723;
		}

		// Token: 0x06004499 RID: 17561 RVA: 0x0064EB91 File Offset: 0x0064CD91
		public override TileEntity GenerateInstance()
		{
			return new TEKiteAnchor();
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x0064EB98 File Offset: 0x0064CD98
		public static void Kill(int x, int y)
		{
			TileEntity.Kill(x, y, (int)TEKiteAnchor._myEntityID);
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x0064EBA6 File Offset: 0x0064CDA6
		public static int Hook_AfterPlacement(int x, int y, int type, int style, int direction, int alternate)
		{
			return TELeashedEntityAnchorWithItem.PlaceFromPlayerPlacementHook(x, y, (int)TEKiteAnchor._myEntityID);
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x0064EBB4 File Offset: 0x0064CDB4
		public override bool FitsItem(int itemType)
		{
			return ItemID.Sets.IsAKite[itemType];
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x0064EBBD File Offset: 0x0064CDBD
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

		// Token: 0x0600449E RID: 17566 RVA: 0x0064EBF4 File Offset: 0x0064CDF4
		public static void DebugPlace(int x, int y, int itemType)
		{
			int key = TileEntity.Place(x, y, (int)TEKiteAnchor._myEntityID);
			((TEKiteAnchor)TileEntity.ByID[key]).InsertItem(itemType);
			NetMessage.SendData(156, -1, -1, null, x, (float)y, (float)itemType, 0f, 0, 0, 0);
		}

		// Token: 0x04006F60 RID: 28512
		private static byte _myEntityID;
	}
}
