using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x0200056E RID: 1390
	public class ShopHelper
	{
		// Token: 0x06003151 RID: 12625 RVA: 0x005C0468 File Offset: 0x005BE668
		public ShopHelper()
		{
			this._database = new PersonalityDatabase();
			new PersonalityDatabasePopulator().Populate(this._database);
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x005C04BC File Offset: 0x005BE6BC
		public ShoppingSettings GetShoppingSettings(Player player, NPC npc)
		{
			ShoppingSettings result = new ShoppingSettings
			{
				PriceAdjustment = 1f,
				HappinessReport = ""
			};
			this._currentNPCBeingTalkedTo = npc;
			this._currentPlayerTalking = player;
			this.ProcessMood(player, npc);
			result.PriceAdjustment = this._currentPriceAdjustment;
			result.HappinessReport = this._currentHappiness;
			return result;
		}

		// Token: 0x06003153 RID: 12627 RVA: 0x005C051C File Offset: 0x005BE71C
		private float GetSkeletonMerchantPrices(NPC npc)
		{
			float num = 1f;
			if (Main.moonPhase == 1 || Main.moonPhase == 7)
			{
				num = 1.1f;
			}
			if (Main.moonPhase == 2 || Main.moonPhase == 6)
			{
				num = 1.2f;
			}
			if (Main.moonPhase == 3 || Main.moonPhase == 5)
			{
				num = 1.3f;
			}
			if (Main.moonPhase == 4)
			{
				num = 1.4f;
			}
			if (Main.dayTime)
			{
				num += 0.1f;
			}
			return num;
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x005C0590 File Offset: 0x005BE790
		private float GetTravelingMerchantPrices(NPC npc)
		{
			Vector2 value = npc.Center / 16f;
			Vector2 value2 = new Vector2((float)Main.spawnTileX, (float)Main.spawnTileY);
			float num = Vector2.Distance(value, value2) / (float)(Main.maxTilesX / 2);
			num = 1.5f - num;
			return (2f + num) / 3f;
		}

		// Token: 0x06003155 RID: 12629 RVA: 0x005C05E8 File Offset: 0x005BE7E8
		private void ProcessMood(Player player, NPC npc)
		{
			this._currentHappiness = "";
			this._currentPriceAdjustment = 1f;
			if (npc.loveStruck)
			{
				this._currentPriceAdjustment *= 0.9f;
			}
			if (Main.remixWorld)
			{
				return;
			}
			if (npc.type == 368)
			{
				return;
			}
			if (npc.type == 453)
			{
				return;
			}
			if (NPCID.Sets.IsTownPet[npc.type])
			{
				return;
			}
			if (this.IsNotReallyTownNPC(npc))
			{
				return;
			}
			if (this.RuinMoodIfHomeless(npc))
			{
				this._currentPriceAdjustment = 1000f;
			}
			else if (this.IsFarFromHome(npc))
			{
				this._currentPriceAdjustment = 1000f;
			}
			if (this._currentPriceAdjustment < 1000f && this.IsPlayerInEvilBiomes(player))
			{
				this._currentPriceAdjustment = 1000f;
			}
			int num;
			int num2;
			List<NPC> nearbyResidentNPCs = this.GetNearbyResidentNPCs(npc, out num, out num2);
			bool flag = true;
			bool flag2 = true;
			float num3 = 1.05f;
			if (npc.type == 663)
			{
				flag = false;
				num3 = 1f;
				if (num < 2 && num2 < 2)
				{
					this.AddHappinessReportText("HateLonely", null);
					this._currentPriceAdjustment = 1000f;
				}
			}
			if (flag2 && num > 3)
			{
				for (int i = 3; i < num; i++)
				{
					this._currentPriceAdjustment *= num3;
				}
				if (num > 6)
				{
					this.AddHappinessReportText("HateCrowded", null);
				}
				else
				{
					this.AddHappinessReportText("DislikeCrowded", null);
				}
			}
			if (flag && num <= 2 && num2 < 4)
			{
				this.AddHappinessReportText("LoveSpace", null);
				this._currentPriceAdjustment *= 0.95f;
			}
			bool[] array = new bool[(int)NPCID.Count];
			foreach (NPC npc2 in nearbyResidentNPCs)
			{
				array[npc2.type] = true;
			}
			HelperInfo info = new HelperInfo
			{
				player = player,
				npc = npc,
				NearbyNPCs = nearbyResidentNPCs,
				nearbyNPCsByType = array
			};
			foreach (IShopPersonalityTrait shopPersonalityTrait in this._database.GetByNPCID(npc.type).ShopModifiers)
			{
				shopPersonalityTrait.ModifyShopPrice(info, this);
			}
			new AllPersonalitiesModifier().ModifyShopPrice(info, this);
			if (this._currentHappiness == "")
			{
				this.AddHappinessReportText("Content", null);
			}
			this._currentPriceAdjustment = this.LimitAndRoundMultiplier(this._currentPriceAdjustment);
		}

		// Token: 0x06003156 RID: 12630 RVA: 0x005C0874 File Offset: 0x005BEA74
		private float LimitAndRoundMultiplier(float priceAdjustment)
		{
			priceAdjustment = MathHelper.Clamp(priceAdjustment, 0.75f, 1.5f);
			priceAdjustment = (float)Math.Round((double)(priceAdjustment * 100f)) / 100f;
			return priceAdjustment;
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x005C089F File Offset: 0x005BEA9F
		private static string BiomeNameByKey(string biomeNameKey)
		{
			return Language.GetTextValue("TownNPCMoodBiomes." + biomeNameKey);
		}

		// Token: 0x06003158 RID: 12632 RVA: 0x005C08B4 File Offset: 0x005BEAB4
		private void AddHappinessReportText(string textKeyInCategory, object substitutes = null)
		{
			string str = "TownNPCMood_" + NPCID.Search.GetName(this._currentNPCBeingTalkedTo.netID);
			if (this._currentNPCBeingTalkedTo.type == 633 && this._currentNPCBeingTalkedTo.altTexture == 2)
			{
				str += "Transformed";
			}
			string textValueWith = Language.GetTextValueWith(str + "." + textKeyInCategory, substitutes);
			this._currentHappiness = this._currentHappiness + textValueWith + " ";
		}

		// Token: 0x06003159 RID: 12633 RVA: 0x005C0937 File Offset: 0x005BEB37
		public void LikeBiome(string nameKey)
		{
			this.AddHappinessReportText("LikeBiome", new
			{
				BiomeName = ShopHelper.BiomeNameByKey(nameKey)
			});
			this._currentPriceAdjustment *= 0.94f;
		}

		// Token: 0x0600315A RID: 12634 RVA: 0x005C0961 File Offset: 0x005BEB61
		public void LoveBiome(string nameKey)
		{
			this.AddHappinessReportText("LoveBiome", new
			{
				BiomeName = ShopHelper.BiomeNameByKey(nameKey)
			});
			this._currentPriceAdjustment *= 0.88f;
		}

		// Token: 0x0600315B RID: 12635 RVA: 0x005C098B File Offset: 0x005BEB8B
		public void DislikeBiome(string nameKey)
		{
			this.AddHappinessReportText("DislikeBiome", new
			{
				BiomeName = ShopHelper.BiomeNameByKey(nameKey)
			});
			this._currentPriceAdjustment *= 1.06f;
		}

		// Token: 0x0600315C RID: 12636 RVA: 0x005C09B5 File Offset: 0x005BEBB5
		public void HateBiome(string nameKey)
		{
			this.AddHappinessReportText("HateBiome", new
			{
				BiomeName = ShopHelper.BiomeNameByKey(nameKey)
			});
			this._currentPriceAdjustment *= 1.12f;
		}

		// Token: 0x0600315D RID: 12637 RVA: 0x005C09DF File Offset: 0x005BEBDF
		public void LikeNPC(int npcType)
		{
			this.AddHappinessReportText("LikeNPC", new
			{
				NPCName = NPC.GetFullnameByID(npcType)
			});
			this._currentPriceAdjustment *= 0.94f;
		}

		// Token: 0x0600315E RID: 12638 RVA: 0x005C0A09 File Offset: 0x005BEC09
		public void LoveNPCByTypeName(int npcType)
		{
			this.AddHappinessReportText("LoveNPC_" + NPCID.Search.GetName(npcType), new
			{
				NPCName = NPC.GetFullnameByID(npcType)
			});
			this._currentPriceAdjustment *= 0.88f;
		}

		// Token: 0x0600315F RID: 12639 RVA: 0x005C0A43 File Offset: 0x005BEC43
		public void LikePrincess()
		{
			this.AddHappinessReportText("LikeNPC_Princess", new
			{
				NPCName = NPC.GetFullnameByID(663)
			});
			this._currentPriceAdjustment *= 0.94f;
		}

		// Token: 0x06003160 RID: 12640 RVA: 0x005C0A71 File Offset: 0x005BEC71
		public void LoveNPC(int npcType)
		{
			this.AddHappinessReportText("LoveNPC", new
			{
				NPCName = NPC.GetFullnameByID(npcType)
			});
			this._currentPriceAdjustment *= 0.88f;
		}

		// Token: 0x06003161 RID: 12641 RVA: 0x005C0A9B File Offset: 0x005BEC9B
		public void DislikeNPC(int npcType)
		{
			this.AddHappinessReportText("DislikeNPC", new
			{
				NPCName = NPC.GetFullnameByID(npcType)
			});
			this._currentPriceAdjustment *= 1.06f;
		}

		// Token: 0x06003162 RID: 12642 RVA: 0x005C0AC5 File Offset: 0x005BECC5
		public void HateNPC(int npcType)
		{
			this.AddHappinessReportText("HateNPC", new
			{
				NPCName = NPC.GetFullnameByID(npcType)
			});
			this._currentPriceAdjustment *= 1.12f;
		}

		// Token: 0x06003163 RID: 12643 RVA: 0x005C0AF0 File Offset: 0x005BECF0
		private List<NPC> GetNearbyResidentNPCs(NPC npc, out int npcsWithinHouse, out int npcsWithinVillage)
		{
			List<NPC> list = new List<NPC>();
			npcsWithinHouse = 0;
			npcsWithinVillage = 0;
			Vector2 value = new Vector2((float)npc.homeTileX, (float)npc.homeTileY);
			if (npc.homeless)
			{
				value = new Vector2(npc.Center.X / 16f, npc.Center.Y / 16f);
			}
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (i != npc.whoAmI)
				{
					NPC npc2 = Main.npc[i];
					if (npc2.active && npc2.townNPC && !this.IsNotReallyTownNPC(npc2) && !WorldGen.TownManager.CanNPCsLiveWithEachOther_ShopHelper(npc, npc2))
					{
						Vector2 value2 = new Vector2((float)npc2.homeTileX, (float)npc2.homeTileY);
						if (npc2.homeless)
						{
							value2 = npc2.Center / 16f;
						}
						float num = Vector2.Distance(value, value2);
						if (num < 25f)
						{
							list.Add(npc2);
							npcsWithinHouse++;
						}
						else if (num < 120f)
						{
							npcsWithinVillage++;
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06003164 RID: 12644 RVA: 0x005C0C01 File Offset: 0x005BEE01
		private bool RuinMoodIfHomeless(NPC npc)
		{
			if (npc.homeless)
			{
				this.AddHappinessReportText("NoHome", null);
			}
			return npc.homeless;
		}

		// Token: 0x06003165 RID: 12645 RVA: 0x005C0C20 File Offset: 0x005BEE20
		private bool IsFarFromHome(NPC npc)
		{
			Vector2 value = new Vector2((float)npc.homeTileX, (float)npc.homeTileY);
			Vector2 value2 = new Vector2(npc.Center.X / 16f, npc.Center.Y / 16f);
			if (Vector2.Distance(value, value2) > 120f)
			{
				this.AddHappinessReportText("FarFromHome", null);
				return true;
			}
			return false;
		}

		// Token: 0x06003166 RID: 12646 RVA: 0x005C0C88 File Offset: 0x005BEE88
		private bool IsPlayerInEvilBiomes(Player player)
		{
			for (int i = 0; i < this._dangerousBiomes.Length; i++)
			{
				AShoppingBiome ashoppingBiome = this._dangerousBiomes[i];
				if (ashoppingBiome.IsInBiome(player))
				{
					this.AddHappinessReportText("HateBiome", new
					{
						BiomeName = ShopHelper.BiomeNameByKey(ashoppingBiome.NameKey)
					});
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003167 RID: 12647 RVA: 0x005C0CD8 File Offset: 0x005BEED8
		private bool IsNotReallyTownNPC(NPC npc)
		{
			int type = npc.type;
			return type == 37 || type == 368 || type == 453;
		}

		// Token: 0x04006113 RID: 24851
		public const float LowestPossiblePriceMultiplier = 0.75f;

		// Token: 0x04006114 RID: 24852
		public const float MaxHappinessAchievementPriceMultiplier = 0.82f;

		// Token: 0x04006115 RID: 24853
		public const float HighestPossiblePriceMultiplier = 1.5f;

		// Token: 0x04006116 RID: 24854
		private string _currentHappiness;

		// Token: 0x04006117 RID: 24855
		private float _currentPriceAdjustment;

		// Token: 0x04006118 RID: 24856
		private NPC _currentNPCBeingTalkedTo;

		// Token: 0x04006119 RID: 24857
		private Player _currentPlayerTalking;

		// Token: 0x0400611A RID: 24858
		private PersonalityDatabase _database;

		// Token: 0x0400611B RID: 24859
		private AShoppingBiome[] _dangerousBiomes = new AShoppingBiome[]
		{
			new CorruptionBiome(),
			new CrimsonBiome(),
			new DungeonBiome()
		};

		// Token: 0x0400611C RID: 24860
		private const float likeValue = 0.94f;

		// Token: 0x0400611D RID: 24861
		private const float dislikeValue = 1.06f;

		// Token: 0x0400611E RID: 24862
		private const float loveValue = 0.88f;

		// Token: 0x0400611F RID: 24863
		private const float hateValue = 1.12f;
	}
}
