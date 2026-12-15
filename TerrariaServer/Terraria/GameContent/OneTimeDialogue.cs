using System;
using System.Collections.Generic;
using Terraria.DataStructures;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x0200053D RID: 1341
	public class OneTimeDialogue : ConditionalDialogue
	{
		// Token: 0x06003080 RID: 12416 RVA: 0x005B98F0 File Offset: 0x005B7AF0
		public OneTimeDialogue(string key, Predicate<NPC> condition = null) : base((NPC npc) => !Main.LocalPlayer.oneTimeDialoguesSeen.Contains(key) && (condition == null || condition(npc)))
		{
			this.ChatText = Language.GetText(key);
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x005B9940 File Offset: 0x005B7B40
		public override string GetChatAndClearCondition(NPC npc)
		{
			Player localPlayer = Main.LocalPlayer;
			localPlayer.oneTimeDialoguesSeen.Add(this.ChatText.Key);
			foreach (Item item in this.Rewards)
			{
				localPlayer.QuickSpawnItem(new EntitySource_Gift(npc), item, GetItemSettings.GiftRecieved);
			}
			return this.ChatText.Value;
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x005B99C8 File Offset: 0x005B7BC8
		public OneTimeDialogue WithReward(int itemId, int stack = 1)
		{
			Item item = new Item();
			item.SetDefaults(itemId, null);
			item.stack = stack;
			return this.WithRewards(new Item[]
			{
				item
			});
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x005B99FA File Offset: 0x005B7BFA
		public OneTimeDialogue WithRewards(params Item[] rewards)
		{
			this.Rewards.AddRange(rewards);
			return this;
		}

		// Token: 0x04006041 RID: 24641
		public readonly LocalizedText ChatText;

		// Token: 0x04006042 RID: 24642
		public readonly List<Item> Rewards = new List<Item>();
	}
}
