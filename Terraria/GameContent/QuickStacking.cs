using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.Testing;
using Terraria.UI;

namespace Terraria.GameContent
{
	// Token: 0x0200052C RID: 1324
	public class QuickStacking
	{
		// Token: 0x06003005 RID: 12293 RVA: 0x005B8CA4 File Offset: 0x005B6EA4
		private static void AddToListyArray<T>(ref T[] arr, ref int count, T elem)
		{
			if (count == arr.Length)
			{
				Array.Resize<T>(ref arr, arr.Length * 2);
			}
			T[] array = arr;
			int num = count;
			count = num + 1;
			array[num] = elem;
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x005B8CD6 File Offset: 0x005B6ED6
		private static int GetCategory(int type)
		{
			return ItemSorting.GetSortingLayerIndex(type);
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x005B8CDE File Offset: 0x005B6EDE
		public static void QuickStackToNearbyInventories(Player player, bool smartStack = false)
		{
			QuickStacking.QuickStackToNearbyBanks(player);
			QuickStacking.QuickStackToNearbyChests(player, smartStack);
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x005B8CF0 File Offset: 0x005B6EF0
		private static void QuickStackToNearbyBanks(Player player)
		{
			List<PositionedChest> banksInRangeOf = NearbyChests.GetBanksInRangeOf(player, 0f);
			foreach (PositionedChest positionedChest in banksInRangeOf)
			{
				long coinsMoved = ChestUI.MoveCoins(player.inventory, positionedChest.chest);
				Chest.VisualizeChestTransfer_CoinsBatch(player.Center, positionedChest.position, coinsMoved, Chest.ItemTransferVisualizationSettings.PlayerToChest);
			}
			QuickStacking.SourceInventory sourceInventory = QuickStacking.PackQuickStackableItems(player, false);
			List<int> source;
			QuickStacking.Transfer(sourceInventory, banksInRangeOf, out source, false);
			Invariant.Assert(!source.Any<int>(), "blockedChests");
			QuickStacking.RestoreToPlayer(player, sourceInventory);
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x005B8DA0 File Offset: 0x005B6FA0
		public static void QuickStackToNearbyChests(Player player, bool smartStack = false)
		{
			QuickStacking.QuickStackToNearbyChests(player, QuickStacking.PackQuickStackableItems(player, true), smartStack);
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x005B8DB0 File Offset: 0x005B6FB0
		internal static void QuickStackToNearbyChests(Player player, QuickStacking.SourceInventory inventory, bool smartStack)
		{
			if (Main.netMode == 1)
			{
				QuickStacking.SendQuickStackToNearbyChests(player, inventory, smartStack);
				return;
			}
			List<PositionedChest> chestsInRangeOf = NearbyChests.GetChestsInRangeOf(player.position, 0f);
			List<int> chests;
			QuickStacking.Transfer(inventory, chestsInRangeOf, out chests, smartStack);
			QuickStacking.IndicateBlockedChests(player, chests);
			QuickStacking.RestoreToPlayer(player, inventory);
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x005B8DF8 File Offset: 0x005B6FF8
		internal static void IndicateBlockedChests(Player player, List<int> chests)
		{
			if (!chests.Any<int>())
			{
				return;
			}
			if (Main.netMode == 2)
			{
				Invariant.Assert(chests == QuickStacking._blockedChests, "chests == _blockedChests");
				NetMessage.SendData(85, player.whoAmI, -1, null, player.whoAmI, 0f, 0f, 0f, 0, 0, 0);
				return;
			}
			Invariant.Assert(player == Main.LocalPlayer, "IndicateBlockedChests for remote client");
			foreach (int chestIndex in chests)
			{
				Chest.IndicateBlockedChest(chestIndex);
			}
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x005B8EA0 File Offset: 0x005B70A0
		private static void SendQuickStackToNearbyChests(Player player, QuickStacking.SourceInventory inventory, bool smartStack)
		{
			QuickStacking.netInv = inventory;
			for (int i = 0; i < inventory.numItems; i++)
			{
				int slotId = inventory.slots[i].SlotId;
				player.LockNetSlot(slotId);
				NetMessage.SendData(5, -1, -1, null, player.whoAmI, (float)slotId, 0f, 0f, 0, 0, 0);
			}
			NetMessage.SendData(85, -1, -1, null, smartStack ? 1 : 0, 0f, 0f, 0f, 0, 0, 0);
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x005B8F20 File Offset: 0x005B7120
		internal static void WriteNetInventorySlots(BinaryWriter writer)
		{
			writer.Write(QuickStacking.netInv.numItems);
			for (int i = 0; i < QuickStacking.netInv.numItems; i++)
			{
				writer.Write((short)QuickStacking.netInv.slots[i].SlotId);
			}
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x005B8F70 File Offset: 0x005B7170
		internal static QuickStacking.SourceInventory ReadNetInventory(Player player, BinaryReader reader)
		{
			QuickStacking.SourceInventory scratchInventory = QuickStacking.GetScratchInventory(player);
			Array.Clear(scratchInventory.transferBlocked, 0, scratchInventory.transferBlocked.Length);
			scratchInventory.numItems = reader.ReadInt32();
			for (int i = 0; i < scratchInventory.numItems; i++)
			{
				PlayerItemSlotID.SlotReference slotReference = new PlayerItemSlotID.SlotReference(player, (int)reader.ReadInt16());
				scratchInventory.slots[i] = slotReference;
				Item item = slotReference.Item;
				scratchInventory.items[i] = item;
			}
			return scratchInventory;
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x005B8FE4 File Offset: 0x005B71E4
		internal static void WriteBlockedChestList(BinaryWriter writer)
		{
			writer.Write(QuickStacking._blockedChests.Count);
			for (int i = 0; i < QuickStacking._blockedChests.Count; i++)
			{
				writer.Write((ushort)QuickStacking._blockedChests[i]);
			}
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x005B9028 File Offset: 0x005B7228
		internal static List<int> ReadBlockedChestList(BinaryReader reader)
		{
			QuickStacking._blockedChests.Clear();
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				QuickStacking._blockedChests.Add((int)reader.ReadUInt16());
			}
			return QuickStacking._blockedChests;
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x005B9068 File Offset: 0x005B7268
		private static void RestoreToPlayer(Player player, QuickStacking.SourceInventory inventory)
		{
			for (int i = 0; i < inventory.numItems; i++)
			{
				Item item = inventory.items[i];
				PlayerItemSlotID.SlotReference slotReference = inventory.slots[i];
				bool flag = inventory.transferBlocked[i];
				if (!false)
				{
					slotReference.Item = item;
				}
				if (Main.netMode == 2)
				{
					NetMessage.SendData(5, -1, -1, null, player.whoAmI, (float)slotReference.SlotId, (float)(flag ? 1 : 0), 0f, 0, 0, 0);
				}
				else if (flag)
				{
					ItemSlot.IndicateBlockedSlot(slotReference);
				}
			}
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x005B90EC File Offset: 0x005B72EC
		private static QuickStacking.SourceInventory GetScratchInventory(Player player)
		{
			return new QuickStacking.SourceInventory
			{
				items = QuickStacking.inventoryItemsScratch,
				numItems = 0,
				slots = QuickStacking.slotsScratch,
				transferBlocked = QuickStacking.blockedSlotsScratch,
				position = player.Center
			};
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x005B913C File Offset: 0x005B733C
		private static QuickStacking.SourceInventory PackQuickStackableItems(Player player, bool includeVoidBag)
		{
			QuickStacking.SourceInventory scratchInventory = QuickStacking.GetScratchInventory(player);
			Array.Clear(scratchInventory.transferBlocked, 0, scratchInventory.transferBlocked.Length);
			QuickStacking.AddQuickStackableItems(player, ref scratchInventory, PlayerItemSlotID.Inventory0 + 10, 40);
			if (player.useVoidBag() && includeVoidBag)
			{
				QuickStacking.AddQuickStackableItems(player, ref scratchInventory, PlayerItemSlotID.Bank4_0, player.bank4.maxItems);
			}
			return scratchInventory;
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x005B919C File Offset: 0x005B739C
		private static void AddQuickStackableItems(Player player, ref QuickStacking.SourceInventory inventory, int startSlot, int count)
		{
			for (int i = 0; i < count; i++)
			{
				PlayerItemSlotID.SlotReference slotReference = new PlayerItemSlotID.SlotReference(player, startSlot + i);
				Item item = slotReference.Item;
				if (!item.IsAir && !item.favorited && !item.IsACoin)
				{
					int numItems = inventory.numItems;
					inventory.numItems = numItems + 1;
					int num = numItems;
					inventory.slots[num] = slotReference;
					inventory.items[num] = item;
				}
			}
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x005B9208 File Offset: 0x005B7408
		private static void Transfer(QuickStacking.SourceInventory source, List<PositionedChest> destinations, out List<int> blockedChests, bool smartStack = false)
		{
			QuickStacking.nextDestHelper = 0;
			List<QuickStacking.DestinationHelper> list = QuickStacking.destHelperListScratch;
			list.Clear();
			QuickStacking.MatchingItemTypeDestinationList matchingItemTypeDestinationList = QuickStacking.matchingItemTypeScratch;
			matchingItemTypeDestinationList.Reset();
			foreach (PositionedChest positionedChest in destinations)
			{
				if (!positionedChest.chest.IsEmpty())
				{
					QuickStacking.DestinationHelper destHelperFromPool = QuickStacking.GetDestHelperFromPool();
					destHelperFromPool.Reset(positionedChest);
					list.Add(destHelperFromPool);
					QuickStacking.BuildDestinationMetricsAndStackItems(source, destHelperFromPool, matchingItemTypeDestinationList);
				}
			}
			for (int i = 0; i < source.numItems; i++)
			{
				Item item = source.items[i];
				QuickStacking.DestinationHelper dest;
				if (!item.IsAir && matchingItemTypeDestinationList.Lookup(item.type, out dest))
				{
					QuickStacking.Consolidate(source, i);
					QuickStacking.InsertIntoFreeSlot(ref source.items[i], dest, source.position);
				}
			}
			if (smartStack)
			{
				for (int j = 0; j < source.numItems; j++)
				{
					Item item2 = source.items[j];
					QuickStacking.DestinationHelper destinationHelper;
					if (!item2.IsAir && !source.transferBlocked[j] && QuickStacking.TryGetBestDestinationForCategory(QuickStacking.GetCategory(item2.type), list, out destinationHelper))
					{
						if (destinationHelper.locked)
						{
							source.transferBlocked[j] = true;
							destinationHelper.transferBlocked = true;
						}
						else
						{
							QuickStacking.Consolidate(source, j);
							QuickStacking.InsertIntoFreeSlot(ref source.items[j], destinationHelper, source.position);
						}
					}
				}
			}
			blockedChests = QuickStacking._blockedChests;
			blockedChests.Clear();
			foreach (QuickStacking.DestinationHelper destinationHelper2 in list)
			{
				if (destinationHelper2.transferBlocked)
				{
					blockedChests.Add(destinationHelper2.ChestIndex);
				}
			}
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x005B93E8 File Offset: 0x005B75E8
		private static QuickStacking.DestinationHelper GetDestHelperFromPool()
		{
			if (QuickStacking.nextDestHelper == QuickStacking.destHelperPool.Length)
			{
				Array.Resize<QuickStacking.DestinationHelper>(ref QuickStacking.destHelperPool, QuickStacking.destHelperPool.Length * 2);
			}
			if (QuickStacking.destHelperPool[QuickStacking.nextDestHelper] == null)
			{
				QuickStacking.destHelperPool[QuickStacking.nextDestHelper] = new QuickStacking.DestinationHelper();
			}
			return QuickStacking.destHelperPool[QuickStacking.nextDestHelper++];
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x005B9448 File Offset: 0x005B7648
		private static void BuildDestinationMetricsAndStackItems(QuickStacking.SourceInventory source, QuickStacking.DestinationHelper dest, QuickStacking.MatchingItemTypeDestinationList destinationsForItemTypes)
		{
			for (int i = 0; i < dest.itemCount; i++)
			{
				Item item = dest.items[i];
				if (item.IsAir)
				{
					dest.AddFreeSlot(i);
				}
				else
				{
					dest.AddCategoryScore(QuickStacking.GetCategory(item.type));
					for (int j = 0; j < source.numItems; j++)
					{
						Item item2 = source.items[j];
						if (item2.type == item.type)
						{
							if (dest.locked)
							{
								source.transferBlocked[j] = true;
								dest.transferBlocked = true;
							}
							else
							{
								if (Item.CanStack(item2, item) && item.stack < item.maxStack)
								{
									QuickStacking.FillStack(item2, dest, i, source.position);
									if (item2.IsAir)
									{
										goto IL_A4;
									}
								}
								destinationsForItemTypes.Add(item.type, dest);
							}
						}
						IL_A4:;
					}
				}
			}
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x005B9518 File Offset: 0x005B7718
		private static bool TryGetBestDestinationForCategory(int category, List<QuickStacking.DestinationHelper> destinations, out QuickStacking.DestinationHelper dest)
		{
			dest = null;
			int num = int.MinValue;
			foreach (QuickStacking.DestinationHelper destinationHelper in destinations)
			{
				int num2;
				if (destinationHelper.HasFreeSlots && destinationHelper.TryGetCategoryScore(category, out num2) && num2 > num)
				{
					dest = destinationHelper;
					num = num2;
				}
			}
			return dest != null;
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x005B958C File Offset: 0x005B778C
		private static void FillStack(Item item, QuickStacking.DestinationHelper dest, int slotIndex, Vector2 srcPosition)
		{
			Item item2 = dest.items[slotIndex];
			int num = Math.Min(item2.maxStack - item2.stack, item.stack);
			Invariant.Assert(Item.CanStack(item, item2) && num > 0 && item2.stack + num <= item2.maxStack && num <= item.stack, "FillStack allowed");
			Chest.VisualizeChestTransfer(srcPosition, dest.position, item.type, Chest.ItemTransferVisualizationSettings.PlayerToChest);
			item2.stack += num;
			item.stack -= num;
			if (item.stack == 0)
			{
				item.TurnToAir();
			}
			dest.SyncSlot(slotIndex);
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x005B963C File Offset: 0x005B783C
		private static void Consolidate(QuickStacking.SourceInventory source, int i)
		{
			Item item = source.items[i++];
			while (i < source.numItems)
			{
				Item item2 = source.items[i++];
				if (Item.CanStack(item, item2))
				{
					int num = Math.Min(item.maxStack - item.stack, item2.stack);
					item.stack += num;
					item2.stack -= num;
					if (item2.stack == 0)
					{
						item2.TurnToAir();
					}
				}
			}
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x005B96BC File Offset: 0x005B78BC
		private static void InsertIntoFreeSlot(ref Item item, QuickStacking.DestinationHelper dest, Vector2 srcPosition)
		{
			Chest.VisualizeChestTransfer(srcPosition, dest.position, item.type, Chest.ItemTransferVisualizationSettings.PlayerToChest);
			int num = dest.ConsumeFreeSlot();
			Utils.Swap<Item>(ref item, ref dest.items[num]);
			dest.SyncSlot(num);
		}

		// Token: 0x0400602A RID: 24618
		private static QuickStacking.SourceInventory netInv;

		// Token: 0x0400602B RID: 24619
		private static Item[] inventoryItemsScratch = new Item[400];

		// Token: 0x0400602C RID: 24620
		private static PlayerItemSlotID.SlotReference[] slotsScratch = new PlayerItemSlotID.SlotReference[400];

		// Token: 0x0400602D RID: 24621
		private static bool[] blockedSlotsScratch = new bool[400];

		// Token: 0x0400602E RID: 24622
		private static List<QuickStacking.DestinationHelper> destHelperListScratch = new List<QuickStacking.DestinationHelper>();

		// Token: 0x0400602F RID: 24623
		private static QuickStacking.MatchingItemTypeDestinationList matchingItemTypeScratch = new QuickStacking.MatchingItemTypeDestinationList();

		// Token: 0x04006030 RID: 24624
		private static List<int> _blockedChests = new List<int>();

		// Token: 0x04006031 RID: 24625
		private static QuickStacking.DestinationHelper[] destHelperPool = new QuickStacking.DestinationHelper[100];

		// Token: 0x04006032 RID: 24626
		private static int nextDestHelper = 0;

		// Token: 0x0200052D RID: 1325
		private class DestinationHelper
		{
			// Token: 0x1700041B RID: 1051
			// (get) Token: 0x0600301E RID: 12318 RVA: 0x005B976E File Offset: 0x005B796E
			public Vector2 position
			{
				get
				{
					return this._chest.position;
				}
			}

			// Token: 0x0600301F RID: 12319 RVA: 0x005B977C File Offset: 0x005B797C
			public void Reset(PositionedChest inventory)
			{
				this._chest = inventory;
				this.items = inventory.chest.item;
				this.itemCount = inventory.chest.maxItems;
				this.locked = inventory.chest.IsLockedOrInUse();
				this.transferBlocked = false;
				if (this.freeSlots.Length < this.itemCount)
				{
					Array.Resize<int>(ref this.freeSlots, this.itemCount);
				}
				Array.Clear(this.freeSlots, 0, this.freeSlots.Length);
				this.freeSlotStart = 0;
				this.freeSlotCount = 0;
				Array.Clear(this.categoryScores, 0, this.categoryScores.Length);
			}

			// Token: 0x1700041C RID: 1052
			// (get) Token: 0x06003020 RID: 12320 RVA: 0x005B9821 File Offset: 0x005B7A21
			public int ChestIndex
			{
				get
				{
					Invariant.Assert(!this._chest.chest.bankChest, "PositionedChest is a bank");
					return this._chest.chest.index;
				}
			}

			// Token: 0x1700041D RID: 1053
			// (get) Token: 0x06003021 RID: 12321 RVA: 0x005B9850 File Offset: 0x005B7A50
			public bool IsEmpty
			{
				get
				{
					return this.freeSlotCount == this.itemCount;
				}
			}

			// Token: 0x1700041E RID: 1054
			// (get) Token: 0x06003022 RID: 12322 RVA: 0x005B9860 File Offset: 0x005B7A60
			public bool HasFreeSlots
			{
				get
				{
					return this.freeSlotStart < this.freeSlotCount;
				}
			}

			// Token: 0x06003023 RID: 12323 RVA: 0x005B9870 File Offset: 0x005B7A70
			public void AddCategoryScore(int category)
			{
				this.categoryScores[category]++;
			}

			// Token: 0x06003024 RID: 12324 RVA: 0x005B9883 File Offset: 0x005B7A83
			public void AddFreeSlot(int i)
			{
				QuickStacking.AddToListyArray<int>(ref this.freeSlots, ref this.freeSlotCount, i);
			}

			// Token: 0x06003025 RID: 12325 RVA: 0x005B9897 File Offset: 0x005B7A97
			public bool TryGetCategoryScore(int category, out int score)
			{
				score = this.categoryScores[category];
				return score != 0;
			}

			// Token: 0x06003026 RID: 12326 RVA: 0x005B98AC File Offset: 0x005B7AAC
			public int ConsumeFreeSlot()
			{
				int[] array = this.freeSlots;
				int num = this.freeSlotStart;
				this.freeSlotStart = num + 1;
				return array[num];
			}

			// Token: 0x06003027 RID: 12327 RVA: 0x005B98D4 File Offset: 0x005B7AD4
			public void SyncSlot(int slot)
			{
				if (this._chest.chest.index >= 0)
				{
					NetMessage.SendData(32, -1, -1, null, this._chest.chest.index, (float)slot, 0f, 0f, 0, 0, 0);
				}
			}

			// Token: 0x04006033 RID: 24627
			private PositionedChest _chest;

			// Token: 0x04006034 RID: 24628
			public Item[] items;

			// Token: 0x04006035 RID: 24629
			public int itemCount;

			// Token: 0x04006036 RID: 24630
			public bool locked;

			// Token: 0x04006037 RID: 24631
			public bool transferBlocked;

			// Token: 0x04006038 RID: 24632
			private int[] freeSlots = new int[200];

			// Token: 0x04006039 RID: 24633
			private int freeSlotStart;

			// Token: 0x0400603A RID: 24634
			private int freeSlotCount;

			// Token: 0x0400603B RID: 24635
			private int[] categoryScores = new int[ItemSorting.LayerCount];
		}

		// Token: 0x0200052E RID: 1326
		private class MatchingItemTypeDestinationList
		{
			// Token: 0x06003029 RID: 12329 RVA: 0x005B9945 File Offset: 0x005B7B45
			public MatchingItemTypeDestinationList()
			{
				this.Reset();
			}

			// Token: 0x0600302A RID: 12330 RVA: 0x005B9973 File Offset: 0x005B7B73
			public void Reset()
			{
				Array.Clear(this.firstEntryForType, 0, this.firstEntryForType.Length);
				Array.Clear(this.entries, 0, this.entries.Length);
				this.numEntries = 1;
			}

			// Token: 0x0600302B RID: 12331 RVA: 0x005B99A4 File Offset: 0x005B7BA4
			private int Tail(int type)
			{
				int num = this.firstEntryForType[type];
				if (num == 0)
				{
					return 0;
				}
				while (this.entries[num].next != 0)
				{
					num = this.entries[num].next;
				}
				return num;
			}

			// Token: 0x0600302C RID: 12332 RVA: 0x005B99E8 File Offset: 0x005B7BE8
			internal void Add(int type, QuickStacking.DestinationHelper value)
			{
				int num = this.Tail(type);
				if (num == 0)
				{
					this.firstEntryForType[type] = this.AddEntry(value);
					return;
				}
				if (this.entries[num].value == value)
				{
					return;
				}
				this.entries[num].next = this.AddEntry(value);
			}

			// Token: 0x0600302D RID: 12333 RVA: 0x005B9A40 File Offset: 0x005B7C40
			private int AddEntry(QuickStacking.DestinationHelper value)
			{
				if (this.numEntries == this.entries.Length)
				{
					Array.Resize<QuickStacking.MatchingItemTypeDestinationList.LinkedEntry>(ref this.entries, this.entries.Length * 2);
				}
				int result = this.numEntries;
				QuickStacking.AddToListyArray<QuickStacking.MatchingItemTypeDestinationList.LinkedEntry>(ref this.entries, ref this.numEntries, new QuickStacking.MatchingItemTypeDestinationList.LinkedEntry
				{
					value = value
				});
				return result;
			}

			// Token: 0x0600302E RID: 12334 RVA: 0x005B9A9C File Offset: 0x005B7C9C
			public bool Lookup(int type, out QuickStacking.DestinationHelper value)
			{
				value = null;
				int i = this.firstEntryForType[type];
				while (i > 0)
				{
					QuickStacking.MatchingItemTypeDestinationList.LinkedEntry linkedEntry = this.entries[i];
					value = linkedEntry.value;
					if (value.HasFreeSlots)
					{
						return true;
					}
					i = linkedEntry.next;
					this.firstEntryForType[type] = i;
				}
				return false;
			}

			// Token: 0x0400603C RID: 24636
			private QuickStacking.MatchingItemTypeDestinationList.LinkedEntry[] entries = new QuickStacking.MatchingItemTypeDestinationList.LinkedEntry[1000];

			// Token: 0x0400603D RID: 24637
			private int numEntries;

			// Token: 0x0400603E RID: 24638
			private int[] firstEntryForType = new int[(int)ItemID.Count];

			// Token: 0x0200052F RID: 1327
			private struct LinkedEntry
			{
				// Token: 0x0400603F RID: 24639
				public QuickStacking.DestinationHelper value;

				// Token: 0x04006040 RID: 24640
				public int next;
			}
		}

		// Token: 0x02000530 RID: 1328
		internal struct SourceInventory
		{
			// Token: 0x04006041 RID: 24641
			public Item[] items;

			// Token: 0x04006042 RID: 24642
			public int numItems;

			// Token: 0x04006043 RID: 24643
			public PlayerItemSlotID.SlotReference[] slots;

			// Token: 0x04006044 RID: 24644
			public bool[] transferBlocked;

			// Token: 0x04006045 RID: 24645
			public Vector2 position;
		}
	}
}
