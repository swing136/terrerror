using System;
using System.IO;
using Terraria.DataStructures;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020006E0 RID: 1760
	public abstract class TELeashedEntityAnchorWithItem : TELeashedEntityAnchor
	{
		// Token: 0x06003CE8 RID: 15592 RVA: 0x0062365A File Offset: 0x0062185A
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			writer.Write((short)this.itemType);
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x00623669 File Offset: 0x00621869
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			this.itemType = (int)reader.ReadInt16();
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x00623678 File Offset: 0x00621878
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

		// Token: 0x06003CEB RID: 15595 RVA: 0x006236F3 File Offset: 0x006218F3
		public void InsertItem(int itemType)
		{
			this.itemType = itemType;
			base.RespawnLeashedEntity();
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x00623702 File Offset: 0x00621902
		public override void OnWorldLoaded()
		{
			if (!this.FitsItem(this.itemType))
			{
				this.itemType = 0;
			}
			base.OnWorldLoaded();
		}

		// Token: 0x06003CED RID: 15597
		public abstract bool FitsItem(int itemType);

		// Token: 0x06003CEE RID: 15598 RVA: 0x00623720 File Offset: 0x00621920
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

		// Token: 0x04006B19 RID: 27417
		protected int itemType;
	}
}
