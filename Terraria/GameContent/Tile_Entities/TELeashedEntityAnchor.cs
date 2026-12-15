using System;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x0200089A RID: 2202
	public abstract class TELeashedEntityAnchor : TileEntity
	{
		// Token: 0x06004486 RID: 17542 RVA: 0x0064E920 File Offset: 0x0064CB20
		public override void NetPlaceEntityAttempt(int x, int y)
		{
			int number = TileEntity.Place(x, y, (int)this.type);
			NetMessage.SendData(86, -1, -1, null, number, (float)x, (float)y, 0f, 0, 0, 0);
		}

		// Token: 0x06004487 RID: 17543 RVA: 0x0064E952 File Offset: 0x0064CB52
		public override void OnRemoved()
		{
			this.DespawnLeashedEntity();
		}

		// Token: 0x06004488 RID: 17544 RVA: 0x0064E95C File Offset: 0x0064CB5C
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

		// Token: 0x06004489 RID: 17545 RVA: 0x0064E99F File Offset: 0x0064CB9F
		public override void OnWorldLoaded()
		{
			this.RespawnLeashedEntity();
		}

		// Token: 0x0600448A RID: 17546 RVA: 0x0064E9A7 File Offset: 0x0064CBA7
		protected void DespawnLeashedEntity()
		{
			if (this.leashedEntity != null)
			{
				this.leashedEntity.active = false;
			}
		}

		// Token: 0x0600448B RID: 17547 RVA: 0x0064E9BD File Offset: 0x0064CBBD
		protected void RespawnLeashedEntity()
		{
			this.DespawnLeashedEntity();
			this.leashedEntity = this.CreateLeashedEntity();
			LeashedEntity.AddNewEntity(this.leashedEntity, this.Position);
		}

		// Token: 0x0600448C RID: 17548
		public abstract LeashedEntity CreateLeashedEntity();

		// Token: 0x04006F5E RID: 28510
		private LeashedEntity leashedEntity;
	}
}
