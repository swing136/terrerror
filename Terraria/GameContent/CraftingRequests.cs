using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria.DataStructures;
using Terraria.Net;
using Terraria.Testing;

namespace Terraria.GameContent
{
	// Token: 0x020004E2 RID: 1250
	public static class CraftingRequests
	{
		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06002E8D RID: 11917 RVA: 0x005B079C File Offset: 0x005AE99C
		public static bool HasPendingRequests
		{
			get
			{
				return CraftingRequests._pendingCrafts.Count > 0;
			}
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x005B07AB File Offset: 0x005AE9AB
		public static void Clear()
		{
			CraftingRequests._pendingCrafts.Clear();
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x005B07B8 File Offset: 0x005AE9B8
		public static void CraftItem(Recipe recipe, int qty = 1, bool quickCraft = false)
		{
			Player localPlayer = Main.LocalPlayer;
			List<Chest> chests = Recipe._recipeChests;
			List<Recipe.RequiredItemEntry> list = new List<Recipe.RequiredItemEntry>();
			int num = 0;
			Func<Recipe.RequiredItemEntry, bool> <>9__0;
			while (num < qty && (num <= 0 || (Recipe.CollectedEnoughItemsToCraft(recipe) && Main.CursorHasSpaceToCraftRecipe(recipe))))
			{
				list.Clear();
				recipe.GetIngredientsForOneCraft(localPlayer, list);
				if (Main.netMode == 0)
				{
					goto IL_7C;
				}
				IEnumerable<Recipe.RequiredItemEntry> source = list;
				Func<Recipe.RequiredItemEntry, bool> predicate;
				if ((predicate = <>9__0) == null)
				{
					predicate = (<>9__0 = ((Recipe.RequiredItemEntry req) => CraftingRequests.CanCraftLocally(req, chests)));
				}
				if (source.All(predicate))
				{
					goto IL_7C;
				}
				CraftingRequests.CraftViaRequest(recipe, quickCraft, chests, list);
				IL_9A:
				foreach (Recipe.RequiredItemEntry req2 in list)
				{
					Recipe.SubtractOwnedItem(req2);
				}
				num++;
				continue;
				IL_7C:
				CraftingRequests.CraftLocally(recipe, quickCraft, chests, list);
				goto IL_9A;
			}
			CraftingEffects.OnCraft(recipe, quickCraft);
		}

		// Token: 0x06002E90 RID: 11920 RVA: 0x005B08B0 File Offset: 0x005AEAB0
		private static Item CreateResult(Recipe recipe)
		{
			Item item = recipe.createItem.Clone();
			item.OnCreated(new RecipeItemCreationContext(recipe));
			if (item.stack <= 1)
			{
				item.Prefix(-1);
			}
			return item;
		}

		// Token: 0x06002E91 RID: 11921 RVA: 0x005B08E8 File Offset: 0x005AEAE8
		private static void CraftLocally(Recipe recipe, bool quickCraft, List<Chest> chests, List<Recipe.RequiredItemEntry> ingredients)
		{
			foreach (Recipe.RequiredItemEntry req in ingredients)
			{
				Invariant.Assert(CraftingRequests.Consume(req, chests, null, true) == 0, "Not enough items for local craft");
			}
			Main.CraftItem_GrantItem(recipe, CraftingRequests.CreateResult(recipe), quickCraft);
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x005B0950 File Offset: 0x005AEB50
		private static void CraftViaRequest(Recipe recipe, bool quickCraft, List<Chest> chests, List<Recipe.RequiredItemEntry> ingredients)
		{
			List<Item> list = new List<Item>();
			List<Recipe.RequiredItemEntry> list2 = new List<Recipe.RequiredItemEntry>();
			foreach (Recipe.RequiredItemEntry requiredItemEntry in ingredients)
			{
				int num = CraftingRequests.Consume(requiredItemEntry, chests, list, false);
				if (num > 0)
				{
					list2.Add(new Recipe.RequiredItemEntry
					{
						itemIdOrRecipeGroup = requiredItemEntry.itemIdOrRecipeGroup,
						stack = num
					});
				}
			}
			Invariant.Assert(list2.Any<Recipe.RequiredItemEntry>(), "CraftViaRequest with no items?");
			Item item = CraftingRequests.CreateResult(recipe);
			if (!quickCraft)
			{
				FakeCursorItem.Add(item);
			}
			CraftingRequests._pendingCrafts.Enqueue(new CraftingRequests.RemoteCraftRequest
			{
				recipe = recipe,
				result = item,
				consumed = list,
				requested = list2,
				quickCraft = quickCraft
			});
			NetManager.Instance.SendToServer(CraftingRequests.NetCraftingRequestsModule.WriteRequest(list2, chests));
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x005B0A4C File Offset: 0x005AEC4C
		private static bool IsLocallyAccessible(Chest chest)
		{
			return chest.bankChest || chest.index == Main.LocalPlayer.chest;
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x005B0A6C File Offset: 0x005AEC6C
		private static bool CanCraftLocally(Recipe.RequiredItemEntry req, List<Chest> chests)
		{
			Invariant.Assert(chests.Take(chests.FindLastIndex(new Predicate<Chest>(CraftingRequests.IsLocallyAccessible))).All(new Func<Chest, bool>(CraftingRequests.IsLocallyAccessible)), "Locally accessible chests come first");
			int num = 0;
			num += CraftingRequests.CountMatches(req, Main.LocalPlayer.inventory, 58);
			foreach (Chest chest in chests)
			{
				if (CraftingRequests.IsLocallyAccessible(chest))
				{
					num += CraftingRequests.CountMatches(req, chest.item, chest.maxItems);
				}
			}
			return num >= req.stack;
		}

		// Token: 0x06002E95 RID: 11925 RVA: 0x005B0B28 File Offset: 0x005AED28
		private static int CountMatches(Recipe.RequiredItemEntry req, List<Chest> chests)
		{
			int num = 0;
			foreach (Chest chest in chests)
			{
				num += CraftingRequests.CountMatches(req, chest.item, chest.maxItems);
			}
			return num;
		}

		// Token: 0x06002E96 RID: 11926 RVA: 0x005B0B88 File Offset: 0x005AED88
		private static int CountMatches(Recipe.RequiredItemEntry req, Item[] inv, int maxItems)
		{
			int num = 0;
			for (int i = 0; i < maxItems; i++)
			{
				Item item = inv[i];
				if (req.Matches(item.type))
				{
					num += item.stack;
				}
			}
			return num;
		}

		// Token: 0x06002E97 RID: 11927 RVA: 0x005B0BC0 File Offset: 0x005AEDC0
		private static int Consume(Recipe.RequiredItemEntry req, List<Chest> chests, List<Item> consumedItems, bool fromChests)
		{
			int stack = req.stack;
			if (Main.netMode != 2)
			{
				CraftingRequests.ConsumeItemsFrom(Main.LocalPlayer.inventory, 58, req, ref stack, consumedItems, -1);
			}
			foreach (Chest chest in chests)
			{
				if (chest.bankChest || fromChests)
				{
					CraftingRequests.ConsumeItemsFrom(chest, req, ref stack, consumedItems);
				}
			}
			return stack;
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x005B0C44 File Offset: 0x005AEE44
		private static void ConsumeItemsFrom(Chest chest, Recipe.RequiredItemEntry req, ref int toConsume, List<Item> consumedItems = null)
		{
			CraftingRequests.ConsumeItemsFrom(chest.item, chest.maxItems, req, ref toConsume, consumedItems, chest.bankChest ? -1 : chest.index);
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x005B0C6C File Offset: 0x005AEE6C
		private static void ConsumeItemsFrom(Item[] inventory, int maxItems, Recipe.RequiredItemEntry req, ref int toConsume, List<Item> consumedItems = null, int chestIndex = -1)
		{
			if (toConsume <= 0)
			{
				return;
			}
			if (Main.netMode == 2)
			{
				Invariant.Assert(chestIndex >= 0, "ConsumeItemsFrom, no bank index on servers");
			}
			if (Main.netMode == 1)
			{
				Invariant.Assert(chestIndex < 0 || chestIndex == Main.LocalPlayer.chest, "ConsumeItemsFrom, bank or open chest on client");
			}
			for (int i = 0; i < maxItems; i++)
			{
				Item item = inventory[i];
				if (req.Matches(item.type))
				{
					if (item.stack > toConsume)
					{
						if (consumedItems != null)
						{
							Item item2 = item.Clone();
							item2.stack = toConsume;
							consumedItems.Add(item2);
						}
						item.stack -= toConsume;
						toConsume = 0;
					}
					else
					{
						toConsume -= item.stack;
						if (consumedItems != null)
						{
							consumedItems.Add(item);
						}
						inventory[i] = new Item();
					}
					if (chestIndex >= 0)
					{
						NetMessage.SendData(32, -1, -1, null, chestIndex, (float)i, 0f, 0f, 0, 0, 0);
					}
					if (toConsume <= 0)
					{
						break;
					}
				}
			}
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x005B0D64 File Offset: 0x005AEF64
		public static bool CanCraftFromChest(Chest chest, int whoAmI)
		{
			if (Chest.IsLocked(chest.x, chest.y))
			{
				return false;
			}
			int num = Chest.UsingChest(chest.index);
			return num < 0 || num == whoAmI;
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x005B0DA0 File Offset: 0x005AEFA0
		private static void HandleRequest(int whoAmI, List<Recipe.RequiredItemEntry> items, List<Chest> chests)
		{
			chests.RemoveAll((Chest chest) => chest == null || !CraftingRequests.CanCraftFromChest(chest, whoAmI));
			if (!items.All((Recipe.RequiredItemEntry req) => CraftingRequests.CountMatches(req, chests) >= req.stack))
			{
				NetManager.Instance.SendToClient(CraftingRequests.NetCraftingRequestsModule.WriteResponse(false), whoAmI);
				return;
			}
			foreach (Recipe.RequiredItemEntry req2 in items)
			{
				Invariant.Assert(CraftingRequests.Consume(req2, chests, null, true) == 0, "Not enough items for approved craft");
			}
			NetManager.Instance.SendToClient(CraftingRequests.NetCraftingRequestsModule.WriteResponse(true), whoAmI);
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x005B0E70 File Offset: 0x005AF070
		private static void HandleResponse(bool approved)
		{
			CraftingRequests.RemoteCraftRequest remoteCraftRequest = CraftingRequests._pendingCrafts.Dequeue();
			FakeCursorItem.Remove(remoteCraftRequest.result.type, remoteCraftRequest.result.stack);
			if (approved)
			{
				Main.CraftItem_GrantItem(remoteCraftRequest.recipe, remoteCraftRequest.result, remoteCraftRequest.quickCraft);
				return;
			}
			foreach (Item item in remoteCraftRequest.consumed)
			{
				CraftingRequests.Refund(item);
			}
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x005B0F04 File Offset: 0x005AF104
		public static void Refund(Item item)
		{
			Main.LocalPlayer.GetOrDropItem(item, GetItemSettings.RefundConsumedItem);
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x005B0F18 File Offset: 0x005AF118
		public static void SubtractPendingRequests()
		{
			foreach (CraftingRequests.RemoteCraftRequest remoteCraftRequest in CraftingRequests._pendingCrafts)
			{
				foreach (Recipe.RequiredItemEntry req in remoteCraftRequest.requested)
				{
					Recipe.SubtractOwnedItem(req);
				}
			}
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x005B0FA0 File Offset: 0x005AF1A0
		public static void SavePossibleRefunds(BinaryWriter writer)
		{
			int value = CraftingRequests._pendingCrafts.Sum((CraftingRequests.RemoteCraftRequest c) => c.consumed.Count);
			writer.Write(value);
			foreach (CraftingRequests.RemoteCraftRequest remoteCraftRequest in CraftingRequests._pendingCrafts)
			{
				foreach (Item item in remoteCraftRequest.consumed)
				{
					item.Serialize(writer, false);
				}
			}
		}

		// Token: 0x04005F80 RID: 24448
		private static Queue<CraftingRequests.RemoteCraftRequest> _pendingCrafts = new Queue<CraftingRequests.RemoteCraftRequest>();

		// Token: 0x020004E3 RID: 1251
		public struct RemoteCraftRequest
		{
			// Token: 0x04005F81 RID: 24449
			public Recipe recipe;

			// Token: 0x04005F82 RID: 24450
			public Item result;

			// Token: 0x04005F83 RID: 24451
			public List<Item> consumed;

			// Token: 0x04005F84 RID: 24452
			public List<Recipe.RequiredItemEntry> requested;

			// Token: 0x04005F85 RID: 24453
			public bool quickCraft;
		}

		// Token: 0x020004E4 RID: 1252
		public class NetCraftingRequestsModule : NetModule
		{
			// Token: 0x06002EA1 RID: 11937 RVA: 0x005B1068 File Offset: 0x005AF268
			public static NetPacket WriteRequest(List<Recipe.RequiredItemEntry> items, List<Chest> chests)
			{
				NetPacket result = NetModule.CreatePacket<CraftingRequests.NetCraftingRequestsModule>(65530);
				result.Writer.Write7BitEncodedInt(items.Count);
				foreach (Recipe.RequiredItemEntry requiredItemEntry in items)
				{
					result.Writer.Write(requiredItemEntry.itemIdOrRecipeGroup);
					result.Writer.Write7BitEncodedInt(requiredItemEntry.stack);
				}
				result.Writer.Write7BitEncodedInt(chests.Count);
				foreach (Chest chest in chests)
				{
					result.Writer.Write7BitEncodedInt(chest.index);
				}
				return result;
			}

			// Token: 0x06002EA2 RID: 11938 RVA: 0x005B1150 File Offset: 0x005AF350
			public static NetPacket WriteResponse(bool approved)
			{
				NetPacket result = NetModule.CreatePacket<CraftingRequests.NetCraftingRequestsModule>(65530);
				result.Writer.Write(approved);
				return result;
			}

			// Token: 0x06002EA3 RID: 11939 RVA: 0x005B1178 File Offset: 0x005AF378
			public void DeserializeRequest(BinaryReader reader, int userId)
			{
				int num = reader.Read7BitEncodedInt();
				List<Recipe.RequiredItemEntry> list = new List<Recipe.RequiredItemEntry>(num);
				for (int i = 0; i < num; i++)
				{
					list.Add(new Recipe.RequiredItemEntry(reader.ReadInt32(), reader.Read7BitEncodedInt()));
				}
				int num2 = reader.Read7BitEncodedInt();
				List<Chest> list2 = new List<Chest>(num2);
				for (int j = 0; j < num2; j++)
				{
					int num3 = reader.Read7BitEncodedInt();
					list2.Add((num3 < 0) ? null : Main.chest[num3]);
				}
				CraftingRequests.HandleRequest(userId, list, list2);
			}

			// Token: 0x06002EA4 RID: 11940 RVA: 0x005B11FE File Offset: 0x005AF3FE
			public void DeserializeResponse(BinaryReader reader)
			{
				CraftingRequests.HandleResponse(reader.ReadBoolean());
			}

			// Token: 0x06002EA5 RID: 11941 RVA: 0x005B120B File Offset: 0x005AF40B
			public override bool Deserialize(BinaryReader reader, int userId)
			{
				if (Main.netMode == 2)
				{
					this.DeserializeRequest(reader, userId);
				}
				else
				{
					this.DeserializeResponse(reader);
				}
				return true;
			}
		}
	}
}
