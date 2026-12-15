using System;
using System.Collections.Generic;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x02000537 RID: 1335
	public abstract class ConditionalDialogue
	{
		// Token: 0x06003068 RID: 12392 RVA: 0x005B9568 File Offset: 0x005B7768
		private static void Register(int npcType, ConditionalDialogue dialogue)
		{
			List<ConditionalDialogue> list = ConditionalDialogue._registry[npcType];
			if (list == null)
			{
				list = (ConditionalDialogue._registry[npcType] = new List<ConditionalDialogue>());
			}
			list.Add(dialogue);
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x005B9598 File Offset: 0x005B7798
		public static bool TryGetPendingDialogue(NPC npc, out ConditionalDialogue dialogue)
		{
			dialogue = null;
			List<ConditionalDialogue> list = ConditionalDialogue._registry[npc.type];
			if (list == null)
			{
				return false;
			}
			foreach (ConditionalDialogue conditionalDialogue in list)
			{
				if (conditionalDialogue.ConditionsMet(npc))
				{
					dialogue = conditionalDialogue;
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x005B960C File Offset: 0x005B780C
		// (set) Token: 0x0600306B RID: 12395 RVA: 0x005B9614 File Offset: 0x005B7814
		public bool ShowIndicator { get; private set; }

		// Token: 0x0600306C RID: 12396 RVA: 0x005B961D File Offset: 0x005B781D
		public ConditionalDialogue(Predicate<NPC> condition = null)
		{
			this.ShowIndicator = true;
			Predicate<NPC> conditionsMet = condition;
			if (condition == null && (conditionsMet = ConditionalDialogue.<>c.<>9__9_0) == null)
			{
				conditionsMet = (ConditionalDialogue.<>c.<>9__9_0 = ((NPC _) => true));
			}
			this.ConditionsMet = conditionsMet;
		}

		// Token: 0x0600306D RID: 12397 RVA: 0x005B9656 File Offset: 0x005B7856
		public void HideIndicator()
		{
			this.ShowIndicator = false;
		}

		// Token: 0x0600306E RID: 12398
		public abstract string GetChatAndClearCondition(NPC npc);

		// Token: 0x0600306F RID: 12399 RVA: 0x005B965F File Offset: 0x005B785F
		public void Register(int npcType)
		{
			ConditionalDialogue.Register(npcType, this);
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x005B9668 File Offset: 0x005B7868
		internal static void Init()
		{
			new ConditionalDialogue.FreeCakeDialogue().Register(208);
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x005B9679 File Offset: 0x005B7879
		public static Predicate<NPC> CreateInventoryCondition(RecipeGroup item, int stack)
		{
			return ConditionalDialogue.CreateInventoryCondition(new Recipe.RequiredItemEntry[]
			{
				new Recipe.RequiredItemEntry(item, stack)
			});
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x005B9694 File Offset: 0x005B7894
		public static Predicate<NPC> CreateInventoryCondition(params Recipe.RequiredItemEntry[] requiredItems)
		{
			return (NPC _) => Recipe.CollectedEnoughItemsToCraft(requiredItems);
		}

		// Token: 0x04006034 RID: 24628
		private static List<ConditionalDialogue>[] _registry = new List<ConditionalDialogue>[(int)NPCID.Count];

		// Token: 0x04006036 RID: 24630
		public readonly Predicate<NPC> ConditionsMet;

		// Token: 0x02000538 RID: 1336
		public static class ItemGroups
		{
			// Token: 0x06003074 RID: 12404 RVA: 0x005B96C0 File Offset: 0x005B78C0
			internal static void PostSetupContent()
			{
				foreach (Item item in ContentSamples.ItemsByType.Values)
				{
					if (ProjectileID.Sets.IsAWhip[item.shoot])
					{
						ConditionalDialogue.ItemGroups.Whips.Add(item.type, null);
					}
				}
				foreach (Item item2 in ContentSamples.ItemsByType.Values)
				{
					if (item2.mountType != -1)
					{
						ConditionalDialogue.ItemGroups.Mounts.Add(item2.type, null);
					}
				}
			}

			// Token: 0x04006037 RID: 24631
			public static RecipeGroup Ore = new RecipeGroup("RecipeGroups.Ore", new int[]
			{
				699,
				12,
				11,
				700,
				14,
				701,
				13,
				702
			});

			// Token: 0x04006038 RID: 24632
			public static RecipeGroup Bars = new RecipeGroup("RecipeGroups.Bar", new int[]
			{
				703,
				20,
				22,
				704,
				21,
				705,
				19,
				706
			});

			// Token: 0x04006039 RID: 24633
			public static RecipeGroup Anvils = new RecipeGroup("ItemName.IronAnvil", new int[]
			{
				35,
				716
			});

			// Token: 0x0400603A RID: 24634
			public static RecipeGroup Whips = new RecipeGroup("RecipeGroups.Whip", new int[0]);

			// Token: 0x0400603B RID: 24635
			public static RecipeGroup Mounts = new RecipeGroup("RecipeGroups.Mount", new int[0]);
		}

		// Token: 0x02000539 RID: 1337
		private class FreeCakeDialogue : ConditionalDialogue
		{
			// Token: 0x06003076 RID: 12406 RVA: 0x005B9825 File Offset: 0x005B7A25
			public FreeCakeDialogue() : base((NPC _) => NPC.freeCake)
			{
			}

			// Token: 0x06003077 RID: 12407 RVA: 0x005B984C File Offset: 0x005B7A4C
			public override string GetChatAndClearCondition(NPC npc)
			{
				NPC.freeCake = false;
				NetMessage.SendData(51, -1, -1, null, Main.myPlayer, 10f, 0f, 0f, 0, 0, 0);
				Item item = new Item();
				item.SetDefaults(3750, null);
				Main.LocalPlayer.QuickSpawnItem(new EntitySource_Gift(npc), item, GetItemSettings.GiftRecieved);
				return Language.GetTextValue("PartyGirlSpecialText.Cake" + Main.rand.Next(1, 4));
			}
		}
	}
}
