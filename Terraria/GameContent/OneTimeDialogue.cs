using System;
using System.Collections.Generic;
using Terraria.DataStructures;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x02000513 RID: 1299
	public class OneTimeDialogue : ConditionalDialogue
	{
		// Token: 0x06002F9C RID: 12188 RVA: 0x005B821C File Offset: 0x005B641C
		public OneTimeDialogue(string key, Predicate<NPC> condition = null) : base((NPC npc) => !Main.LocalPlayer.oneTimeDialoguesSeen.Contains(key) && (condition == null || condition(npc)))
		{
			this.ChatText = Language.GetText(key);
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x005B826C File Offset: 0x005B646C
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

		// Token: 0x06002F9E RID: 12190 RVA: 0x005B82F4 File Offset: 0x005B64F4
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

		// Token: 0x06002F9F RID: 12191 RVA: 0x005B8326 File Offset: 0x005B6526
		public OneTimeDialogue WithRewards(params Item[] rewards)
		{
			this.Rewards.AddRange(rewards);
			return this;
		}

		// Token: 0x0400601B RID: 24603
		public readonly LocalizedText ChatText;

		// Token: 0x0400601C RID: 24604
		public readonly List<Item> Rewards = new List<Item>();
	}
}
