using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.GameContent.Achievements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent
{
	// Token: 0x02000519 RID: 1305
	public class NPCInteractions
	{
		// Token: 0x06002FF1 RID: 12273 RVA: 0x005B7764 File Offset: 0x005B5964
		public static void Initialize()
		{
			NPCInteractions.Shop(17, 1, null);
			NPCInteractions.Shop(19, 2, null);
			NPCInteractions.Shop(20, 3, null);
			NPCInteractions.Shop(38, 4, null);
			NPCInteractions.Shop(54, 5, null);
			NPCInteractions.Shop(107, 6, null);
			NPCInteractions.Shop(108, 7, null);
			NPCInteractions.Shop(124, 8, null);
			NPCInteractions.Shop(142, 9, null);
			NPCInteractions.Shop(160, 10, null);
			NPCInteractions.Shop(178, 11, null);
			NPCInteractions.Shop(207, 12, null);
			NPCInteractions.Shop(208, 13, null);
			NPCInteractions.Shop(209, 14, null);
			NPCInteractions.Shop(227, 15, null);
			NPCInteractions.Shop(228, 16, null);
			NPCInteractions.Shop(229, 17, null);
			NPCInteractions.Shop(353, 18, null);
			NPCInteractions.Shop(368, 19, null);
			NPCInteractions.Shop(453, 20, null);
			NPCInteractions.Shop(550, 21, null);
			NPCInteractions.Shop(588, 22, null);
			NPCInteractions.Shop(633, 23, null);
			NPCInteractions.Shop(663, 24, null);
			NPCInteractions.Shop(227, 25, "GameUI.PainterDecor");
			NPCInteractions.Register(new NPCInteractions.Actions.TaxCollectorCollectTaxes());
			NPCInteractions.Register(new NPCInteractions.Actions.NurseHeal());
			NPCInteractions.Register(new NPCInteractions.Actions.CloseChat());
			NPCInteractions.Register(new NPCInteractions.Actions.OpenSign());
			NPCInteractions.Register(new NPCInteractions.Actions.StardewValleyBit());
			NPCInteractions.Register(new NPCInteractions.Actions.DryadPurification());
			NPCInteractions.Register(new NPCInteractions.Actions.AnglerQuest());
			NPCInteractions.Register(new NPCInteractions.Actions.PetAnimal());
			NPCInteractions.Register(new NPCInteractions.Actions.OldManCurse());
			NPCInteractions.Register(new NPCInteractions.Actions.GuideTip());
			NPCInteractions.Register(new NPCInteractions.Actions.PartyGirlMusicSwap());
			NPCInteractions.Register(new NPCInteractions.Actions.GuideReverseCrafting());
			NPCInteractions.Register(new NPCInteractions.Actions.TinkererReforge());
			NPCInteractions.Register(new NPCInteractions.Actions.StylistHairWindow());
			NPCInteractions.Register(new NPCInteractions.Actions.DyeTraderRarePlant());
			NPCInteractions.Register(new NPCInteractions.Actions.TavernkeepAdvice());
			NPCInteractions.Register(new NPCInteractions.Actions.ReportHappiness());
			NPCInteractions.Register(new NPCInteractions.Actions.RequestHome());
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x005B794E File Offset: 0x005B5B4E
		private static void Shop(int npcType, int shopIndex, string customTextKey = null)
		{
			NPCInteractions.Register(new NPCInteractions.Actions.OpenShop(npcType, shopIndex, customTextKey));
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x005B795D File Offset: 0x005B5B5D
		private static void Register(NPCInteraction interaction)
		{
			NPCInteractions.All.Add(interaction);
		}

		// Token: 0x04006008 RID: 24584
		public static List<NPCInteraction> All = new List<NPCInteraction>();

		// Token: 0x0200051A RID: 1306
		public static class Actions
		{
			// Token: 0x0200051B RID: 1307
			public class OpenSign : NPCInteraction
			{
				// Token: 0x06002FF6 RID: 12278 RVA: 0x005B7976 File Offset: 0x005B5B76
				public override bool Condition()
				{
					return base.LocalPlayer.sign > -1;
				}

				// Token: 0x06002FF7 RID: 12279 RVA: 0x005B7986 File Offset: 0x005B5B86
				public override string GetText()
				{
					if (Main.editSign)
					{
						return Lang.inter[47].Value;
					}
					return Lang.inter[48].Value;
				}

				// Token: 0x06002FF8 RID: 12280 RVA: 0x005B79AA File Offset: 0x005B5BAA
				public override void Interact()
				{
					if (Main.editSign)
					{
						Main.SubmitSignText();
						return;
					}
					IngameFancyUI.OpenVirtualKeyboard(1);
				}
			}

			// Token: 0x0200051C RID: 1308
			public class OpenShop : NPCInteraction
			{
				// Token: 0x06002FFA RID: 12282 RVA: 0x005B79C7 File Offset: 0x005B5BC7
				public OpenShop(int npcType, int shopIndex, string customTextKey = null)
				{
					this._npcType = npcType;
					this._shopIndex = shopIndex;
					this._customTextKey = customTextKey;
				}

				// Token: 0x06002FFB RID: 12283 RVA: 0x005B79E4 File Offset: 0x005B5BE4
				public override bool Condition()
				{
					return base.TalkNPCType == this._npcType;
				}

				// Token: 0x06002FFC RID: 12284 RVA: 0x005B79F4 File Offset: 0x005B5BF4
				public override string GetText()
				{
					if (this._customTextKey != null)
					{
						return Language.GetTextValue(this._customTextKey);
					}
					return Lang.inter[28].Value;
				}

				// Token: 0x06002FFD RID: 12285 RVA: 0x005B7A17 File Offset: 0x005B5C17
				public override void Interact()
				{
					Main.instance.OpenShop(this._shopIndex);
				}

				// Token: 0x04006009 RID: 24585
				private int _shopIndex;

				// Token: 0x0400600A RID: 24586
				private int _npcType;

				// Token: 0x0400600B RID: 24587
				private string _customTextKey;
			}

			// Token: 0x0200051D RID: 1309
			public class StardewValleyBit : NPCInteraction
			{
				// Token: 0x17000415 RID: 1045
				// (get) Token: 0x06002FFE RID: 12286 RVA: 0x0012871C File Offset: 0x0012691C
				public override bool ShowExclamation
				{
					get
					{
						return true;
					}
				}

				// Token: 0x06002FFF RID: 12287 RVA: 0x005B7A29 File Offset: 0x005B5C29
				public override bool Condition()
				{
					return base.TalkNPCType == 20 && Main.CanDryadPlayStardewAnimation(base.LocalPlayer, base.TalkNPC);
				}

				// Token: 0x06003000 RID: 12288 RVA: 0x005B7A48 File Offset: 0x005B5C48
				public override string GetText()
				{
					return Language.GetTextValue("StardewTalk.GiveColaButtonText");
				}

				// Token: 0x06003001 RID: 12289 RVA: 0x005B7A54 File Offset: 0x005B5C54
				public override void Interact()
				{
					Main.DoNPCPortraitHop();
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					Main.DryadText_Do_StardewValleyBit();
				}
			}

			// Token: 0x0200051E RID: 1310
			public class DryadPurification : NPCInteraction
			{
				// Token: 0x06003003 RID: 12291 RVA: 0x005B7A75 File Offset: 0x005B5C75
				public override bool Condition()
				{
					return base.TalkNPCType == 20 && !Main.CanDryadPlayStardewAnimation(base.LocalPlayer, base.TalkNPC);
				}

				// Token: 0x06003004 RID: 12292 RVA: 0x005B7A97 File Offset: 0x005B5C97
				public override string GetText()
				{
					return Lang.inter[49].Value;
				}

				// Token: 0x06003005 RID: 12293 RVA: 0x005B7AA8 File Offset: 0x005B5CA8
				public override void Interact()
				{
					Main.DoNPCPortraitHop();
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					bool flag;
					Main.npcChatText = Lang.GetDryadWorldStatusDialog(out flag);
					if (flag)
					{
						AchievementsHelper.HandleSpecialEvent(base.LocalPlayer, 27);
					}
				}
			}

			// Token: 0x0200051F RID: 1311
			public class AnglerQuest : NPCInteraction
			{
				// Token: 0x17000416 RID: 1046
				// (get) Token: 0x06003007 RID: 12295 RVA: 0x005B7AEB File Offset: 0x005B5CEB
				public override bool ShowExclamation
				{
					get
					{
						return !Main.anglerQuestFinished;
					}
				}

				// Token: 0x06003008 RID: 12296 RVA: 0x005B7AF5 File Offset: 0x005B5CF5
				public override bool Condition()
				{
					return base.TalkNPCType == 369;
				}

				// Token: 0x06003009 RID: 12297 RVA: 0x005B7B04 File Offset: 0x005B5D04
				public override string GetText()
				{
					return Lang.inter[64].Value;
				}

				// Token: 0x0600300A RID: 12298 RVA: 0x005B7B13 File Offset: 0x005B5D13
				public override void Interact()
				{
					Main.NPCChatText_DoAnglerQuest();
				}
			}

			// Token: 0x02000520 RID: 1312
			public class PetAnimal : NPCInteraction
			{
				// Token: 0x0600300C RID: 12300 RVA: 0x005B7B1A File Offset: 0x005B5D1A
				public override bool Condition()
				{
					return NPCID.Sets.IsTownPet[base.TalkNPCType];
				}

				// Token: 0x0600300D RID: 12301 RVA: 0x005B7B28 File Offset: 0x005B5D28
				public override string GetText()
				{
					return Language.GetTextValue("UI.PetTheAnimal");
				}

				// Token: 0x0600300E RID: 12302 RVA: 0x005B7B34 File Offset: 0x005B5D34
				public override void Interact()
				{
					base.LocalPlayer.PetAnimal(Main.npc[base.LocalPlayer.talkNPC].GetPettingInfo(base.LocalPlayer));
				}
			}

			// Token: 0x02000521 RID: 1313
			public class OldManCurse : NPCInteraction
			{
				// Token: 0x06003010 RID: 12304 RVA: 0x005B7B5D File Offset: 0x005B5D5D
				public override bool Condition()
				{
					return base.TalkNPCType == 37 && !Main.IsItDay();
				}

				// Token: 0x06003011 RID: 12305 RVA: 0x005B7B73 File Offset: 0x005B5D73
				public override string GetText()
				{
					return Lang.inter[50].Value;
				}

				// Token: 0x06003012 RID: 12306 RVA: 0x005B7B84 File Offset: 0x005B5D84
				public override void Interact()
				{
					if (Main.netMode == 0)
					{
						NPC.SpawnSkeletron(Main.myPlayer, false);
					}
					else
					{
						NetMessage.SendData(51, -1, -1, null, Main.myPlayer, 1f, 0f, 0f, 0, 0, 0);
					}
					Main.npcChatText = "";
				}
			}

			// Token: 0x02000522 RID: 1314
			public class GuideTip : NPCInteraction
			{
				// Token: 0x06003014 RID: 12308 RVA: 0x005B7BD0 File Offset: 0x005B5DD0
				public override bool Condition()
				{
					return base.TalkNPCType == 22;
				}

				// Token: 0x06003015 RID: 12309 RVA: 0x005B7BDC File Offset: 0x005B5DDC
				public override string GetText()
				{
					return Lang.inter[51].Value;
				}

				// Token: 0x06003016 RID: 12310 RVA: 0x005B7BEB File Offset: 0x005B5DEB
				public override void Interact()
				{
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					Main.HelpText();
					Main.DoNPCPortraitHop();
				}
			}

			// Token: 0x02000523 RID: 1315
			public class TaxCollectorCollectTaxes : NPCInteraction
			{
				// Token: 0x06003018 RID: 12312 RVA: 0x005B7C0C File Offset: 0x005B5E0C
				public override bool Condition()
				{
					return base.TalkNPCType == 441;
				}

				// Token: 0x06003019 RID: 12313 RVA: 0x005B7C1B File Offset: 0x005B5E1B
				public override string GetText()
				{
					return Lang.inter[89].Value;
				}

				// Token: 0x0600301A RID: 12314 RVA: 0x005B7C2A File Offset: 0x005B5E2A
				public override void Interact()
				{
					Main.NPCChatText_DoTaxCollector();
				}

				// Token: 0x0600301B RID: 12315 RVA: 0x005B7C31 File Offset: 0x005B5E31
				public override bool TryAddCoins(ref Color chatColor, out int coinValue)
				{
					coinValue = 0;
					Main.GetCoinValueText_TaxCollector(ref chatColor, ref coinValue);
					return coinValue > 0;
				}
			}

			// Token: 0x02000524 RID: 1316
			public class NurseHeal : NPCInteraction
			{
				// Token: 0x0600301D RID: 12317 RVA: 0x005B7C43 File Offset: 0x005B5E43
				public override bool Condition()
				{
					return base.TalkNPCType == 18;
				}

				// Token: 0x0600301E RID: 12318 RVA: 0x005B7C4F File Offset: 0x005B5E4F
				public override string GetText()
				{
					return Lang.inter[54].Value;
				}

				// Token: 0x0600301F RID: 12319 RVA: 0x005B7C5E File Offset: 0x005B5E5E
				public override void Interact()
				{
					Main.NPCChatText_DoNurseHeal(Main.GetNurseHealCost());
				}

				// Token: 0x06003020 RID: 12320 RVA: 0x005B7C6A File Offset: 0x005B5E6A
				public override bool TryAddCoins(ref Color chatColor, out int coinValue)
				{
					coinValue = Main.GetNurseHealCost();
					Main.GetCoinValueText_Nurse(ref chatColor, ref coinValue);
					return coinValue > 0;
				}
			}

			// Token: 0x02000525 RID: 1317
			public class CloseChat : NPCInteraction
			{
				// Token: 0x06003022 RID: 12322 RVA: 0x0012871C File Offset: 0x0012691C
				public override bool Condition()
				{
					return true;
				}

				// Token: 0x06003023 RID: 12323 RVA: 0x005B7C80 File Offset: 0x005B5E80
				public override string GetText()
				{
					return Lang.inter[52].Value;
				}

				// Token: 0x06003024 RID: 12324 RVA: 0x005B7C8F File Offset: 0x005B5E8F
				public override void Interact()
				{
					Main.CloseNPCChatOrSign(false);
				}
			}

			// Token: 0x02000526 RID: 1318
			public class ReportHappiness : NPCInteraction
			{
				// Token: 0x06003026 RID: 12326 RVA: 0x005B7C97 File Offset: 0x005B5E97
				public override bool Condition()
				{
					return !NPC.CanShowHomelessText(Main.LocalPlayer.talkNPC) && base.LocalPlayer.currentShoppingSettings.HappinessReport != "";
				}

				// Token: 0x06003027 RID: 12327 RVA: 0x005B7CC6 File Offset: 0x005B5EC6
				public override string GetText()
				{
					return Language.GetTextValue("UI.NPCCheckHappiness");
				}

				// Token: 0x06003028 RID: 12328 RVA: 0x005B7CD2 File Offset: 0x005B5ED2
				public override void Interact()
				{
					Main.npcChatCornerItem = 0;
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					Main.npcChatText = base.LocalPlayer.currentShoppingSettings.HappinessReport;
					Main.DoNPCPortraitHop();
				}
			}

			// Token: 0x02000527 RID: 1319
			public class RequestHome : NPCInteraction
			{
				// Token: 0x17000417 RID: 1047
				// (get) Token: 0x0600302A RID: 12330 RVA: 0x0012871C File Offset: 0x0012691C
				public override bool ShowExclamation
				{
					get
					{
						return true;
					}
				}

				// Token: 0x0600302B RID: 12331 RVA: 0x005B7D09 File Offset: 0x005B5F09
				public override bool Condition()
				{
					return NPC.CanShowHomelessText(Main.LocalPlayer.talkNPC);
				}

				// Token: 0x0600302C RID: 12332 RVA: 0x005B7D1A File Offset: 0x005B5F1A
				public override string GetText()
				{
					return Language.GetTextValue("UI.NPCHousing");
				}

				// Token: 0x0600302D RID: 12333 RVA: 0x005B7D28 File Offset: 0x005B5F28
				public override void Interact()
				{
					Main.npcChatCornerItem = -1;
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					Main.DoNPCPortraitHop();
					NPC talkNPC = base.TalkNPC;
					string str = "TownNPCMood_" + NPCID.Search.GetName(talkNPC.netID);
					if (talkNPC.type == 633 && talkNPC.altTexture == 2)
					{
						str += "Transformed";
					}
					if (talkNPC.type == 638)
					{
						str = "DogChatter";
					}
					else if (talkNPC.type == 637)
					{
						str = "CatChatter";
					}
					else if (talkNPC.type == 656)
					{
						str = "BunnyChatter";
					}
					else if (NPCID.Sets.IsTownSlime[talkNPC.type])
					{
						string slimeType = Lang.GetSlimeType(talkNPC);
						str = "Slime" + slimeType + "Chatter";
					}
					Main.npcChatText = Language.GetTextValue(str + ".NoHome");
					Main.npcChatText += "\n\n";
					if (talkNPC.type == 160)
					{
						Main.npcChatText += Language.GetTextValueWith("HousingText.HousingRequirements_Truffle", new
						{
							NPCName = talkNPC.FullName
						});
						return;
					}
					Main.npcChatText += Language.GetTextValue("HousingText.HousingRequirements");
				}
			}

			// Token: 0x02000528 RID: 1320
			public class PartyGirlMusicSwap : NPCInteraction
			{
				// Token: 0x0600302F RID: 12335 RVA: 0x005B7E72 File Offset: 0x005B6072
				public override bool Condition()
				{
					return base.TalkNPCType == 208;
				}

				// Token: 0x06003030 RID: 12336 RVA: 0x005B7E81 File Offset: 0x005B6081
				public override string GetText()
				{
					return Language.GetTextValue("GameUI.Music");
				}

				// Token: 0x06003031 RID: 12337 RVA: 0x005B7E8D File Offset: 0x005B608D
				public override void Interact()
				{
					Main.NPCChatText_PartyGirlSwapMusic();
				}
			}

			// Token: 0x02000529 RID: 1321
			public class GuideReverseCrafting : NPCInteraction
			{
				// Token: 0x06003033 RID: 12339 RVA: 0x005B7BD0 File Offset: 0x005B5DD0
				public override bool Condition()
				{
					return base.TalkNPCType == 22;
				}

				// Token: 0x06003034 RID: 12340 RVA: 0x005B7E94 File Offset: 0x005B6094
				public override string GetText()
				{
					return Lang.inter[25].Value;
				}

				// Token: 0x06003035 RID: 12341 RVA: 0x005B7EA3 File Offset: 0x005B60A3
				public override void Interact()
				{
					Main.NPCChatText_GuideReverseCrafting();
				}
			}

			// Token: 0x0200052A RID: 1322
			public class TinkererReforge : NPCInteraction
			{
				// Token: 0x06003037 RID: 12343 RVA: 0x005B7EAA File Offset: 0x005B60AA
				public override bool Condition()
				{
					return base.TalkNPCType == 107;
				}

				// Token: 0x06003038 RID: 12344 RVA: 0x005B7EB6 File Offset: 0x005B60B6
				public override string GetText()
				{
					return Lang.inter[19].Value;
				}

				// Token: 0x06003039 RID: 12345 RVA: 0x005B7EC5 File Offset: 0x005B60C5
				public override void Interact()
				{
					Main.NPCChatText_TinkererReforge();
				}
			}

			// Token: 0x0200052B RID: 1323
			public class StylistHairWindow : NPCInteraction
			{
				// Token: 0x0600303B RID: 12347 RVA: 0x005B7ECC File Offset: 0x005B60CC
				public override bool Condition()
				{
					return base.TalkNPCType == 353;
				}

				// Token: 0x0600303C RID: 12348 RVA: 0x005B7EDB File Offset: 0x005B60DB
				public override string GetText()
				{
					return Language.GetTextValue("GameUI.HairStyle");
				}

				// Token: 0x0600303D RID: 12349 RVA: 0x005B7EE7 File Offset: 0x005B60E7
				public override void Interact()
				{
					Main.OpenHairWindow();
				}
			}

			// Token: 0x0200052C RID: 1324
			public class DyeTraderRarePlant : NPCInteraction
			{
				// Token: 0x0600303F RID: 12351 RVA: 0x005B7EEE File Offset: 0x005B60EE
				public override bool Condition()
				{
					return base.TalkNPCType == 207 && Main.hardMode;
				}

				// Token: 0x06003040 RID: 12352 RVA: 0x005B7F04 File Offset: 0x005B6104
				public override string GetText()
				{
					return Lang.inter[107].Value;
				}

				// Token: 0x06003041 RID: 12353 RVA: 0x005B7F13 File Offset: 0x005B6113
				public override void Interact()
				{
					Main.NPCChatText_DyeTraderRarePlant();
				}
			}

			// Token: 0x0200052D RID: 1325
			public class TavernkeepAdvice : NPCInteraction
			{
				// Token: 0x06003043 RID: 12355 RVA: 0x005B7F1A File Offset: 0x005B611A
				public override bool Condition()
				{
					return base.TalkNPCType == 550;
				}

				// Token: 0x06003044 RID: 12356 RVA: 0x005B7F29 File Offset: 0x005B6129
				public override string GetText()
				{
					return Language.GetTextValue("UI.BartenderHelp");
				}

				// Token: 0x06003045 RID: 12357 RVA: 0x005B7F35 File Offset: 0x005B6135
				public override void Interact()
				{
					Main.NPCChatText_TavernkeepAdvice();
				}
			}
		}
	}
}
