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
	// Token: 0x0200053F RID: 1343
	public class QuickStacking
	{
		// Token: 0x06003086 RID: 12422 RVA: 0x005B9A3C File Offset: 0x005B7C3C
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

		// Token: 0x06003087 RID: 12423 RVA: 0x005B9A6E File Offset: 0x005B7C6E
		private static int GetCategory(int type)
		{
			return ItemSorting.GetSortingLayerIndex(type);
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x005B9A76 File Offset: 0x005B7C76
		public static void QuickStackToNearbyInventories(Player player, bool smartStack = false)
		{
			QuickStacking.QuickStackToNearbyBanks(player);
			QuickStacking.QuickStackToNearbyChests(player, smartStack);
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x005B9A88 File Offset: 0x005B7C88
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

		// Token: 0x0600308A RID: 12426 RVA: 0x005B9B38 File Offset: 0x005B7D38
		public static void QuickStackToNearbyChests(Player player, bool smartStack = false)
		{
			QuickStacking.QuickStackToNearbyChests(player, QuickStacking.PackQuickStackableItems(player, true), smartStack);
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x005B9B48 File Offset: 0x005B7D48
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

		// Token: 0x0600308C RID: 12428 RVA: 0x005B9B90 File Offset: 0x005B7D90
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

		// Token: 0x0600308D RID: 12429 RVA: 0x005B9C38 File Offset: 0x005B7E38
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

		// Token: 0x0600308E RID: 12430 RVA: 0x005B9CB8 File Offset: 0x005B7EB8
		internal static void WriteNetInventorySlots(BinaryWriter writer)
		{
			writer.Write(QuickStacking.netInv.numItems);
			for (int i = 0; i < QuickStacking.netInv.numItems; i++)
			{
				writer.Write((short)QuickStacking.netInv.slots[i].SlotId);
			}
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x005B9D08 File Offset: 0x005B7F08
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

		// Token: 0x06003090 RID: 12432 RVA: 0x005B9D7C File Offset: 0x005B7F7C
		internal static void WriteBlockedChestList(BinaryWriter writer)
		{
			writer.Write(QuickStacking._blockedChests.Count);
			for (int i = 0; i < QuickStacking._blockedChests.Count; i++)
			{
				writer.Write((ushort)QuickStacking._blockedChests[i]);
			}
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x005B9DC0 File Offset: 0x005B7FC0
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

		// Token: 0x06003092 RID: 12434 RVA: 0x005B9E00 File Offset: 0x005B8000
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

		// Token: 0x06003093 RID: 12435 RVA: 0x005B9E84 File Offset: 0x005B8084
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

		// Token: 0x06003094 RID: 12436 RVA: 0x005B9ED4 File Offset: 0x005B80D4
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

		// Token: 0x06003095 RID: 12437 RVA: 0x005B9F34 File Offset: 0x005B8134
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

		// Token: 0x06003096 RID: 12438 RVA: 0x005B9FA0 File Offset: 0x005B81A0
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

		// Token: 0x06003097 RID: 12439 RVA: 0x005BA180 File Offset: 0x005B8380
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

		// Token: 0x06003098 RID: 12440 RVA: 0x005BA1E0 File Offset: 0x005B83E0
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

		// Token: 0x06003099 RID: 12441 RVA: 0x005BA2B0 File Offset: 0x005B84B0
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

		// Token: 0x0600309A RID: 12442 RVA: 0x005BA324 File Offset: 0x005B8524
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

		// Token: 0x0600309B RID: 12443 RVA: 0x005BA3D4 File Offset: 0x005B85D4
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

		// Token: 0x0600309C RID: 12444 RVA: 0x005BA454 File Offset: 0x005B8654
		private static void InsertIntoFreeSlot(ref Item item, QuickStacking.DestinationHelper dest, Vector2 srcPosition)
		{
			Chest.VisualizeChestTransfer(srcPosition, dest.position, item.type, Chest.ItemTransferVisualizationSettings.PlayerToChest);
			int num = dest.ConsumeFreeSlot();
			Utils.Swap<Item>(ref item, ref dest.items[num]);
			dest.SyncSlot(num);
		}

		// Token: 0x04006045 RID: 24645
		private static QuickStacking.SourceInventory netInv;

		// Token: 0x04006046 RID: 24646
		private static Item[] inventoryItemsScratch = new Item[400];

		// Token: 0x04006047 RID: 24647
		private static PlayerItemSlotID.SlotReference[] slotsScratch = new PlayerItemSlotID.SlotReference[400];

		// Token: 0x04006048 RID: 24648
		private static bool[] blockedSlotsScratch = new bool[400];

		// Token: 0x04006049 RID: 24649
		private static List<QuickStacking.DestinationHelper> destHelperListScratch = new List<QuickStacking.DestinationHelper>();

		// Token: 0x0400604A RID: 24650
		private static QuickStacking.MatchingItemTypeDestinationList matchingItemTypeScratch = new QuickStacking.MatchingItemTypeDestinationList();

		// Token: 0x0400604B RID: 24651
		private static List<int> _blockedChests = new List<int>();

		// Token: 0x0400604C RID: 24652
		private static QuickStacking.DestinationHelper[] destHelperPool = new QuickStacking.DestinationHelper[100];

		// Token: 0x0400604D RID: 24653
		private static int nextDestHelper = 0;

		// Token: 0x02000540 RID: 1344
		private class DestinationHelper
		{
			// Token: 0x1700041B RID: 1051
			// (get) Token: 0x0600309F RID: 12447 RVA: 0x005BA506 File Offset: 0x005B8706
			public Vector2 position
			{
				get
				{
					return this._chest.position;
				}
			}

			// Token: 0x060030A0 RID: 12448 RVA: 0x005BA514 File Offset: 0x005B8714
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
			// (get) Token: 0x060030A1 RID: 12449 RVA: 0x005BA5B9 File Offset: 0x005B87B9
			public int ChestIndex
			{
				get
				{
					Invariant.Assert(!this._chest.chest.bankChest, "PositionedChest is a bank");
					return this._chest.chest.index;
				}
			}

			// Token: 0x1700041D RID: 1053
			// (get) Token: 0x060030A2 RID: 12450 RVA: 0x005BA5E8 File Offset: 0x005B87E8
			public bool IsEmpty
			{
				get
				{
					return this.freeSlotCount == this.itemCount;
				}
			}

			// Token: 0x1700041E RID: 1054
			// (get) Token: 0x060030A3 RID: 12451 RVA: 0x005BA5F8 File Offset: 0x005B87F8
			public bool HasFreeSlots
			{
				get
				{
					return this.freeSlotStart < this.freeSlotCount;
				}
			}

			// Token: 0x060030A4 RID: 12452 RVA: 0x005BA608 File Offset: 0x005B8808
			public void AddCategoryScore(int category)
			{
				this.categoryScores[category]++;
			}

			// Token: 0x060030A5 RID: 12453 RVA: 0x005BA61B File Offset: 0x005B881B
			public void AddFreeSlot(int i)
			{
				QuickStacking.AddToListyArray<int>(ref this.freeSlots, ref this.freeSlotCount, i);
			}

			// Token: 0x060030A6 RID: 12454 RVA: 0x005BA62F File Offset: 0x005B882F
			public bool TryGetCategoryScore(int category, out int score)
			{
				score = this.categoryScores[category];
				return score != 0;
			}

			// Token: 0x060030A7 RID: 12455 RVA: 0x005BA644 File Offset: 0x005B8844
			public int ConsumeFreeSlot()
			{
				int[] array = this.freeSlots;
				int num = this.freeSlotStart;
				this.freeSlotStart = num + 1;
				return array[num];
			}

			// Token: 0x060030A8 RID: 12456 RVA: 0x005BA66C File Offset: 0x005B886C
			public void SyncSlot(int slot)
			{
				if (this._chest.chest.index >= 0)
				{
					NetMessage.SendData(32, -1, -1, null, this._chest.chest.index, (float)slot, 0f, 0f, 0, 0, 0);
				}
			}

			// Token: 0x0400604E RID: 24654
			private PositionedChest _chest;

			// Token: 0x0400604F RID: 24655
			public Item[] items;

			// Token: 0x04006050 RID: 24656
			public int itemCount;

			// Token: 0x04006051 RID: 24657
			public bool locked;

			// Token: 0x04006052 RID: 24658
			public bool transferBlocked;

			// Token: 0x04006053 RID: 24659
			private int[] freeSlots = new int[200];

			// Token: 0x04006054 RID: 24660
			private int freeSlotStart;

			// Token: 0x04006055 RID: 24661
			private int freeSlotCount;

			// Token: 0x04006056 RID: 24662
			private int[] categoryScores = new int[ItemSorting.LayerCount];
		}

		// Token: 0x02000541 RID: 1345
		private class MatchingItemTypeDestinationList
		{
			// Token: 0x060030AA RID: 12458 RVA: 0x005BA6DD File Offset: 0x005B88DD
			public MatchingItemTypeDestinationList()
			{
				this.Reset();
			}

			// Token: 0x060030AB RID: 12459 RVA: 0x005BA70B File Offset: 0x005B890B
			public void Reset()
			{
				Array.Clear(this.firstEntryForType, 0, this.firstEntryForType.Length);
				Array.Clear(this.entries, 0, this.entries.Length);
				this.numEntries = 1;
			}

			// Token: 0x060030AC RID: 12460 RVA: 0x005BA73C File Offset: 0x005B893C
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

			// Token: 0x060030AD RID: 12461 RVA: 0x005BA780 File Offset: 0x005B8980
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

			// Token: 0x060030AE RID: 12462 RVA: 0x005BA7D8 File Offset: 0x005B89D8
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

			// Token: 0x060030AF RID: 12463 RVA: 0x005BA834 File Offset: 0x005B8A34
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

			// Token: 0x04006057 RID: 24663
			private QuickStacking.MatchingItemTypeDestinationList.LinkedEntry[] entries = new QuickStacking.MatchingItemTypeDestinationList.LinkedEntry[1000];

			// Token: 0x04006058 RID: 24664
			private int numEntries;

			// Token: 0x04006059 RID: 24665
			private int[] firstEntryForType = new int[(int)ItemID.Count];

			// Token: 0x02000542 RID: 1346
			private struct LinkedEntry
			{
				// Token: 0x0400605A RID: 24666
				public QuickStacking.DestinationHelper value;

				// Token: 0x0400605B RID: 24667
				public int next;
			}
		}

		// Token: 0x02000543 RID: 1347
		internal struct SourceInventory
		{
			// Token: 0x0400605C RID: 24668
			public Item[] items;

			// Token: 0x0400605D RID: 24669
			public int numItems;

			// Token: 0x0400605E RID: 24670
			public PlayerItemSlotID.SlotReference[] slots;

			// Token: 0x0400605F RID: 24671
			public bool[] transferBlocked;

			// Token: 0x04006060 RID: 24672
			public Vector2 position;
		}
	}
}
