using System;
using System.Collections.Generic;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009B5 RID: 2485
	public class BestiaryEntry
	{
		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06004B8F RID: 19343 RVA: 0x006BB4A4 File Offset: 0x006B96A4
		// (set) Token: 0x06004B90 RID: 19344 RVA: 0x006BB4AC File Offset: 0x006B96AC
		public List<IBestiaryInfoElement> Info { get; private set; }

		// Token: 0x06004B91 RID: 19345 RVA: 0x006BB4B5 File Offset: 0x006B96B5
		public BestiaryEntry()
		{
			this.Info = new List<IBestiaryInfoElement>();
		}

		// Token: 0x06004B92 RID: 19346 RVA: 0x006BB4C8 File Offset: 0x006B96C8
		public static BestiaryEntry Enemy(int npcNetId)
		{
			NPC npc = ContentSamples.NpcsByNetId[npcNetId];
			List<IBestiaryInfoElement> list = new List<IBestiaryInfoElement>
			{
				new NPCNetIdBestiaryInfoElement(npcNetId),
				new NamePlateInfoElement(Lang.GetNPCName(npcNetId).Key, npcNetId),
				new NPCPortraitInfoElement(new int?(ContentSamples.NpcBestiaryRarityStars[npcNetId])),
				new NPCKillCounterInfoElement(npcNetId)
			};
			list.Add(new NPCStatsReportInfoElement(npcNetId));
			if (npc.rarity != 0)
			{
				list.Add(new RareSpawnBestiaryInfoElement(npc.rarity));
			}
			IBestiaryUICollectionInfoProvider uiinfoProvider;
			if (npc.boss || NPCID.Sets.ShouldBeCountedAsBossForBestiary[npc.type])
			{
				list.Add(new BossBestiaryInfoElement());
				uiinfoProvider = new CommonEnemyUICollectionInfoProvider(npc.GetBestiaryCreditId(), true);
			}
			else
			{
				uiinfoProvider = new CommonEnemyUICollectionInfoProvider(npc.GetBestiaryCreditId(), false);
			}
			string text = Lang.GetNPCName(npc.netID).Key;
			text = text.Replace("NPCName.", "");
			string text2 = "Bestiary_FlavorText.npc_" + text;
			if (Language.Exists(text2))
			{
				list.Add(new FlavorTextBestiaryInfoElement(text2));
			}
			return new BestiaryEntry
			{
				Icon = new UnlockableNPCEntryIcon(npcNetId, 0f, 0f, 0f, 0f, null),
				Info = list,
				UIInfoProvider = uiinfoProvider
			};
		}

		// Token: 0x06004B93 RID: 19347 RVA: 0x006BB60C File Offset: 0x006B980C
		public static BestiaryEntry TownNPC(int npcNetId)
		{
			NPC npc = ContentSamples.NpcsByNetId[npcNetId];
			List<IBestiaryInfoElement> list = new List<IBestiaryInfoElement>
			{
				new NPCNetIdBestiaryInfoElement(npcNetId),
				new NamePlateInfoElement(Lang.GetNPCName(npcNetId).Key, npcNetId),
				new NPCPortraitInfoElement(new int?(ContentSamples.NpcBestiaryRarityStars[npcNetId])),
				new NPCKillCounterInfoElement(npcNetId)
			};
			string text = Lang.GetNPCName(npc.netID).Key;
			text = text.Replace("NPCName.", "");
			string text2 = "Bestiary_FlavorText.npc_" + text;
			if (Language.Exists(text2))
			{
				list.Add(new FlavorTextBestiaryInfoElement(text2));
			}
			return new BestiaryEntry
			{
				Icon = new UnlockableNPCEntryIcon(npcNetId, 0f, 0f, 0f, 0f, null),
				Info = list,
				UIInfoProvider = new TownNPCUICollectionInfoProvider(npc.GetBestiaryCreditId())
			};
		}

		// Token: 0x06004B94 RID: 19348 RVA: 0x006BB6F8 File Offset: 0x006B98F8
		public static BestiaryEntry Critter(int npcNetId)
		{
			NPC npc = ContentSamples.NpcsByNetId[npcNetId];
			List<IBestiaryInfoElement> list = new List<IBestiaryInfoElement>
			{
				new NPCNetIdBestiaryInfoElement(npcNetId),
				new NamePlateInfoElement(Lang.GetNPCName(npcNetId).Key, npcNetId),
				new NPCPortraitInfoElement(new int?(ContentSamples.NpcBestiaryRarityStars[npcNetId])),
				new NPCKillCounterInfoElement(npcNetId)
			};
			string text = Lang.GetNPCName(npc.netID).Key;
			text = text.Replace("NPCName.", "");
			string text2 = "Bestiary_FlavorText.npc_" + text;
			if (Language.Exists(text2))
			{
				list.Add(new FlavorTextBestiaryInfoElement(text2));
			}
			return new BestiaryEntry
			{
				Icon = new UnlockableNPCEntryIcon(npcNetId, 0f, 0f, 0f, 0f, null),
				Info = list,
				UIInfoProvider = new CritterUICollectionInfoProvider(npc.GetBestiaryCreditId())
			};
		}

		// Token: 0x06004B95 RID: 19349 RVA: 0x006BB7E1 File Offset: 0x006B99E1
		public static BestiaryEntry Biome(string nameLanguageKey, string texturePath, Func<bool> unlockCondition)
		{
			return new BestiaryEntry
			{
				Icon = new CustomEntryIcon(nameLanguageKey, texturePath, unlockCondition),
				Info = new List<IBestiaryInfoElement>()
			};
		}

		// Token: 0x06004B96 RID: 19350 RVA: 0x006BB801 File Offset: 0x006B9A01
		public void AddTags(params IBestiaryInfoElement[] elements)
		{
			this.Info.AddRange(elements);
		}

		// Token: 0x040073F0 RID: 29680
		public IEntryIcon Icon;

		// Token: 0x040073F2 RID: 29682
		public IBestiaryUICollectionInfoProvider UIInfoProvider;
	}
}
