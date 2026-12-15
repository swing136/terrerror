using System;

namespace Terraria.ID
{
	// Token: 0x020003C6 RID: 966
	public static class PlayerItemSlotID
	{
		// Token: 0x06002906 RID: 10502 RVA: 0x0056544C File Offset: 0x0056364C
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

		// Token: 0x06002907 RID: 10503 RVA: 0x00565554 File Offset: 0x00563754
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

		// Token: 0x040022A5 RID: 8869
		public static readonly int Inventory0;

		// Token: 0x040022A6 RID: 8870
		public static readonly int InventoryMouseItem;

		// Token: 0x040022A7 RID: 8871
		public static readonly int Armor0;

		// Token: 0x040022A8 RID: 8872
		public static readonly int Dye0;

		// Token: 0x040022A9 RID: 8873
		public static readonly int Misc0;

		// Token: 0x040022AA RID: 8874
		public static readonly int MiscDye0;

		// Token: 0x040022AB RID: 8875
		public static readonly int Bank1_0;

		// Token: 0x040022AC RID: 8876
		public static readonly int Bank2_0;

		// Token: 0x040022AD RID: 8877
		public static readonly int TrashItem;

		// Token: 0x040022AE RID: 8878
		public static readonly int Bank3_0;

		// Token: 0x040022AF RID: 8879
		public static readonly int Bank4_0;

		// Token: 0x040022B0 RID: 8880
		public static readonly int Loadout1_Armor_0;

		// Token: 0x040022B1 RID: 8881
		public static readonly int Loadout1_Dye_0;

		// Token: 0x040022B2 RID: 8882
		public static readonly int Loadout2_Armor_0;

		// Token: 0x040022B3 RID: 8883
		public static readonly int Loadout2_Dye_0;

		// Token: 0x040022B4 RID: 8884
		public static readonly int Loadout3_Armor_0;

		// Token: 0x040022B5 RID: 8885
		public static readonly int Loadout3_Dye_0;

		// Token: 0x040022B6 RID: 8886
		public static readonly int Count;

		// Token: 0x040022B7 RID: 8887
		public static bool[] CanRelay = new bool[0];

		// Token: 0x040022B8 RID: 8888
		private static int _nextSlotId;

		// Token: 0x020003C7 RID: 967
		public struct SlotReference
		{
			// Token: 0x06002908 RID: 10504 RVA: 0x005655A1 File Offset: 0x005637A1
			public SlotReference(Player player, int slot)
			{
				this.Player = player;
				this.SlotId = slot;
			}

			// Token: 0x1700033E RID: 830
			// (get) Token: 0x06002909 RID: 10505 RVA: 0x005655B4 File Offset: 0x005637B4
			// (set) Token: 0x0600290A RID: 10506 RVA: 0x00565604 File Offset: 0x00563804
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

			// Token: 0x0600290B RID: 10507 RVA: 0x00565658 File Offset: 0x00563858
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

			// Token: 0x040022B9 RID: 8889
			public readonly Player Player;

			// Token: 0x040022BA RID: 8890
			public readonly int SlotId;
		}
	}
}
