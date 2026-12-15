using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.Testing;

namespace Terraria.GameContent
{
	// Token: 0x02000544 RID: 1348
	public static class EmergencyStacking
	{
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060030B0 RID: 12464 RVA: 0x005BA884 File Offset: 0x005B8A84
		private static EmergencyStacking.Group[] GroupLookup
		{
			get
			{
				if (EmergencyStacking._groupLookup != null)
				{
					return EmergencyStacking._groupLookup;
				}
				int count = EmergencyStacking.PreservationOrder.Count;
				foreach (EmergencyStacking.Group group in EmergencyStacking.PreservationOrder)
				{
					group.StackingPriority = count--;
				}
				EmergencyStacking._groupLookup = (from t in Enumerable.Range(0, (int)ItemID.Count)
				select EmergencyStacking.PreservationOrder.First((EmergencyStacking.Group g) => g.Contains(ContentSamples.ItemsByType[t]))).ToArray<EmergencyStacking.Group>();
				return EmergencyStacking._groupLookup;
			}
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x005BA930 File Offset: 0x005B8B30
		public static bool HasPendingTransferInvolving(WorldItem item)
		{
			if (EmergencyStacking.PendingTransfers.Count == 0)
			{
				return false;
			}
			Invariant.Assert(Main.item[item.whoAmI] == item, "WorldItem whoAmI desync");
			return EmergencyStacking.PendingTransfers.Any((EmergencyStacking.Transfer t) => t.src == item || t.dst == item);
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x005BA994 File Offset: 0x005B8B94
		public static void ClearPendingTransfersInvolving(WorldItem item)
		{
			if (EmergencyStacking.PendingTransfers.Count == 0)
			{
				return;
			}
			Invariant.Assert(Main.item[item.whoAmI] == item, "WorldItem index desync");
			EmergencyStacking.PendingTransfers.RemoveAll((EmergencyStacking.Transfer t) => t.src == item || t.dst == item);
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x005BA9F8 File Offset: 0x005B8BF8
		public static bool EmergencyStackItemsToMakeSpace(out int freeSlot)
		{
			int limit = Math.Max(EmergencyStacking.ItemsToStackEachTime, EmergencyStacking.PendingTransfers.Count + 1);
			Invariant.Assert(EmergencyStacking.PendingTransfers.Count == 0 || Main.netMode == 2, "PendingTransfers only allowed on server");
			EmergencyStacking.PendingTransfers.Clear();
			EmergencyStacking.FindBestTransfers(EmergencyStacking.MemoStackableItems(), EmergencyStacking.PendingTransfers, limit);
			EmergencyStacking.ProcessPendingTransfers(out freeSlot);
			EmergencyStacking.RequestOwnershipReleaseForPendingTransfers();
			return freeSlot < 400;
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x005BAA6C File Offset: 0x005B8C6C
		public static void ProcessPendingTransfers()
		{
			if (EmergencyStacking.PendingTransfers.Count == 0)
			{
				return;
			}
			int num;
			EmergencyStacking.ProcessPendingTransfers(out num);
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x005BAA90 File Offset: 0x005B8C90
		private static void ProcessPendingTransfers(out int freeSlot)
		{
			freeSlot = 400;
			for (int i = 0; i < EmergencyStacking.PendingTransfers.Count; i++)
			{
				EmergencyStacking.UpdateDestinationFromPreviousTransfers(EmergencyStacking.PendingTransfers, i);
				EmergencyStacking.Transfer transfer = EmergencyStacking.PendingTransfers[i];
				EmergencyStacking.DoTransfer(transfer);
				if (transfer.src.IsAir)
				{
					freeSlot = Math.Min(freeSlot, transfer.src.whoAmI);
				}
			}
			if (Main.netMode != 2)
			{
				EmergencyStacking.PendingTransfers.Clear();
				return;
			}
			EmergencyStacking.PendingTransfers.RemoveAll((EmergencyStacking.Transfer t) => t.NumToTransfer == 0);
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x005BAB34 File Offset: 0x005B8D34
		private static void UpdateDestinationFromPreviousTransfers(List<EmergencyStacking.Transfer> transfers, int i)
		{
			EmergencyStacking.Transfer transfer = transfers[i];
			WorldItem dst = transfer.dst;
			int num = i - 1;
			while (dst.IsAir && num >= 0)
			{
				if (transfers[num].src == dst)
				{
					dst = transfers[num].dst;
				}
				num--;
			}
			if (dst != transfer.dst)
			{
				transfer.dst = dst;
				transfers[i] = transfer;
			}
		}

		// Token: 0x060030B7 RID: 12471 RVA: 0x005BAB9C File Offset: 0x005B8D9C
		private static EmergencyStacking.StackableItem[] MemoStackableItems()
		{
			List<Rectangle> playerViewRects = EmergencyStacking.GetPlayerViewRects();
			EmergencyStacking.StackableItem[] array = EmergencyStacking.stackableItemsScratch;
			Array.Clear(array, 0, array.Length);
			for (int i = 0; i < 400; i++)
			{
				WorldItem worldItem = Main.item[i];
				Invariant.Assert(worldItem.whoAmI == i, "WorldItem whoAmI desync");
				if (!worldItem.IsAir && worldItem.stack < worldItem.maxStack && worldItem.shimmerTime == 0f && Main.timeItemSlotCannotBeReusedFor[i] == 0)
				{
					array[i] = new EmergencyStacking.StackableItem
					{
						type = worldItem.type,
						age = worldItem.timeSinceItemSpawned,
						isOnScreen = EmergencyStacking.AnyContains(playerViewRects, worldItem.Center.ToPoint()),
						item = worldItem
					};
				}
			}
			return array;
		}

		// Token: 0x060030B8 RID: 12472 RVA: 0x005BAC70 File Offset: 0x005B8E70
		private static List<Rectangle> GetPlayerViewRects()
		{
			List<Rectangle> list = EmergencyStacking.playerViewRectsScratch;
			list.Clear();
			for (int i = 0; i < 255; i++)
			{
				Player player = Main.player[i];
				if (player.active)
				{
					list.Add(Utils.CenteredRectangle(player.Center.ToPoint(), EmergencyStacking.PlayerViewRectSize));
				}
			}
			return list;
		}

		// Token: 0x060030B9 RID: 12473 RVA: 0x005BACC8 File Offset: 0x005B8EC8
		private static void FindBestTransfers(EmergencyStacking.StackableItem[] stackableItems, List<EmergencyStacking.Transfer> transfers, int limit)
		{
			foreach (EmergencyStacking.StackableItem stackableItem in stackableItems)
			{
				if (stackableItem.type != 0)
				{
					EmergencyStacking.Transfer transfer = new EmergencyStacking.Transfer
					{
						distanceOrder = int.MaxValue
					};
					foreach (EmergencyStacking.StackableItem stackableItem2 in stackableItems)
					{
						if (stackableItem.type == stackableItem2.type && stackableItem.item != stackableItem2.item && !stackableItem.IsPreferredDestination(stackableItem2) && Item.CanStack(stackableItem.item.inner, stackableItem2.item.inner))
						{
							int num = EmergencyStacking.DistanceBetween(stackableItem.item, stackableItem2.item);
							if (num <= EmergencyStacking.MaxTransferDistance)
							{
								EmergencyStacking.Group group = EmergencyStacking.GroupLookup[stackableItem.type];
								EmergencyStacking.Transfer transfer2 = new EmergencyStacking.Transfer
								{
									src = stackableItem.item,
									dst = stackableItem2.item,
									distanceOrder = num / group.DistanceStepSize,
									preservationOrder = group.StackingPriority,
									distance = num
								};
								if (stackableItem.isOnScreen)
								{
									transfer2.distanceOrder += EmergencyStacking.OnScreenDistancePriorityPenalty;
								}
								if (transfer2.CompareTo(transfer) < 0)
								{
									transfer = transfer2;
								}
							}
						}
					}
					if (transfer.src != null)
					{
						EmergencyStacking.AddToOrderedList(transfers, limit, transfer);
					}
				}
			}
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x005BAE44 File Offset: 0x005B9044
		private static void DoTransfer(EmergencyStacking.Transfer t)
		{
			WorldItem src = t.src;
			WorldItem dst = t.dst;
			Invariant.Assert(Main.item[src.whoAmI] == src && Main.item[dst.whoAmI] == dst, "WorldItem index desync");
			if (!t.HasOwnership)
			{
				return;
			}
			int numToTransfer = t.NumToTransfer;
			if (numToTransfer == 0)
			{
				return;
			}
			src.stack -= numToTransfer;
			dst.stack += numToTransfer;
			if (src.stack <= 0)
			{
				src.TurnToAir();
			}
			if (dst.stack == dst.maxStack)
			{
				EmergencyStacking.OnReachingMaxStack(dst);
			}
			if (Main.netMode != 0)
			{
				dst.SyncItem();
				src.SyncItem();
			}
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x005BAEF4 File Offset: 0x005B90F4
		private static void RequestOwnershipReleaseForPendingTransfers()
		{
			foreach (EmergencyStacking.Transfer transfer in EmergencyStacking.PendingTransfers)
			{
				transfer.src.FindOwner(true);
				transfer.dst.FindOwner(true);
			}
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x005BAF58 File Offset: 0x005B9158
		private static void AddToOrderedList(List<EmergencyStacking.Transfer> list, int limit, EmergencyStacking.Transfer item)
		{
			int num = 0;
			while (num < list.Count && item.CompareTo(list[num]) >= 0)
			{
				num++;
			}
			if (num == limit)
			{
				return;
			}
			if (list.Count == limit)
			{
				list.RemoveAt(list.Count - 1);
			}
			list.Insert(num, item);
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x005BAFAC File Offset: 0x005B91AC
		private static bool AnyContains(List<Rectangle> rects, Point point)
		{
			foreach (Rectangle rectangle in rects)
			{
				if (rectangle.Contains(point))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x005BB004 File Offset: 0x005B9204
		private static int DistanceBetween(WorldItem a, WorldItem b)
		{
			Vector2 vector = a.position - b.position;
			return Math.Abs((int)vector.X) + Math.Abs((int)vector.Y);
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x005BB03C File Offset: 0x005B923C
		private static void OnReachingMaxStack(WorldItem item)
		{
			switch (item.type)
			{
			case 71:
				item.inner.SetDefaults(72, null);
				return;
			case 72:
				item.inner.SetDefaults(73, null);
				return;
			case 73:
				item.inner.SetDefaults(74, null);
				return;
			default:
				return;
			}
		}

		// Token: 0x04006061 RID: 24673
		public static readonly List<EmergencyStacking.Group> PreservationOrder = new List<EmergencyStacking.Group>
		{
			EmergencyStacking.Group.RareCurrency,
			EmergencyStacking.Group.Equipment,
			EmergencyStacking.Group.SilverCoins,
			EmergencyStacking.Group.CopperCoins,
			EmergencyStacking.Group.FallenStars,
			EmergencyStacking.Group.Default
		};

		// Token: 0x04006062 RID: 24674
		private static readonly Point PlayerViewRectSize = new Point(2320, 1600);

		// Token: 0x04006063 RID: 24675
		private static readonly int ItemsToStackEachTime = 20;

		// Token: 0x04006064 RID: 24676
		private static readonly int MaxTransferDistance = 2400;

		// Token: 0x04006065 RID: 24677
		private static readonly int OnScreenDistancePriorityPenalty = 3;

		// Token: 0x04006066 RID: 24678
		private static EmergencyStacking.Group[] _groupLookup;

		// Token: 0x04006067 RID: 24679
		private static readonly List<EmergencyStacking.Transfer> PendingTransfers = new List<EmergencyStacking.Transfer>(EmergencyStacking.ItemsToStackEachTime);

		// Token: 0x04006068 RID: 24680
		private static readonly EmergencyStacking.StackableItem[] stackableItemsScratch = new EmergencyStacking.StackableItem[400];

		// Token: 0x04006069 RID: 24681
		private static readonly List<Rectangle> playerViewRectsScratch = new List<Rectangle>(255);

		// Token: 0x02000545 RID: 1349
		public class Group
		{
			// Token: 0x060030C1 RID: 12481 RVA: 0x005BB145 File Offset: 0x005B9345
			public Group()
			{
			}

			// Token: 0x060030C2 RID: 12482 RVA: 0x005BB163 File Offset: 0x005B9363
			public Group(int type)
			{
				this.Add(type);
			}

			// Token: 0x060030C3 RID: 12483 RVA: 0x005BB189 File Offset: 0x005B9389
			public Group(Predicate<Item> condition)
			{
				this.Add(condition);
			}

			// Token: 0x060030C4 RID: 12484 RVA: 0x005BB1AF File Offset: 0x005B93AF
			public EmergencyStacking.Group Add(Predicate<Item> condition)
			{
				this.Conditions.Add(condition);
				return this;
			}

			// Token: 0x060030C5 RID: 12485 RVA: 0x005BB1C0 File Offset: 0x005B93C0
			public EmergencyStacking.Group Add(int type)
			{
				return this.Add((Item item) => item.type == type);
			}

			// Token: 0x060030C6 RID: 12486 RVA: 0x005BB1EC File Offset: 0x005B93EC
			public bool Contains(Item item)
			{
				return this.Conditions.Any((Predicate<Item> p) => p(item));
			}

			// Token: 0x0400606A RID: 24682
			public static readonly int DefaultStackDistanceStepSize = 160;

			// Token: 0x0400606B RID: 24683
			public int DistanceStepSize = EmergencyStacking.Group.DefaultStackDistanceStepSize;

			// Token: 0x0400606C RID: 24684
			private List<Predicate<Item>> Conditions = new List<Predicate<Item>>();

			// Token: 0x0400606D RID: 24685
			internal int StackingPriority;

			// Token: 0x0400606E RID: 24686
			public static EmergencyStacking.Group FallenStars = new EmergencyStacking.Group(75)
			{
				DistanceStepSize = EmergencyStacking.Group.DefaultStackDistanceStepSize * 4
			};

			// Token: 0x0400606F RID: 24687
			public static EmergencyStacking.Group CopperCoins = new EmergencyStacking.Group(71);

			// Token: 0x04006070 RID: 24688
			public static EmergencyStacking.Group SilverCoins = new EmergencyStacking.Group(72);

			// Token: 0x04006071 RID: 24689
			public static EmergencyStacking.Group Equipment = new EmergencyStacking.Group((Item item) => item.OnlyNeedOneInInventory());

			// Token: 0x04006072 RID: 24690
			public static EmergencyStacking.Group RareCurrency = new EmergencyStacking.Group
			{
				DistanceStepSize = EmergencyStacking.Group.DefaultStackDistanceStepSize / 4
			}.Add(73).Add(74).Add(3822);

			// Token: 0x04006073 RID: 24691
			public static EmergencyStacking.Group Default = new EmergencyStacking.Group((Item item) => true);
		}

		// Token: 0x02000549 RID: 1353
		private struct StackableItem
		{
			// Token: 0x060030D0 RID: 12496 RVA: 0x005BB300 File Offset: 0x005B9500
			public bool IsPreferredDestination(EmergencyStacking.StackableItem other)
			{
				if (this.isOnScreen != other.isOnScreen)
				{
					return this.isOnScreen;
				}
				if (this.age != other.age)
				{
					return this.age < other.age;
				}
				return this.item.whoAmI < other.item.whoAmI;
			}

			// Token: 0x04006077 RID: 24695
			public int type;

			// Token: 0x04006078 RID: 24696
			public int age;

			// Token: 0x04006079 RID: 24697
			public bool isOnScreen;

			// Token: 0x0400607A RID: 24698
			public WorldItem item;
		}

		// Token: 0x0200054A RID: 1354
		private struct Transfer : IComparable<EmergencyStacking.Transfer>
		{
			// Token: 0x060030D1 RID: 12497 RVA: 0x005BB358 File Offset: 0x005B9558
			public int CompareTo(EmergencyStacking.Transfer other)
			{
				int num = 0;
				if (num == 0)
				{
					num = this.distanceOrder.CompareTo(other.distanceOrder);
				}
				if (num == 0)
				{
					num = this.preservationOrder.CompareTo(other.preservationOrder);
				}
				if (num == 0)
				{
					num = this.distance.CompareTo(other.distance);
				}
				return num;
			}

			// Token: 0x060030D2 RID: 12498 RVA: 0x005BB3A8 File Offset: 0x005B95A8
			public override string ToString()
			{
				return string.Format("({0},{1},{2}) {3} -> {4}", new object[]
				{
					this.distanceOrder,
					this.preservationOrder,
					this.distance,
					this.src,
					this.dst
				});
			}

			// Token: 0x17000420 RID: 1056
			// (get) Token: 0x060030D3 RID: 12499 RVA: 0x005BB401 File Offset: 0x005B9601
			public bool HasOwnership
			{
				get
				{
					return this.src.playerIndexTheItemIsReservedFor == Main.myPlayer && this.dst.playerIndexTheItemIsReservedFor == Main.myPlayer;
				}
			}

			// Token: 0x17000421 RID: 1057
			// (get) Token: 0x060030D4 RID: 12500 RVA: 0x005BB42C File Offset: 0x005B962C
			public int NumToTransfer
			{
				get
				{
					if (!Item.CanStack(this.src.inner, this.dst.inner))
					{
						return 0;
					}
					return Math.Min(this.src.stack, this.dst.maxStack - this.dst.stack);
				}
			}

			// Token: 0x0400607B RID: 24699
			public WorldItem src;

			// Token: 0x0400607C RID: 24700
			public WorldItem dst;

			// Token: 0x0400607D RID: 24701
			public int distanceOrder;

			// Token: 0x0400607E RID: 24702
			public int preservationOrder;

			// Token: 0x0400607F RID: 24703
			public int distance;
		}
	}
}
