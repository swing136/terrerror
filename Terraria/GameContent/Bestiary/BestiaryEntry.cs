using System;
using System.Collections.Generic;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000734 RID: 1844
	public class BestiaryEntry
	{
		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06003A15 RID: 14869 RVA: 0x005FB414 File Offset: 0x005F9614
		// (set) Token: 0x06003A16 RID: 14870 RVA: 0x005FB41C File Offset: 0x005F961C
		public List<IBestiaryInfoElement> Info { get; private set; }

		// Token: 0x06003A17 RID: 14871 RVA: 0x005FB425 File Offset: 0x005F9625
		public BestiaryEntry()
		{
			this.Info = new List<IBestiaryInfoElement>();
		}

		// Token: 0x06003A18 RID: 14872 RVA: 0x005FB438 File Offset: 0x005F9638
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

		// Token: 0x06003A19 RID: 14873 RVA: 0x005FB57C File Offset: 0x005F977C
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

		// Token: 0x06003A1A RID: 14874 RVA: 0x005FB668 File Offset: 0x005F9868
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

		// Token: 0x06003A1B RID: 14875 RVA: 0x005FB751 File Offset: 0x005F9951
		public static BestiaryEntry Biome(string nameLanguageKey, string texturePath, Func<bool> unlockCondition)
		{
			return new BestiaryEntry
			{
				Icon = new CustomEntryIcon(nameLanguageKey, texturePath, unlockCondition),
				Info = new List<IBestiaryInfoElement>()
			};
		}

		// Token: 0x06003A1C RID: 14876 RVA: 0x005FB771 File Offset: 0x005F9971
		public void AddTags(params IBestiaryInfoElement[] elements)
		{
			this.Info.AddRange(elements);
		}

		// Token: 0x040066EE RID: 26350
		public IEntryIcon Icon;

		// Token: 0x040066F0 RID: 26352
		public IBestiaryUICollectionInfoProvider UIInfoProvider;
	}
}
