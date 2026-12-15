using System;
using System.IO;
using Terraria.DataStructures;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x0200089B RID: 2203
	public abstract class TELeashedEntityAnchorWithItem : TELeashedEntityAnchor
	{
		// Token: 0x0600448E RID: 17550 RVA: 0x0064E9EA File Offset: 0x0064CBEA
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			writer.Write((short)this.itemType);
		}

		// Token: 0x0600448F RID: 17551 RVA: 0x0064E9F9 File Offset: 0x0064CBF9
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			this.itemType = (int)reader.ReadInt16();
		}

		// Token: 0x06004490 RID: 17552 RVA: 0x0064EA08 File Offset: 0x0064CC08
		public void DropItemForTileBreak()
		{
			if (this.itemType <= 0)
			{
				return;
			}
			if (Main.netMode != 1)
			{
				Item.NewItem(new EntitySource_TileBreak((int)this.Position.X, (int)this.Position.Y), (int)(this.Position.X * 16), (int)(this.Position.Y * 16), 16, 16, this.itemType, 1, false, 0, NewItemOwnership.None, null, null);
			}
			this.itemType = 0;
		}

		// Token: 0x06004491 RID: 17553 RVA: 0x0064EA83 File Offset: 0x0064CC83
		public void InsertItem(int itemType)
		{
			this.itemType = itemType;
			base.RespawnLeashedEntity();
		}

		// Token: 0x06004492 RID: 17554 RVA: 0x0064EA92 File Offset: 0x0064CC92
		public override void OnWorldLoaded()
		{
			if (!this.FitsItem(this.itemType))
			{
				this.itemType = 0;
			}
			base.OnWorldLoaded();
		}

		// Token: 0x06004493 RID: 17555
		public abstract bool FitsItem(int itemType);

		// Token: 0x06004494 RID: 17556 RVA: 0x0064EAB0 File Offset: 0x0064CCB0
		protected new static int PlaceFromPlayerPlacementHook(int x, int y, int type)
		{
			int num = TELeashedEntityAnchor.PlaceFromPlayerPlacementHook(x, y, type);
			Item heldItem = Main.LocalPlayer.HeldItem;
			int type2 = heldItem.type;
			if (!heldItem.consumable)
			{
				Item item = heldItem;
				int num2 = item.stack - 1;
				item.stack = num2;
				if (num2 <= 0)
				{
					heldItem.TurnToAir();
				}
			}
			if (Main.netMode == 1)
			{
				NetMessage.SendData(156, -1, -1, null, x, (float)y, (float)type2, 0f, 0, 0, 0);
			}
			else
			{
				((TELeashedEntityAnchorWithItem)TileEntity.ByID[num]).InsertItem(type2);
			}
			return num;
		}

		// Token: 0x04006F5F RID: 28511
		protected int itemType;
	}
}
