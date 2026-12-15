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
	// Token: 0x02000516 RID: 1302
	public class NPCInteractions
	{
		// Token: 0x06002FAB RID: 12203 RVA: 0x005B83A4 File Offset: 0x005B65A4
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

		// Token: 0x06002FAC RID: 12204 RVA: 0x005B858E File Offset: 0x005B678E
		private static void Shop(int npcType, int shopIndex, string customTextKey = null)
		{
			NPCInteractions.Register(new NPCInteractions.Actions.OpenShop(npcType, shopIndex, customTextKey));
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x005B859D File Offset: 0x005B679D
		private static void Register(NPCInteraction interaction)
		{
			NPCInteractions.All.Add(interaction);
		}

		// Token: 0x0400601F RID: 24607
		public static List<NPCInteraction> All = new List<NPCInteraction>();

		// Token: 0x02000517 RID: 1303
		public static class Actions
		{
			// Token: 0x02000518 RID: 1304
			public class OpenSign : NPCInteraction
			{
				// Token: 0x06002FB0 RID: 12208 RVA: 0x005B85B6 File Offset: 0x005B67B6
				public override bool Condition()
				{
					return base.LocalPlayer.sign > -1;
				}

				// Token: 0x06002FB1 RID: 12209 RVA: 0x005B85C6 File Offset: 0x005B67C6
				public override string GetText()
				{
					if (Main.editSign)
					{
						return Lang.inter[47].Value;
					}
					return Lang.inter[48].Value;
				}

				// Token: 0x06002FB2 RID: 12210 RVA: 0x005B85EA File Offset: 0x005B67EA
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

			// Token: 0x02000519 RID: 1305
			public class OpenShop : NPCInteraction
			{
				// Token: 0x06002FB4 RID: 12212 RVA: 0x005B8607 File Offset: 0x005B6807
				public OpenShop(int npcType, int shopIndex, string customTextKey = null)
				{
					this._npcType = npcType;
					this._shopIndex = shopIndex;
					this._customTextKey = customTextKey;
				}

				// Token: 0x06002FB5 RID: 12213 RVA: 0x005B8624 File Offset: 0x005B6824
				public override bool Condition()
				{
					return base.TalkNPCType == this._npcType;
				}

				// Token: 0x06002FB6 RID: 12214 RVA: 0x005B8634 File Offset: 0x005B6834
				public override string GetText()
				{
					if (this._customTextKey != null)
					{
						return Language.GetTextValue(this._customTextKey);
					}
					return Lang.inter[28].Value;
				}

				// Token: 0x06002FB7 RID: 12215 RVA: 0x005B8657 File Offset: 0x005B6857
				public override void Interact()
				{
					Main.instance.OpenShop(this._shopIndex);
				}

				// Token: 0x04006020 RID: 24608
				private int _shopIndex;

				// Token: 0x04006021 RID: 24609
				private int _npcType;

				// Token: 0x04006022 RID: 24610
				private string _customTextKey;
			}

			// Token: 0x0200051A RID: 1306
			public class StardewValleyBit : NPCInteraction
			{
				// Token: 0x17000418 RID: 1048
				// (get) Token: 0x06002FB8 RID: 12216 RVA: 0x0003AE5D File Offset: 0x0003905D
				public override bool ShowExclamation
				{
					get
					{
						return true;
					}
				}

				// Token: 0x06002FB9 RID: 12217 RVA: 0x005B8669 File Offset: 0x005B6869
				public override bool Condition()
				{
					return base.TalkNPCType == 20 && Main.CanDryadPlayStardewAnimation(base.LocalPlayer, base.TalkNPC);
				}

				// Token: 0x06002FBA RID: 12218 RVA: 0x005B8688 File Offset: 0x005B6888
				public override string GetText()
				{
					return Language.GetTextValue("StardewTalk.GiveColaButtonText");
				}

				// Token: 0x06002FBB RID: 12219 RVA: 0x005B8694 File Offset: 0x005B6894
				public override void Interact()
				{
					Main.DoNPCPortraitHop();
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					Main.DryadText_Do_StardewValleyBit();
				}
			}

			// Token: 0x0200051B RID: 1307
			public class DryadPurification : NPCInteraction
			{
				// Token: 0x06002FBD RID: 12221 RVA: 0x005B86B5 File Offset: 0x005B68B5
				public override bool Condition()
				{
					return base.TalkNPCType == 20 && !Main.CanDryadPlayStardewAnimation(base.LocalPlayer, base.TalkNPC);
				}

				// Token: 0x06002FBE RID: 12222 RVA: 0x005B86D7 File Offset: 0x005B68D7
				public override string GetText()
				{
					return Lang.inter[49].Value;
				}

				// Token: 0x06002FBF RID: 12223 RVA: 0x005B86E8 File Offset: 0x005B68E8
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

			// Token: 0x0200051C RID: 1308
			public class AnglerQuest : NPCInteraction
			{
				// Token: 0x17000419 RID: 1049
				// (get) Token: 0x06002FC1 RID: 12225 RVA: 0x005B872B File Offset: 0x005B692B
				public override bool ShowExclamation
				{
					get
					{
						return !Main.anglerQuestFinished;
					}
				}

				// Token: 0x06002FC2 RID: 12226 RVA: 0x005B8735 File Offset: 0x005B6935
				public override bool Condition()
				{
					return base.TalkNPCType == 369;
				}

				// Token: 0x06002FC3 RID: 12227 RVA: 0x005B8744 File Offset: 0x005B6944
				public override string GetText()
				{
					return Lang.inter[64].Value;
				}

				// Token: 0x06002FC4 RID: 12228 RVA: 0x005B8753 File Offset: 0x005B6953
				public override void Interact()
				{
					Main.NPCChatText_DoAnglerQuest();
				}
			}

			// Token: 0x0200051D RID: 1309
			public class PetAnimal : NPCInteraction
			{
				// Token: 0x06002FC6 RID: 12230 RVA: 0x005B875A File Offset: 0x005B695A
				public override bool Condition()
				{
					return NPCID.Sets.IsTownPet[base.TalkNPCType];
				}

				// Token: 0x06002FC7 RID: 12231 RVA: 0x005B8768 File Offset: 0x005B6968
				public override string GetText()
				{
					return Language.GetTextValue("UI.PetTheAnimal");
				}

				// Token: 0x06002FC8 RID: 12232 RVA: 0x005B8774 File Offset: 0x005B6974
				public override void Interact()
				{
					base.LocalPlayer.PetAnimal(Main.npc[base.LocalPlayer.talkNPC].GetPettingInfo(base.LocalPlayer));
				}
			}

			// Token: 0x0200051E RID: 1310
			public class OldManCurse : NPCInteraction
			{
				// Token: 0x06002FCA RID: 12234 RVA: 0x005B879D File Offset: 0x005B699D
				public override bool Condition()
				{
					return base.TalkNPCType == 37 && !Main.IsItDay();
				}

				// Token: 0x06002FCB RID: 12235 RVA: 0x005B87B3 File Offset: 0x005B69B3
				public override string GetText()
				{
					return Lang.inter[50].Value;
				}

				// Token: 0x06002FCC RID: 12236 RVA: 0x005B87C4 File Offset: 0x005B69C4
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

			// Token: 0x0200051F RID: 1311
			public class GuideTip : NPCInteraction
			{
				// Token: 0x06002FCE RID: 12238 RVA: 0x005B8810 File Offset: 0x005B6A10
				public override bool Condition()
				{
					return base.TalkNPCType == 22;
				}

				// Token: 0x06002FCF RID: 12239 RVA: 0x005B881C File Offset: 0x005B6A1C
				public override string GetText()
				{
					return Lang.inter[51].Value;
				}

				// Token: 0x06002FD0 RID: 12240 RVA: 0x005B882B File Offset: 0x005B6A2B
				public override void Interact()
				{
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					Main.HelpText();
					Main.DoNPCPortraitHop();
				}
			}

			// Token: 0x02000520 RID: 1312
			public class TaxCollectorCollectTaxes : NPCInteraction
			{
				// Token: 0x06002FD2 RID: 12242 RVA: 0x005B884C File Offset: 0x005B6A4C
				public override bool Condition()
				{
					return base.TalkNPCType == 441;
				}

				// Token: 0x06002FD3 RID: 12243 RVA: 0x005B885B File Offset: 0x005B6A5B
				public override string GetText()
				{
					return Lang.inter[89].Value;
				}

				// Token: 0x06002FD4 RID: 12244 RVA: 0x005B886A File Offset: 0x005B6A6A
				public override void Interact()
				{
					Main.NPCChatText_DoTaxCollector();
				}

				// Token: 0x06002FD5 RID: 12245 RVA: 0x005B8871 File Offset: 0x005B6A71
				public override bool TryAddCoins(ref Color chatColor, out int coinValue)
				{
					coinValue = 0;
					Main.GetCoinValueText_TaxCollector(ref chatColor, ref coinValue);
					return coinValue > 0;
				}
			}

			// Token: 0x02000521 RID: 1313
			public class NurseHeal : NPCInteraction
			{
				// Token: 0x06002FD7 RID: 12247 RVA: 0x005B8883 File Offset: 0x005B6A83
				public override bool Condition()
				{
					return base.TalkNPCType == 18;
				}

				// Token: 0x06002FD8 RID: 12248 RVA: 0x005B888F File Offset: 0x005B6A8F
				public override string GetText()
				{
					return Lang.inter[54].Value;
				}

				// Token: 0x06002FD9 RID: 12249 RVA: 0x005B889E File Offset: 0x005B6A9E
				public override void Interact()
				{
					Main.NPCChatText_DoNurseHeal(Main.GetNurseHealCost());
				}

				// Token: 0x06002FDA RID: 12250 RVA: 0x005B88AA File Offset: 0x005B6AAA
				public override bool TryAddCoins(ref Color chatColor, out int coinValue)
				{
					coinValue = Main.GetNurseHealCost();
					Main.GetCoinValueText_Nurse(ref chatColor, ref coinValue);
					return coinValue > 0;
				}
			}

			// Token: 0x02000522 RID: 1314
			public class CloseChat : NPCInteraction
			{
				// Token: 0x06002FDC RID: 12252 RVA: 0x0003AE5D File Offset: 0x0003905D
				public override bool Condition()
				{
					return true;
				}

				// Token: 0x06002FDD RID: 12253 RVA: 0x005B88C0 File Offset: 0x005B6AC0
				public override string GetText()
				{
					return Lang.inter[52].Value;
				}

				// Token: 0x06002FDE RID: 12254 RVA: 0x005B88CF File Offset: 0x005B6ACF
				public override void Interact()
				{
					Main.CloseNPCChatOrSign(false);
				}
			}

			// Token: 0x02000523 RID: 1315
			public class ReportHappiness : NPCInteraction
			{
				// Token: 0x06002FE0 RID: 12256 RVA: 0x005B88D7 File Offset: 0x005B6AD7
				public override bool Condition()
				{
					return !NPC.CanShowHomelessText(Main.LocalPlayer.talkNPC) && base.LocalPlayer.currentShoppingSettings.HappinessReport != "";
				}

				// Token: 0x06002FE1 RID: 12257 RVA: 0x005B8906 File Offset: 0x005B6B06
				public override string GetText()
				{
					return Language.GetTextValue("UI.NPCCheckHappiness");
				}

				// Token: 0x06002FE2 RID: 12258 RVA: 0x005B8912 File Offset: 0x005B6B12
				public override void Interact()
				{
					Main.npcChatCornerItem = 0;
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					Main.npcChatText = base.LocalPlayer.currentShoppingSettings.HappinessReport;
					Main.DoNPCPortraitHop();
				}
			}

			// Token: 0x02000524 RID: 1316
			public class RequestHome : NPCInteraction
			{
				// Token: 0x1700041A RID: 1050
				// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x0003AE5D File Offset: 0x0003905D
				public override bool ShowExclamation
				{
					get
					{
						return true;
					}
				}

				// Token: 0x06002FE5 RID: 12261 RVA: 0x005B8949 File Offset: 0x005B6B49
				public override bool Condition()
				{
					return NPC.CanShowHomelessText(Main.LocalPlayer.talkNPC);
				}

				// Token: 0x06002FE6 RID: 12262 RVA: 0x005B895A File Offset: 0x005B6B5A
				public override string GetText()
				{
					return Language.GetTextValue("UI.NPCHousing");
				}

				// Token: 0x06002FE7 RID: 12263 RVA: 0x005B8968 File Offset: 0x005B6B68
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

			// Token: 0x02000525 RID: 1317
			public class PartyGirlMusicSwap : NPCInteraction
			{
				// Token: 0x06002FE9 RID: 12265 RVA: 0x005B8AB2 File Offset: 0x005B6CB2
				public override bool Condition()
				{
					return base.TalkNPCType == 208;
				}

				// Token: 0x06002FEA RID: 12266 RVA: 0x005B8AC1 File Offset: 0x005B6CC1
				public override string GetText()
				{
					return Language.GetTextValue("GameUI.Music");
				}

				// Token: 0x06002FEB RID: 12267 RVA: 0x005B8ACD File Offset: 0x005B6CCD
				public override void Interact()
				{
					Main.NPCChatText_PartyGirlSwapMusic();
				}
			}

			// Token: 0x02000526 RID: 1318
			public class GuideReverseCrafting : NPCInteraction
			{
				// Token: 0x06002FED RID: 12269 RVA: 0x005B8810 File Offset: 0x005B6A10
				public override bool Condition()
				{
					return base.TalkNPCType == 22;
				}

				// Token: 0x06002FEE RID: 12270 RVA: 0x005B8AD4 File Offset: 0x005B6CD4
				public override string GetText()
				{
					return Lang.inter[25].Value;
				}

				// Token: 0x06002FEF RID: 12271 RVA: 0x005B8AE3 File Offset: 0x005B6CE3
				public override void Interact()
				{
					Main.NPCChatText_GuideReverseCrafting();
				}
			}

			// Token: 0x02000527 RID: 1319
			public class TinkererReforge : NPCInteraction
			{
				// Token: 0x06002FF1 RID: 12273 RVA: 0x005B8AEA File Offset: 0x005B6CEA
				public override bool Condition()
				{
					return base.TalkNPCType == 107;
				}

				// Token: 0x06002FF2 RID: 12274 RVA: 0x005B8AF6 File Offset: 0x005B6CF6
				public override string GetText()
				{
					return Lang.inter[19].Value;
				}

				// Token: 0x06002FF3 RID: 12275 RVA: 0x005B8B05 File Offset: 0x005B6D05
				public override void Interact()
				{
					Main.NPCChatText_TinkererReforge();
				}
			}

			// Token: 0x02000528 RID: 1320
			public class StylistHairWindow : NPCInteraction
			{
				// Token: 0x06002FF5 RID: 12277 RVA: 0x005B8B0C File Offset: 0x005B6D0C
				public override bool Condition()
				{
					return base.TalkNPCType == 353;
				}

				// Token: 0x06002FF6 RID: 12278 RVA: 0x005B8B1B File Offset: 0x005B6D1B
				public override string GetText()
				{
					return Language.GetTextValue("GameUI.HairStyle");
				}

				// Token: 0x06002FF7 RID: 12279 RVA: 0x005B8B27 File Offset: 0x005B6D27
				public override void Interact()
				{
					Main.OpenHairWindow();
				}
			}

			// Token: 0x02000529 RID: 1321
			public class DyeTraderRarePlant : NPCInteraction
			{
				// Token: 0x06002FF9 RID: 12281 RVA: 0x005B8B2E File Offset: 0x005B6D2E
				public override bool Condition()
				{
					return base.TalkNPCType == 207 && Main.hardMode;
				}

				// Token: 0x06002FFA RID: 12282 RVA: 0x005B8B44 File Offset: 0x005B6D44
				public override string GetText()
				{
					return Lang.inter[107].Value;
				}

				// Token: 0x06002FFB RID: 12283 RVA: 0x005B8B53 File Offset: 0x005B6D53
				public override void Interact()
				{
					Main.NPCChatText_DyeTraderRarePlant();
				}
			}

			// Token: 0x0200052A RID: 1322
			public class TavernkeepAdvice : NPCInteraction
			{
				// Token: 0x06002FFD RID: 12285 RVA: 0x005B8B5A File Offset: 0x005B6D5A
				public override bool Condition()
				{
					return base.TalkNPCType == 550;
				}

				// Token: 0x06002FFE RID: 12286 RVA: 0x005B8B69 File Offset: 0x005B6D69
				public override string GetText()
				{
					return Language.GetTextValue("UI.BartenderHelp");
				}

				// Token: 0x06002FFF RID: 12287 RVA: 0x005B8B75 File Offset: 0x005B6D75
				public override void Interact()
				{
					Main.NPCChatText_TavernkeepAdvice();
				}
			}
		}
	}
}
