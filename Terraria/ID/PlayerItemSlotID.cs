using System;

namespace Terraria.ID
{
	// Token: 0x020003D4 RID: 980
	public static class PlayerItemSlotID
	{
		// Token: 0x06002A6A RID: 10858 RVA: 0x005710FC File Offset: 0x0056F2FC
		static PlayerItemSlotID()
		{
			PlayerItemSlotID.Inventory0 = PlayerItemSlotID.AllocateSlots(58, true);
			PlayerItemSlotID.InventoryMouseItem = PlayerItemSlotID.AllocateSlots(1, true);
			PlayerItemSlotID.Armor0 = PlayerItemSlotID.AllocateSlots(20, true);
			PlayerItemSlotID.Dye0 = PlayerItemSlotID.AllocateSlots(10, true);
			PlayerItemSlotID.Misc0 = PlayerItemSlotID.AllocateSlots(5, true);
			PlayerItemSlotID.MiscDye0 = PlayerItemSlotID.AllocateSlots(5, true);
			PlayerItemSlotID.Bank1_0 = PlayerItemSlotID.AllocateSlots(200, false);
			PlayerItemSlotID.Bank2_0 = PlayerItemSlotID.AllocateSlots(200, false);
			PlayerItemSlotID.TrashItem = PlayerItemSlotID.AllocateSlots(1, false);
			PlayerItemSlotID.Bank3_0 = PlayerItemSlotID.AllocateSlots(200, false);
			PlayerItemSlotID.Bank4_0 = PlayerItemSlotID.AllocateSlots(200, true);
			PlayerItemSlotID.Loadout1_Armor_0 = PlayerItemSlotID.AllocateSlots(20, true);
			PlayerItemSlotID.Loadout1_Dye_0 = PlayerItemSlotID.AllocateSlots(10, true);
			PlayerItemSlotID.Loadout2_Armor_0 = PlayerItemSlotID.AllocateSlots(20, true);
			PlayerItemSlotID.Loadout2_Dye_0 = PlayerItemSlotID.AllocateSlots(10, true);
			PlayerItemSlotID.Loadout3_Armor_0 = PlayerItemSlotID.AllocateSlots(20, true);
			PlayerItemSlotID.Loadout3_Dye_0 = PlayerItemSlotID.AllocateSlots(10, true);
			PlayerItemSlotID.Count = PlayerItemSlotID._nextSlotId;
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x00571204 File Offset: 0x0056F404
		private static int AllocateSlots(int amount, bool canNetRelay)
		{
			int nextSlotId = PlayerItemSlotID._nextSlotId;
			PlayerItemSlotID._nextSlotId += amount;
			int num = PlayerItemSlotID.CanRelay.Length;
			Array.Resize<bool>(ref PlayerItemSlotID.CanRelay, num + amount);
			for (int i = num; i < PlayerItemSlotID._nextSlotId; i++)
			{
				PlayerItemSlotID.CanRelay[i] = canNetRelay;
			}
			return nextSlotId;
		}

		// Token: 0x040023B4 RID: 9140
		public static readonly int Inventory0;

		// Token: 0x040023B5 RID: 9141
		public static readonly int InventoryMouseItem;

		// Token: 0x040023B6 RID: 9142
		public static readonly int Armor0;

		// Token: 0x040023B7 RID: 9143
		public static readonly int Dye0;

		// Token: 0x040023B8 RID: 9144
		public static readonly int Misc0;

		// Token: 0x040023B9 RID: 9145
		public static readonly int MiscDye0;

		// Token: 0x040023BA RID: 9146
		public static readonly int Bank1_0;

		// Token: 0x040023BB RID: 9147
		public static readonly int Bank2_0;

		// Token: 0x040023BC RID: 9148
		public static readonly int TrashItem;

		// Token: 0x040023BD RID: 9149
		public static readonly int Bank3_0;

		// Token: 0x040023BE RID: 9150
		public static readonly int Bank4_0;

		// Token: 0x040023BF RID: 9151
		public static readonly int Loadout1_Armor_0;

		// Token: 0x040023C0 RID: 9152
		public static readonly int Loadout1_Dye_0;

		// Token: 0x040023C1 RID: 9153
		public static readonly int Loadout2_Armor_0;

		// Token: 0x040023C2 RID: 9154
		public static readonly int Loadout2_Dye_0;

		// Token: 0x040023C3 RID: 9155
		public static readonly int Loadout3_Armor_0;

		// Token: 0x040023C4 RID: 9156
		public static readonly int Loadout3_Dye_0;

		// Token: 0x040023C5 RID: 9157
		public static readonly int Count;

		// Token: 0x040023C6 RID: 9158
		public static bool[] CanRelay = new bool[0];

		// Token: 0x040023C7 RID: 9159
		private static int _nextSlotId;

		// Token: 0x020003D5 RID: 981
		public struct SlotReference
		{
			// Token: 0x06002A6C RID: 10860 RVA: 0x00571251 File Offset: 0x0056F451
			public SlotReference(Player player, int slot)
			{
				this.Player = player;
				this.SlotId = slot;
			}

			// Token: 0x1700039D RID: 925
			// (get) Token: 0x06002A6D RID: 10861 RVA: 0x00571264 File Offset: 0x0056F464
			// (set) Token: 0x06002A6E RID: 10862 RVA: 0x005712B4 File Offset: 0x0056F4B4
			public Item Item
			{
				get
				{
					if (this.SlotId == PlayerItemSlotID.TrashItem)
					{
						return this.Player.trashItem;
					}
					Item[] array;
					int num;
					if (!this.TryGetArraySlot(out array, out num))
					{
						throw new IndexOutOfRangeException("SlotId: " + this.SlotId);
					}
					return array[num];
				}
				set
				{
					if (this.SlotId == PlayerItemSlotID.TrashItem)
					{
						this.Player.trashItem = value;
						return;
					}
					Item[] array;
					int num;
					if (!this.TryGetArraySlot(out array, out num))
					{
						throw new IndexOutOfRangeException("SlotId: " + this.SlotId);
					}
					array[num] = value;
				}
			}

			// Token: 0x06002A6F RID: 10863 RVA: 0x00571308 File Offset: 0x0056F508
			private bool TryGetArraySlot(out Item[] arr, out int slot)
			{
				if (this.SlotId >= PlayerItemSlotID.Loadout3_Dye_0)
				{
					slot = this.SlotId - PlayerItemSlotID.Loadout3_Dye_0;
					arr = this.Player.Loadouts[2].Dye;
				}
				else if (this.SlotId >= PlayerItemSlotID.Loadout3_Armor_0)
				{
					slot = this.SlotId - PlayerItemSlotID.Loadout3_Armor_0;
					arr = this.Player.Loadouts[2].Armor;
				}
				else if (this.SlotId >= PlayerItemSlotID.Loadout2_Dye_0)
				{
					slot = this.SlotId - PlayerItemSlotID.Loadout2_Dye_0;
					arr = this.Player.Loadouts[1].Dye;
				}
				else if (this.SlotId >= PlayerItemSlotID.Loadout2_Armor_0)
				{
					slot = this.SlotId - PlayerItemSlotID.Loadout2_Armor_0;
					arr = this.Player.Loadouts[1].Armor;
				}
				else if (this.SlotId >= PlayerItemSlotID.Loadout1_Dye_0)
				{
					slot = this.SlotId - PlayerItemSlotID.Loadout1_Dye_0;
					arr = this.Player.Loadouts[0].Dye;
				}
				else if (this.SlotId >= PlayerItemSlotID.Loadout1_Armor_0)
				{
					slot = this.SlotId - PlayerItemSlotID.Loadout1_Armor_0;
					arr = this.Player.Loadouts[0].Armor;
				}
				else if (this.SlotId >= PlayerItemSlotID.Bank4_0)
				{
					slot = this.SlotId - PlayerItemSlotID.Bank4_0;
					arr = this.Player.bank4.item;
				}
				else if (this.SlotId >= PlayerItemSlotID.Bank3_0)
				{
					slot = this.SlotId - PlayerItemSlotID.Bank3_0;
					arr = this.Player.bank3.item;
				}
				else
				{
					if (this.SlotId >= PlayerItemSlotID.TrashItem)
					{
						slot = 0;
						arr = null;
						return false;
					}
					if (this.SlotId >= PlayerItemSlotID.Bank2_0)
					{
						slot = this.SlotId - PlayerItemSlotID.Bank2_0;
						arr = this.Player.bank2.item;
					}
					else if (this.SlotId >= PlayerItemSlotID.Bank1_0)
					{
						slot = this.SlotId - PlayerItemSlotID.Bank1_0;
						arr = this.Player.bank.item;
					}
					else if (this.SlotId >= PlayerItemSlotID.MiscDye0)
					{
						slot = this.SlotId - PlayerItemSlotID.MiscDye0;
						arr = this.Player.miscDyes;
					}
					else if (this.SlotId >= PlayerItemSlotID.Misc0)
					{
						slot = this.SlotId - PlayerItemSlotID.Misc0;
						arr = this.Player.miscEquips;
					}
					else if (this.SlotId >= PlayerItemSlotID.Dye0)
					{
						slot = this.SlotId - PlayerItemSlotID.Dye0;
						arr = this.Player.dye;
					}
					else if (this.SlotId >= PlayerItemSlotID.Armor0)
					{
						slot = this.SlotId - PlayerItemSlotID.Armor0;
						arr = this.Player.armor;
					}
					else
					{
						slot = this.SlotId - PlayerItemSlotID.Inventory0;
						arr = this.Player.inventory;
					}
				}
				return true;
			}

			// Token: 0x040023C8 RID: 9160
			public readonly Player Player;

			// Token: 0x040023C9 RID: 9161
			public readonly int SlotId;
		}
	}
}
