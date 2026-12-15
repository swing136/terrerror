using System;
using System.Collections.Generic;
using Terraria.GameContent.Tile_Entities;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF4 RID: 2804
	public class TileEntitiesManager
	{
		// Token: 0x06005107 RID: 20743 RVA: 0x006F82DC File Offset: 0x006F64DC
		private int AssignNewID()
		{
			int nextEntityID = this._nextEntityID;
			this._nextEntityID = nextEntityID + 1;
			return nextEntityID;
		}

		// Token: 0x06005108 RID: 20744 RVA: 0x006F82FA File Offset: 0x006F64FA
		private bool InvalidEntityID(int id)
		{
			return id < 0 || id >= this._nextEntityID;
		}

		// Token: 0x06005109 RID: 20745 RVA: 0x006F8310 File Offset: 0x006F6510
		public void RegisterAll()
		{
			this.Register(new TETrainingDummy());
			this.Register(new TEItemFrame());
			this.Register(new TELogicSensor());
			this.Register(new TEDisplayDoll());
			this.Register(new TEWeaponsRack());
			this.Register(new TEHatRack());
			this.Register(new TEFoodPlatter());
			this.Register(new TETeleportationPylon());
			this.Register(new TEDeadCellsDisplayJar());
			this.Register(new TEKiteAnchor());
			this.Register(new TECritterAnchor());
		}

		// Token: 0x0600510A RID: 20746 RVA: 0x006F8398 File Offset: 0x006F6598
		public void Register(TileEntity entity)
		{
			int num = this.AssignNewID();
			this._types[num] = entity;
			entity.RegisterTileEntityID(num);
		}

		// Token: 0x0600510B RID: 20747 RVA: 0x006F83C0 File Offset: 0x006F65C0
		public bool CheckValidTile(int id, int x, int y)
		{
			return !this.InvalidEntityID(id) && this._types[id].IsTileValidForEntity(x, y);
		}

		// Token: 0x0600510C RID: 20748 RVA: 0x006F83E0 File Offset: 0x006F65E0
		public void NetPlaceEntity(int id, int x, int y)
		{
			if (this.InvalidEntityID(id))
			{
				return;
			}
			if (!this._types[id].IsTileValidForEntity(x, y))
			{
				return;
			}
			this._types[id].NetPlaceEntityAttempt(x, y);
		}

		// Token: 0x0600510D RID: 20749 RVA: 0x006F8415 File Offset: 0x006F6615
		public TileEntity GenerateInstance(int id)
		{
			if (this.InvalidEntityID(id))
			{
				return null;
			}
			return this._types[id].GenerateInstance();
		}

		// Token: 0x0400788E RID: 30862
		private int _nextEntityID;

		// Token: 0x0400788F RID: 30863
		private Dictionary<int, TileEntity> _types = new Dictionary<int, TileEntity>();
	}
}
