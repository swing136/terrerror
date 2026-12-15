using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x02000556 RID: 1366
	public class ShopHelper
	{
		// Token: 0x060030FD RID: 12541 RVA: 0x005BBC34 File Offset: 0x005B9E34
		public ShopHelper()
		{
			this._database = new PersonalityDatabase();
			new PersonalityDatabasePopulator().Populate(this._database);
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x005BBC88 File Offset: 0x005B9E88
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

		// Token: 0x060030FF RID: 12543 RVA: 0x005BBCE8 File Offset: 0x005B9EE8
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

		// Token: 0x06003100 RID: 12544 RVA: 0x005BBD5C File Offset: 0x005B9F5C
		private float GetTravelingMerchantPrices(NPC npc)
		{
			Vector2 value = npc.Center / 16f;
			Vector2 value2 = new Vector2((float)Main.spawnTileX, (float)Main.spawnTileY);
			float num = Vector2.Distance(value, value2) / (float)(Main.maxTilesX / 2);
			num = 1.5f - num;
			return (2f + num) / 3f;
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x005BBDB4 File Offset: 0x005B9FB4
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

		// Token: 0x06003102 RID: 12546 RVA: 0x005BC040 File Offset: 0x005BA240
		private float LimitAndRoundMultiplier(float priceAdjustment)
		{
			priceAdjustment = MathHelper.Clamp(priceAdjustment, 0.75f, 1.5f);
			priceAdjustment = (float)Math.Round((double)(priceAdjustment * 100f)) / 100f;
			return priceAdjustment;
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x005BC06B File Offset: 0x005BA26B
		private static string BiomeNameByKey(string biomeNameKey)
		{
			return Language.GetTextValue("TownNPCMoodBiomes." + biomeNameKey);
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x005BC080 File Offset: 0x005BA280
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

		// Token: 0x06003105 RID: 12549 RVA: 0x005BC103 File Offset: 0x005BA303
		public void LikeBiome(string nameKey)
		{
			this.AddHappinessReportText("LikeBiome", new
			{
				BiomeName = ShopHelper.BiomeNameByKey(nameKey)
			});
			this._currentPriceAdjustment *= 0.94f;
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x005BC12D File Offset: 0x005BA32D
		public void LoveBiome(string nameKey)
		{
			this.AddHappinessReportText("LoveBiome", new
			{
				BiomeName = ShopHelper.BiomeNameByKey(nameKey)
			});
			this._currentPriceAdjustment *= 0.88f;
		}

		// Token: 0x06003107 RID: 12551 RVA: 0x005BC157 File Offset: 0x005BA357
		public void DislikeBiome(string nameKey)
		{
			this.AddHappinessReportText("DislikeBiome", new
			{
				BiomeName = ShopHelper.BiomeNameByKey(nameKey)
			});
			this._currentPriceAdjustment *= 1.06f;
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x005BC181 File Offset: 0x005BA381
		public void HateBiome(string nameKey)
		{
			this.AddHappinessReportText("HateBiome", new
			{
				BiomeName = ShopHelper.BiomeNameByKey(nameKey)
			});
			this._currentPriceAdjustment *= 1.12f;
		}

		// Token: 0x06003109 RID: 12553 RVA: 0x005BC1AB File Offset: 0x005BA3AB
		public void LikeNPC(int npcType)
		{
			this.AddHappinessReportText("LikeNPC", new
			{
				NPCName = NPC.GetFullnameByID(npcType)
			});
			this._currentPriceAdjustment *= 0.94f;
		}

		// Token: 0x0600310A RID: 12554 RVA: 0x005BC1D5 File Offset: 0x005BA3D5
		public void LoveNPCByTypeName(int npcType)
		{
			this.AddHappinessReportText("LoveNPC_" + NPCID.Search.GetName(npcType), new
			{
				NPCName = NPC.GetFullnameByID(npcType)
			});
			this._currentPriceAdjustment *= 0.88f;
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x005BC20F File Offset: 0x005BA40F
		public void LikePrincess()
		{
			this.AddHappinessReportText("LikeNPC_Princess", new
			{
				NPCName = NPC.GetFullnameByID(663)
			});
			this._currentPriceAdjustment *= 0.94f;
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x005BC23D File Offset: 0x005BA43D
		public void LoveNPC(int npcType)
		{
			this.AddHappinessReportText("LoveNPC", new
			{
				NPCName = NPC.GetFullnameByID(npcType)
			});
			this._currentPriceAdjustment *= 0.88f;
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x005BC267 File Offset: 0x005BA467
		public void DislikeNPC(int npcType)
		{
			this.AddHappinessReportText("DislikeNPC", new
			{
				NPCName = NPC.GetFullnameByID(npcType)
			});
			this._currentPriceAdjustment *= 1.06f;
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x005BC291 File Offset: 0x005BA491
		public void HateNPC(int npcType)
		{
			this.AddHappinessReportText("HateNPC", new
			{
				NPCName = NPC.GetFullnameByID(npcType)
			});
			this._currentPriceAdjustment *= 1.12f;
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x005BC2BC File Offset: 0x005BA4BC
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

		// Token: 0x06003110 RID: 12560 RVA: 0x005BC3CD File Offset: 0x005BA5CD
		private bool RuinMoodIfHomeless(NPC npc)
		{
			if (npc.homeless)
			{
				this.AddHappinessReportText("NoHome", null);
			}
			return npc.homeless;
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x005BC3EC File Offset: 0x005BA5EC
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

		// Token: 0x06003112 RID: 12562 RVA: 0x005BC454 File Offset: 0x005BA654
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

		// Token: 0x06003113 RID: 12563 RVA: 0x005BC4A4 File Offset: 0x005BA6A4
		private bool IsNotReallyTownNPC(NPC npc)
		{
			int type = npc.type;
			return type == 37 || type == 368 || type == 453;
		}

		// Token: 0x04006093 RID: 24723
		public const float LowestPossiblePriceMultiplier = 0.75f;

		// Token: 0x04006094 RID: 24724
		public const float MaxHappinessAchievementPriceMultiplier = 0.82f;

		// Token: 0x04006095 RID: 24725
		public const float HighestPossiblePriceMultiplier = 1.5f;

		// Token: 0x04006096 RID: 24726
		private string _currentHappiness;

		// Token: 0x04006097 RID: 24727
		private float _currentPriceAdjustment;

		// Token: 0x04006098 RID: 24728
		private NPC _currentNPCBeingTalkedTo;

		// Token: 0x04006099 RID: 24729
		private Player _currentPlayerTalking;

		// Token: 0x0400609A RID: 24730
		private PersonalityDatabase _database;

		// Token: 0x0400609B RID: 24731
		private AShoppingBiome[] _dangerousBiomes = new AShoppingBiome[]
		{
			new CorruptionBiome(),
			new CrimsonBiome(),
			new DungeonBiome()
		};

		// Token: 0x0400609C RID: 24732
		private const float likeValue = 0.94f;

		// Token: 0x0400609D RID: 24733
		private const float dislikeValue = 1.06f;

		// Token: 0x0400609E RID: 24734
		private const float loveValue = 0.88f;

		// Token: 0x0400609F RID: 24735
		private const float hateValue = 1.12f;
	}
}
