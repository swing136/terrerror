using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AEF RID: 2799
	public struct PlayerInteractionAnchor
	{
		// Token: 0x060050F4 RID: 20724 RVA: 0x006F80EA File Offset: 0x006F62EA
		public PlayerInteractionAnchor(int entityID, int x = -1, int y = -1)
		{
			this.interactEntityID = entityID;
			this.X = x;
			this.Y = y;
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x060050F5 RID: 20725 RVA: 0x006F8101 File Offset: 0x006F6301
		public bool InUse
		{
			get
			{
				return this.interactEntityID != -1;
			}
		}

		// Token: 0x060050F6 RID: 20726 RVA: 0x006F810F File Offset: 0x006F630F
		public void Clear()
		{
			this.interactEntityID = -1;
			this.X = -1;
			this.Y = -1;
		}

		// Token: 0x060050F7 RID: 20727 RVA: 0x006F80EA File Offset: 0x006F62EA
		public void Set(int entityID, int x, int y)
		{
			this.interactEntityID = entityID;
			this.X = x;
			this.Y = y;
		}

		// Token: 0x060050F8 RID: 20728 RVA: 0x006F8126 File Offset: 0x006F6326
		public bool IsInValidUseTileEntity()
		{
			return this.GetTileEntity() != null;
		}

		// Token: 0x060050F9 RID: 20729 RVA: 0x006F8134 File Offset: 0x006F6334
		public TileEntity GetTileEntity()
		{
			TileEntity result = null;
			if (this.InUse)
			{
				TileEntity.TryGet<TileEntity>(this.interactEntityID, out result);
			}
			return result;
		}

		// Token: 0x04007868 RID: 30824
		public int interactEntityID;

		// Token: 0x04007869 RID: 30825
		public int X;

		// Token: 0x0400786A RID: 30826
		public int Y;
	}
}
