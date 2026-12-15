using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.Testing;

namespace Terraria.GameContent
{
	// Token: 0x020004E8 RID: 1256
	public static class EmergencyStacking
	{
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06002EAF RID: 11951 RVA: 0x005B1288 File Offset: 0x005AF488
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

		// Token: 0x06002EB0 RID: 11952 RVA: 0x005B1334 File Offset: 0x005AF534
		public static bool HasPendingTransferInvolving(WorldItem item)
		{
			if (EmergencyStacking.PendingTransfers.Count == 0)
			{
				return false;
			}
			Invariant.Assert(Main.item[item.whoAmI] == item, "WorldItem whoAmI desync");
			return EmergencyStacking.PendingTransfers.Any((EmergencyStacking.Transfer t) => t.src == item || t.dst == item);
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x005B1398 File Offset: 0x005AF598
		public static void ClearPendingTransfersInvolving(WorldItem item)
		{
			if (EmergencyStacking.PendingTransfers.Count == 0)
			{
				return;
			}
			Invariant.Assert(Main.item[item.whoAmI] == item, "WorldItem index desync");
			EmergencyStacking.PendingTransfers.RemoveAll((EmergencyStacking.Transfer t) => t.src == item || t.dst == item);
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x005B13FC File Offset: 0x005AF5FC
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

		// Token: 0x06002EB3 RID: 11955 RVA: 0x005B1470 File Offset: 0x005AF670
		public static void ProcessPendingTransfers()
		{
			if (EmergencyStacking.PendingTransfers.Count == 0)
			{
				return;
			}
			int num;
			EmergencyStacking.ProcessPendingTransfers(out num);
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x005B1494 File Offset: 0x005AF694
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

		// Token: 0x06002EB5 RID: 11957 RVA: 0x005B1538 File Offset: 0x005AF738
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

		// Token: 0x06002EB6 RID: 11958 RVA: 0x005B15A0 File Offset: 0x005AF7A0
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

		// Token: 0x06002EB7 RID: 11959 RVA: 0x005B1674 File Offset: 0x005AF874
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

		// Token: 0x06002EB8 RID: 11960 RVA: 0x005B16CC File Offset: 0x005AF8CC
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

		// Token: 0x06002EB9 RID: 11961 RVA: 0x005B1848 File Offset: 0x005AFA48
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

		// Token: 0x06002EBA RID: 11962 RVA: 0x005B18F8 File Offset: 0x005AFAF8
		private static void RequestOwnershipReleaseForPendingTransfers()
		{
			foreach (EmergencyStacking.Transfer transfer in EmergencyStacking.PendingTransfers)
			{
				transfer.src.FindOwner(true);
				transfer.dst.FindOwner(true);
			}
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x005B195C File Offset: 0x005AFB5C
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

		// Token: 0x06002EBC RID: 11964 RVA: 0x005B19B0 File Offset: 0x005AFBB0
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

		// Token: 0x06002EBD RID: 11965 RVA: 0x005B1A08 File Offset: 0x005AFC08
		private static int DistanceBetween(WorldItem a, WorldItem b)
		{
			Vector2 vector = a.position - b.position;
			return Math.Abs((int)vector.X) + Math.Abs((int)vector.Y);
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x005B1A40 File Offset: 0x005AFC40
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

		// Token: 0x04005F8C RID: 24460
		public static readonly List<EmergencyStacking.Group> PreservationOrder = new List<EmergencyStacking.Group>
		{
			EmergencyStacking.Group.RareCurrency,
			EmergencyStacking.Group.Equipment,
			EmergencyStacking.Group.SilverCoins,
			EmergencyStacking.Group.CopperCoins,
			EmergencyStacking.Group.FallenStars,
			EmergencyStacking.Group.Default
		};

		// Token: 0x04005F8D RID: 24461
		private static readonly Point PlayerViewRectSize = new Point(2320, 1600);

		// Token: 0x04005F8E RID: 24462
		private static readonly int ItemsToStackEachTime = 20;

		// Token: 0x04005F8F RID: 24463
		private static readonly int MaxTransferDistance = 2400;

		// Token: 0x04005F90 RID: 24464
		private static readonly int OnScreenDistancePriorityPenalty = 3;

		// Token: 0x04005F91 RID: 24465
		private static EmergencyStacking.Group[] _groupLookup;

		// Token: 0x04005F92 RID: 24466
		private static readonly List<EmergencyStacking.Transfer> PendingTransfers = new List<EmergencyStacking.Transfer>(EmergencyStacking.ItemsToStackEachTime);

		// Token: 0x04005F93 RID: 24467
		private static readonly EmergencyStacking.StackableItem[] stackableItemsScratch = new EmergencyStacking.StackableItem[400];

		// Token: 0x04005F94 RID: 24468
		private static readonly List<Rectangle> playerViewRectsScratch = new List<Rectangle>(255);

		// Token: 0x020004E9 RID: 1257
		public class Group
		{
			// Token: 0x06002EC0 RID: 11968 RVA: 0x005B1B49 File Offset: 0x005AFD49
			public Group()
			{
			}

			// Token: 0x06002EC1 RID: 11969 RVA: 0x005B1B67 File Offset: 0x005AFD67
			public Group(int type)
			{
				this.Add(type);
			}

			// Token: 0x06002EC2 RID: 11970 RVA: 0x005B1B8D File Offset: 0x005AFD8D
			public Group(Predicate<Item> condition)
			{
				this.Add(condition);
			}

			// Token: 0x06002EC3 RID: 11971 RVA: 0x005B1BB3 File Offset: 0x005AFDB3
			public EmergencyStacking.Group Add(Predicate<Item> condition)
			{
				this.Conditions.Add(condition);
				return this;
			}

			// Token: 0x06002EC4 RID: 11972 RVA: 0x005B1BC4 File Offset: 0x005AFDC4
			public EmergencyStacking.Group Add(int type)
			{
				return this.Add((Item item) => item.type == type);
			}

			// Token: 0x06002EC5 RID: 11973 RVA: 0x005B1BF0 File Offset: 0x005AFDF0
			public bool Contains(Item item)
			{
				return this.Conditions.Any((Predicate<Item> p) => p(item));
			}

			// Token: 0x04005F95 RID: 24469
			public static readonly int DefaultStackDistanceStepSize = 160;

			// Token: 0x04005F96 RID: 24470
			public int DistanceStepSize = EmergencyStacking.Group.DefaultStackDistanceStepSize;

			// Token: 0x04005F97 RID: 24471
			private List<Predicate<Item>> Conditions = new List<Predicate<Item>>();

			// Token: 0x04005F98 RID: 24472
			internal int StackingPriority;

			// Token: 0x04005F99 RID: 24473
			public static EmergencyStacking.Group FallenStars = new EmergencyStacking.Group(75)
			{
				DistanceStepSize = EmergencyStacking.Group.DefaultStackDistanceStepSize * 4
			};

			// Token: 0x04005F9A RID: 24474
			public static EmergencyStacking.Group CopperCoins = new EmergencyStacking.Group(71);

			// Token: 0x04005F9B RID: 24475
			public static EmergencyStacking.Group SilverCoins = new EmergencyStacking.Group(72);

			// Token: 0x04005F9C RID: 24476
			public static EmergencyStacking.Group Equipment = new EmergencyStacking.Group((Item item) => item.OnlyNeedOneInInventory());

			// Token: 0x04005F9D RID: 24477
			public static EmergencyStacking.Group RareCurrency = new EmergencyStacking.Group
			{
				DistanceStepSize = EmergencyStacking.Group.DefaultStackDistanceStepSize / 4
			}.Add(73).Add(74).Add(3822);

			// Token: 0x04005F9E RID: 24478
			public static EmergencyStacking.Group Default = new EmergencyStacking.Group((Item item) => true);
		}

		// Token: 0x020004ED RID: 1261
		private struct StackableItem
		{
			// Token: 0x06002ECF RID: 11983 RVA: 0x005B1D04 File Offset: 0x005AFF04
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

			// Token: 0x04005FA2 RID: 24482
			public int type;

			// Token: 0x04005FA3 RID: 24483
			public int age;

			// Token: 0x04005FA4 RID: 24484
			public bool isOnScreen;

			// Token: 0x04005FA5 RID: 24485
			public WorldItem item;
		}

		// Token: 0x020004EE RID: 1262
		private struct Transfer : IComparable<EmergencyStacking.Transfer>
		{
			// Token: 0x06002ED0 RID: 11984 RVA: 0x005B1D5C File Offset: 0x005AFF5C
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

			// Token: 0x06002ED1 RID: 11985 RVA: 0x005B1DAC File Offset: 0x005AFFAC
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

			// Token: 0x17000406 RID: 1030
			// (get) Token: 0x06002ED2 RID: 11986 RVA: 0x005B1E05 File Offset: 0x005B0005
			public bool HasOwnership
			{
				get
				{
					return this.src.playerIndexTheItemIsReservedFor == Main.myPlayer && this.dst.playerIndexTheItemIsReservedFor == Main.myPlayer;
				}
			}

			// Token: 0x17000407 RID: 1031
			// (get) Token: 0x06002ED3 RID: 11987 RVA: 0x005B1E30 File Offset: 0x005B0030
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

			// Token: 0x04005FA6 RID: 24486
			public WorldItem src;

			// Token: 0x04005FA7 RID: 24487
			public WorldItem dst;

			// Token: 0x04005FA8 RID: 24488
			public int distanceOrder;

			// Token: 0x04005FA9 RID: 24489
			public int preservationOrder;

			// Token: 0x04005FAA RID: 24490
			public int distance;
		}
	}
}
