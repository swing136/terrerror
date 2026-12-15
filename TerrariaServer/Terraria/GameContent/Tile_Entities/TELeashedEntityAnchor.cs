using System;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020006DF RID: 1759
	public abstract class TELeashedEntityAnchor : TileEntity
	{
		// Token: 0x06003CE0 RID: 15584 RVA: 0x00623590 File Offset: 0x00621790
		public override void NetPlaceEntityAttempt(int x, int y)
		{
			int number = TileEntity.Place(x, y, (int)this.type);
			NetMessage.SendData(86, -1, -1, null, number, (float)x, (float)y, 0f, 0, 0, 0);
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x006235C2 File Offset: 0x006217C2
		public override void OnRemoved()
		{
			this.DespawnLeashedEntity();
		}

		// Token: 0x06003CE2 RID: 15586 RVA: 0x006235CC File Offset: 0x006217CC
		protected static int PlaceFromPlayerPlacementHook(int x, int y, int type)
		{
			if (Main.netMode == 1)
			{
				NetMessage.SendTileSquare(Main.myPlayer, x, y, TileChangeType.None);
				NetMessage.SendData(87, -1, -1, null, x, (float)y, (float)type, 0f, 0, 0, 0);
				return -1;
			}
			return TileEntity.Place(x, y, type);
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x0062360F File Offset: 0x0062180F
		public override void OnWorldLoaded()
		{
			this.RespawnLeashedEntity();
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x00623617 File Offset: 0x00621817
		protected void DespawnLeashedEntity()
		{
			if (this.leashedEntity != null)
			{
				this.leashedEntity.active = false;
			}
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x0062362D File Offset: 0x0062182D
		protected void RespawnLeashedEntity()
		{
			this.DespawnLeashedEntity();
			this.leashedEntity = this.CreateLeashedEntity();
			LeashedEntity.AddNewEntity(this.leashedEntity, this.Position);
		}

		// Token: 0x06003CE6 RID: 15590
		public abstract LeashedEntity CreateLeashedEntity();

		// Token: 0x04006B18 RID: 27416
		private LeashedEntity leashedEntity;
	}
}
