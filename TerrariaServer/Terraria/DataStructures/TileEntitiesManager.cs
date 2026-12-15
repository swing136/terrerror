using System;
using System.Collections.Generic;
using Terraria.GameContent.Tile_Entities;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF6 RID: 2806
	public class TileEntitiesManager
	{
		// Token: 0x06005116 RID: 20758 RVA: 0x006F67E0 File Offset: 0x006F49E0
		private int AssignNewID()
		{
			int nextEntityID = this._nextEntityID;
			this._nextEntityID = nextEntityID + 1;
			return nextEntityID;
		}

		// Token: 0x06005117 RID: 20759 RVA: 0x006F67FE File Offset: 0x006F49FE
		private bool InvalidEntityID(int id)
		{
			return id < 0 || id >= this._nextEntityID;
		}

		// Token: 0x06005118 RID: 20760 RVA: 0x006F6814 File Offset: 0x006F4A14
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

		// Token: 0x06005119 RID: 20761 RVA: 0x006F689C File Offset: 0x006F4A9C
		public void Register(TileEntity entity)
		{
			int num = this.AssignNewID();
			this._types[num] = entity;
			entity.RegisterTileEntityID(num);
		}

		// Token: 0x0600511A RID: 20762 RVA: 0x006F68C4 File Offset: 0x006F4AC4
		public bool CheckValidTile(int id, int x, int y)
		{
			return !this.InvalidEntityID(id) && this._types[id].IsTileValidForEntity(x, y);
		}

		// Token: 0x0600511B RID: 20763 RVA: 0x006F68E4 File Offset: 0x006F4AE4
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

		// Token: 0x0600511C RID: 20764 RVA: 0x006F6919 File Offset: 0x006F4B19
		public TileEntity GenerateInstance(int id)
		{
			if (this.InvalidEntityID(id))
			{
				return null;
			}
			return this._types[id].GenerateInstance();
		}

		// Token: 0x0400788A RID: 30858
		private int _nextEntityID;

		// Token: 0x0400788B RID: 30859
		private Dictionary<int, TileEntity> _types = new Dictionary<int, TileEntity>();
	}
}
