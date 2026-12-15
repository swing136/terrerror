using System;
using System.Collections.Generic;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x0200050D RID: 1293
	public abstract class ConditionalDialogue
	{
		// Token: 0x06002F84 RID: 12164 RVA: 0x005B7E94 File Offset: 0x005B6094
		private static void Register(int npcType, ConditionalDialogue dialogue)
		{
			List<ConditionalDialogue> list = ConditionalDialogue._registry[npcType];
			if (list == null)
			{
				list = (ConditionalDialogue._registry[npcType] = new List<ConditionalDialogue>());
			}
			list.Add(dialogue);
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x005B7EC4 File Offset: 0x005B60C4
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

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06002F86 RID: 12166 RVA: 0x005B7F38 File Offset: 0x005B6138
		// (set) Token: 0x06002F87 RID: 12167 RVA: 0x005B7F40 File Offset: 0x005B6140
		public bool ShowIndicator { get; private set; }

		// Token: 0x06002F88 RID: 12168 RVA: 0x005B7F49 File Offset: 0x005B6149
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

		// Token: 0x06002F89 RID: 12169 RVA: 0x005B7F82 File Offset: 0x005B6182
		public void HideIndicator()
		{
			this.ShowIndicator = false;
		}

		// Token: 0x06002F8A RID: 12170
		public abstract string GetChatAndClearCondition(NPC npc);

		// Token: 0x06002F8B RID: 12171 RVA: 0x005B7F8B File Offset: 0x005B618B
		public void Register(int npcType)
		{
			ConditionalDialogue.Register(npcType, this);
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x005B7F94 File Offset: 0x005B6194
		internal static void Init()
		{
			new ConditionalDialogue.FreeCakeDialogue().Register(208);
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x005B7FA5 File Offset: 0x005B61A5
		public static Predicate<NPC> CreateInventoryCondition(RecipeGroup item, int stack)
		{
			return ConditionalDialogue.CreateInventoryCondition(new Recipe.RequiredItemEntry[]
			{
				new Recipe.RequiredItemEntry(item, stack)
			});
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x005B7FC0 File Offset: 0x005B61C0
		public static Predicate<NPC> CreateInventoryCondition(params Recipe.RequiredItemEntry[] requiredItems)
		{
			return (NPC _) => Recipe.CollectedEnoughItemsToCraft(requiredItems);
		}

		// Token: 0x0400600E RID: 24590
		private static List<ConditionalDialogue>[] _registry = new List<ConditionalDialogue>[(int)NPCID.Count];

		// Token: 0x04006010 RID: 24592
		public readonly Predicate<NPC> ConditionsMet;

		// Token: 0x0200050E RID: 1294
		public static class ItemGroups
		{
			// Token: 0x06002F90 RID: 12176 RVA: 0x005B7FEC File Offset: 0x005B61EC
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

			// Token: 0x04006011 RID: 24593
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

			// Token: 0x04006012 RID: 24594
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

			// Token: 0x04006013 RID: 24595
			public static RecipeGroup Anvils = new RecipeGroup("ItemName.IronAnvil", new int[]
			{
				35,
				716
			});

			// Token: 0x04006014 RID: 24596
			public static RecipeGroup Whips = new RecipeGroup("RecipeGroups.Whip", new int[0]);

			// Token: 0x04006015 RID: 24597
			public static RecipeGroup Mounts = new RecipeGroup("RecipeGroups.Mount", new int[0]);
		}

		// Token: 0x0200050F RID: 1295
		private class FreeCakeDialogue : ConditionalDialogue
		{
			// Token: 0x06002F92 RID: 12178 RVA: 0x005B8151 File Offset: 0x005B6351
			public FreeCakeDialogue() : base((NPC _) => NPC.freeCake)
			{
			}

			// Token: 0x06002F93 RID: 12179 RVA: 0x005B8178 File Offset: 0x005B6378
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
