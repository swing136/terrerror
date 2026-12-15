using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x02000562 RID: 1378
	public class Profiles
	{
		// Token: 0x02000563 RID: 1379
		public class StackedNPCProfile : ITownNPCProfile
		{
			// Token: 0x0600316E RID: 12654 RVA: 0x005C6073 File Offset: 0x005C4273
			public StackedNPCProfile(params ITownNPCProfile[] profilesInOrderOfVariants)
			{
				this._profiles = profilesInOrderOfVariants;
			}

			// Token: 0x0600316F RID: 12655 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public int RollVariation()
			{
				return 0;
			}

			// Token: 0x06003170 RID: 12656 RVA: 0x005C6084 File Offset: 0x005C4284
			public string GetNameForVariant(NPC npc)
			{
				int num = 0;
				if (this._profiles.IndexInRange(npc.townNpcVariationIndex))
				{
					num = npc.townNpcVariationIndex;
				}
				return this._profiles[num].GetNameForVariant(npc);
			}

			// Token: 0x06003171 RID: 12657 RVA: 0x005C60BC File Offset: 0x005C42BC
			public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
			{
				int num = 0;
				if (this._profiles.IndexInRange(npc.townNpcVariationIndex))
				{
					num = npc.townNpcVariationIndex;
				}
				return this._profiles[num].GetTextureNPCShouldUse(npc);
			}

			// Token: 0x06003172 RID: 12658 RVA: 0x005C60F4 File Offset: 0x005C42F4
			public int GetHeadTextureIndex(NPC npc)
			{
				int num = 0;
				if (this._profiles.IndexInRange(npc.townNpcVariationIndex))
				{
					num = npc.townNpcVariationIndex;
				}
				return this._profiles[num].GetHeadTextureIndex(npc);
			}

			// Token: 0x040060D7 RID: 24791
			internal ITownNPCProfile[] _profiles;
		}

		// Token: 0x02000564 RID: 1380
		public class LegacyNPCProfile : ITownNPCProfile
		{
			// Token: 0x06003173 RID: 12659 RVA: 0x005C612C File Offset: 0x005C432C
			public LegacyNPCProfile(string npcFileTitleFilePath, int defaultHeadIndex, bool includeDefault = true, bool uniquePartyTexture = true)
			{
				this._rootFilePath = npcFileTitleFilePath;
				this._defaultVariationHeadIndex = defaultHeadIndex;
				if (Main.dedServ)
				{
					return;
				}
				this._defaultNoAlt = Main.Assets.Request<Texture2D>(npcFileTitleFilePath + (includeDefault ? "_Default" : ""), 0);
				if (uniquePartyTexture)
				{
					this._defaultParty = Main.Assets.Request<Texture2D>(npcFileTitleFilePath + (includeDefault ? "_Default_Party" : "_Party"), 0);
					return;
				}
				this._defaultParty = this._defaultNoAlt;
			}

			// Token: 0x06003174 RID: 12660 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public int RollVariation()
			{
				return 0;
			}

			// Token: 0x06003175 RID: 12661 RVA: 0x005C61B2 File Offset: 0x005C43B2
			public string GetNameForVariant(NPC npc)
			{
				return NPC.getNewNPCName(npc.type);
			}

			// Token: 0x06003176 RID: 12662 RVA: 0x005C61BF File Offset: 0x005C43BF
			public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
			{
				if (npc.IsABestiaryIconDummy && !npc.ForcePartyHatOn)
				{
					return this._defaultNoAlt;
				}
				if (npc.altTexture == 1)
				{
					return this._defaultParty;
				}
				return this._defaultNoAlt;
			}

			// Token: 0x06003177 RID: 12663 RVA: 0x005C61EE File Offset: 0x005C43EE
			public int GetHeadTextureIndex(NPC npc)
			{
				return this._defaultVariationHeadIndex;
			}

			// Token: 0x040060D8 RID: 24792
			private string _rootFilePath;

			// Token: 0x040060D9 RID: 24793
			private int _defaultVariationHeadIndex;

			// Token: 0x040060DA RID: 24794
			internal Asset<Texture2D> _defaultNoAlt;

			// Token: 0x040060DB RID: 24795
			internal Asset<Texture2D> _defaultParty;
		}

		// Token: 0x02000565 RID: 1381
		public class TransformableNPCProfile : ITownNPCProfile
		{
			// Token: 0x06003178 RID: 12664 RVA: 0x005C61F8 File Offset: 0x005C43F8
			public TransformableNPCProfile(string npcFileTitleFilePath, int defaultHeadIndex, bool includeCredits = true)
			{
				this._rootFilePath = npcFileTitleFilePath;
				this._defaultVariationHeadIndex = defaultHeadIndex;
				if (Main.dedServ)
				{
					return;
				}
				this._defaultNoAlt = Main.Assets.Request<Texture2D>(npcFileTitleFilePath + "_Default", 0);
				this._defaultTransformed = Main.Assets.Request<Texture2D>(npcFileTitleFilePath + "_Default_Transformed", 0);
				if (includeCredits)
				{
					this._defaultCredits = Main.Assets.Request<Texture2D>(npcFileTitleFilePath + "_Default_Credits", 0);
				}
			}

			// Token: 0x06003179 RID: 12665 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public int RollVariation()
			{
				return 0;
			}

			// Token: 0x0600317A RID: 12666 RVA: 0x005C61B2 File Offset: 0x005C43B2
			public string GetNameForVariant(NPC npc)
			{
				return NPC.getNewNPCName(npc.type);
			}

			// Token: 0x0600317B RID: 12667 RVA: 0x005C6278 File Offset: 0x005C4478
			public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
			{
				if (npc.altTexture == 3 && this._defaultCredits != null)
				{
					return this._defaultCredits;
				}
				if (npc.IsABestiaryIconDummy)
				{
					return this._defaultNoAlt;
				}
				if (npc.altTexture == 2)
				{
					return this._defaultTransformed;
				}
				return this._defaultNoAlt;
			}

			// Token: 0x0600317C RID: 12668 RVA: 0x005C62B7 File Offset: 0x005C44B7
			public int GetHeadTextureIndex(NPC npc)
			{
				return this._defaultVariationHeadIndex;
			}

			// Token: 0x040060DC RID: 24796
			private string _rootFilePath;

			// Token: 0x040060DD RID: 24797
			private int _defaultVariationHeadIndex;

			// Token: 0x040060DE RID: 24798
			internal Asset<Texture2D> _defaultNoAlt;

			// Token: 0x040060DF RID: 24799
			internal Asset<Texture2D> _defaultTransformed;

			// Token: 0x040060E0 RID: 24800
			internal Asset<Texture2D> _defaultCredits;
		}

		// Token: 0x02000566 RID: 1382
		public class VariantNPCProfile : ITownNPCProfile
		{
			// Token: 0x0600317D RID: 12669 RVA: 0x005C62C0 File Offset: 0x005C44C0
			public VariantNPCProfile(string npcFileTitleFilePath, string npcBaseName, int[] variantHeadIds, params string[] variantTextureNames)
			{
				this._rootFilePath = npcFileTitleFilePath;
				this._npcBaseName = npcBaseName;
				this._variantHeadIDs = variantHeadIds;
				this._variants = variantTextureNames;
				foreach (string str in this._variants)
				{
					string text = this._rootFilePath + "_" + str;
					if (!Main.dedServ)
					{
						this._variantTextures[text] = Main.Assets.Request<Texture2D>(text, 0);
					}
				}
			}

			// Token: 0x0600317E RID: 12670 RVA: 0x005C6348 File Offset: 0x005C4548
			public Profiles.VariantNPCProfile SetPartyTextures(params string[] variantTextureNames)
			{
				foreach (string str in variantTextureNames)
				{
					string text = this._rootFilePath + "_" + str + "_Party";
					if (!Main.dedServ)
					{
						this._variantTextures[text] = Main.Assets.Request<Texture2D>(text, 0);
					}
				}
				return this;
			}

			// Token: 0x0600317F RID: 12671 RVA: 0x005C63A0 File Offset: 0x005C45A0
			public int RollVariation()
			{
				return Main.rand.Next(this._variants.Length);
			}

			// Token: 0x06003180 RID: 12672 RVA: 0x005C63B4 File Offset: 0x005C45B4
			public string GetNameForVariant(NPC npc)
			{
				return Language.RandomFromCategory(this._npcBaseName + "Names_" + this._variants[npc.townNpcVariationIndex], WorldGen.genRand).Value;
			}

			// Token: 0x06003181 RID: 12673 RVA: 0x005C63E4 File Offset: 0x005C45E4
			public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
			{
				string text = this._rootFilePath + "_" + this._variants[npc.townNpcVariationIndex];
				if (npc.IsABestiaryIconDummy)
				{
					return this._variantTextures[text];
				}
				if (npc.altTexture == 1 && this._variantTextures.ContainsKey(text + "_Party"))
				{
					return this._variantTextures[text + "_Party"];
				}
				return this._variantTextures[text];
			}

			// Token: 0x06003182 RID: 12674 RVA: 0x005C6468 File Offset: 0x005C4668
			public int GetHeadTextureIndex(NPC npc)
			{
				return this._variantHeadIDs[npc.townNpcVariationIndex];
			}

			// Token: 0x040060E1 RID: 24801
			private string _rootFilePath;

			// Token: 0x040060E2 RID: 24802
			private string _npcBaseName;

			// Token: 0x040060E3 RID: 24803
			private int[] _variantHeadIDs;

			// Token: 0x040060E4 RID: 24804
			private string[] _variants;

			// Token: 0x040060E5 RID: 24805
			internal Dictionary<string, Asset<Texture2D>> _variantTextures = new Dictionary<string, Asset<Texture2D>>();
		}
	}
}
