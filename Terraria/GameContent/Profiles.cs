using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x0200057A RID: 1402
	public class Profiles
	{
		// Token: 0x0200057B RID: 1403
		public class StackedNPCProfile : ITownNPCProfile
		{
			// Token: 0x060031C2 RID: 12738 RVA: 0x005CA8A7 File Offset: 0x005C8AA7
			public StackedNPCProfile(params ITownNPCProfile[] profilesInOrderOfVariants)
			{
				this._profiles = profilesInOrderOfVariants;
			}

			// Token: 0x060031C3 RID: 12739 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public int RollVariation()
			{
				return 0;
			}

			// Token: 0x060031C4 RID: 12740 RVA: 0x005CA8B8 File Offset: 0x005C8AB8
			public string GetNameForVariant(NPC npc)
			{
				int num = 0;
				if (this._profiles.IndexInRange(npc.townNpcVariationIndex))
				{
					num = npc.townNpcVariationIndex;
				}
				return this._profiles[num].GetNameForVariant(npc);
			}

			// Token: 0x060031C5 RID: 12741 RVA: 0x005CA8F0 File Offset: 0x005C8AF0
			public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
			{
				int num = 0;
				if (this._profiles.IndexInRange(npc.townNpcVariationIndex))
				{
					num = npc.townNpcVariationIndex;
				}
				return this._profiles[num].GetTextureNPCShouldUse(npc);
			}

			// Token: 0x060031C6 RID: 12742 RVA: 0x005CA928 File Offset: 0x005C8B28
			public int GetHeadTextureIndex(NPC npc)
			{
				int num = 0;
				if (this._profiles.IndexInRange(npc.townNpcVariationIndex))
				{
					num = npc.townNpcVariationIndex;
				}
				return this._profiles[num].GetHeadTextureIndex(npc);
			}

			// Token: 0x04006157 RID: 24919
			internal ITownNPCProfile[] _profiles;
		}

		// Token: 0x0200057C RID: 1404
		public class LegacyNPCProfile : ITownNPCProfile
		{
			// Token: 0x060031C7 RID: 12743 RVA: 0x005CA960 File Offset: 0x005C8B60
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

			// Token: 0x060031C8 RID: 12744 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public int RollVariation()
			{
				return 0;
			}

			// Token: 0x060031C9 RID: 12745 RVA: 0x005CA9E6 File Offset: 0x005C8BE6
			public string GetNameForVariant(NPC npc)
			{
				return NPC.getNewNPCName(npc.type);
			}

			// Token: 0x060031CA RID: 12746 RVA: 0x005CA9F3 File Offset: 0x005C8BF3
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

			// Token: 0x060031CB RID: 12747 RVA: 0x005CAA22 File Offset: 0x005C8C22
			public int GetHeadTextureIndex(NPC npc)
			{
				return this._defaultVariationHeadIndex;
			}

			// Token: 0x04006158 RID: 24920
			private string _rootFilePath;

			// Token: 0x04006159 RID: 24921
			private int _defaultVariationHeadIndex;

			// Token: 0x0400615A RID: 24922
			internal Asset<Texture2D> _defaultNoAlt;

			// Token: 0x0400615B RID: 24923
			internal Asset<Texture2D> _defaultParty;
		}

		// Token: 0x0200057D RID: 1405
		public class TransformableNPCProfile : ITownNPCProfile
		{
			// Token: 0x060031CC RID: 12748 RVA: 0x005CAA2C File Offset: 0x005C8C2C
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

			// Token: 0x060031CD RID: 12749 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public int RollVariation()
			{
				return 0;
			}

			// Token: 0x060031CE RID: 12750 RVA: 0x005CA9E6 File Offset: 0x005C8BE6
			public string GetNameForVariant(NPC npc)
			{
				return NPC.getNewNPCName(npc.type);
			}

			// Token: 0x060031CF RID: 12751 RVA: 0x005CAAAC File Offset: 0x005C8CAC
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

			// Token: 0x060031D0 RID: 12752 RVA: 0x005CAAEB File Offset: 0x005C8CEB
			public int GetHeadTextureIndex(NPC npc)
			{
				return this._defaultVariationHeadIndex;
			}

			// Token: 0x0400615C RID: 24924
			private string _rootFilePath;

			// Token: 0x0400615D RID: 24925
			private int _defaultVariationHeadIndex;

			// Token: 0x0400615E RID: 24926
			internal Asset<Texture2D> _defaultNoAlt;

			// Token: 0x0400615F RID: 24927
			internal Asset<Texture2D> _defaultTransformed;

			// Token: 0x04006160 RID: 24928
			internal Asset<Texture2D> _defaultCredits;
		}

		// Token: 0x0200057E RID: 1406
		public class VariantNPCProfile : ITownNPCProfile
		{
			// Token: 0x060031D1 RID: 12753 RVA: 0x005CAAF4 File Offset: 0x005C8CF4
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

			// Token: 0x060031D2 RID: 12754 RVA: 0x005CAB7C File Offset: 0x005C8D7C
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

			// Token: 0x060031D3 RID: 12755 RVA: 0x005CABD4 File Offset: 0x005C8DD4
			public int RollVariation()
			{
				return Main.rand.Next(this._variants.Length);
			}

			// Token: 0x060031D4 RID: 12756 RVA: 0x005CABE8 File Offset: 0x005C8DE8
			public string GetNameForVariant(NPC npc)
			{
				return Language.RandomFromCategory(this._npcBaseName + "Names_" + this._variants[npc.townNpcVariationIndex], WorldGen.genRand).Value;
			}

			// Token: 0x060031D5 RID: 12757 RVA: 0x005CAC18 File Offset: 0x005C8E18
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

			// Token: 0x060031D6 RID: 12758 RVA: 0x005CAC9C File Offset: 0x005C8E9C
			public int GetHeadTextureIndex(NPC npc)
			{
				return this._variantHeadIDs[npc.townNpcVariationIndex];
			}

			// Token: 0x04006161 RID: 24929
			private string _rootFilePath;

			// Token: 0x04006162 RID: 24930
			private string _npcBaseName;

			// Token: 0x04006163 RID: 24931
			private int[] _variantHeadIDs;

			// Token: 0x04006164 RID: 24932
			private string[] _variants;

			// Token: 0x04006165 RID: 24933
			internal Dictionary<string, Asset<Texture2D>> _variantTextures = new Dictionary<string, Asset<Texture2D>>();
		}
	}
}
