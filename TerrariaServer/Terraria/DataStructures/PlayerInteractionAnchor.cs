using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF1 RID: 2801
	public struct PlayerInteractionAnchor
	{
		// Token: 0x060050F9 RID: 20729 RVA: 0x006F64BA File Offset: 0x006F46BA
		public PlayerInteractionAnchor(int entityID, int x = -1, int y = -1)
		{
			this.interactEntityID = entityID;
			this.X = x;
			this.Y = y;
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x060050FA RID: 20730 RVA: 0x006F64D1 File Offset: 0x006F46D1
		public bool InUse
		{
			get
			{
				return this.interactEntityID != -1;
			}
		}

		// Token: 0x060050FB RID: 20731 RVA: 0x006F64DF File Offset: 0x006F46DF
		public void Clear()
		{
			this.interactEntityID = -1;
			this.X = -1;
			this.Y = -1;
		}

		// Token: 0x060050FC RID: 20732 RVA: 0x006F64BA File Offset: 0x006F46BA
		public void Set(int entityID, int x, int y)
		{
			this.interactEntityID = entityID;
			this.X = x;
			this.Y = y;
		}

		// Token: 0x060050FD RID: 20733 RVA: 0x006F64F6 File Offset: 0x006F46F6
		public bool IsInValidUseTileEntity()
		{
			return this.GetTileEntity() != null;
		}

		// Token: 0x060050FE RID: 20734 RVA: 0x006F6504 File Offset: 0x006F4704
		public TileEntity GetTileEntity()
		{
			TileEntity result = null;
			if (this.InUse)
			{
				TileEntity.TryGet<TileEntity>(this.interactEntityID, out result);
			}
			return result;
		}

		// Token: 0x04007867 RID: 30823
		public int interactEntityID;

		// Token: 0x04007868 RID: 30824
		public int X;

		// Token: 0x04007869 RID: 30825
		public int Y;
	}
}
