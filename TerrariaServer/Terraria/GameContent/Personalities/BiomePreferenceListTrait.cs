using System;
using System.Collections;
using System.Collections.Generic;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x02000753 RID: 1875
	public class BiomePreferenceListTrait : IShopPersonalityTrait, IEnumerable<BiomePreferenceListTrait.BiomePreference>, IEnumerable
	{
		// Token: 0x06003EE9 RID: 16105 RVA: 0x006321EA File Offset: 0x006303EA
		public BiomePreferenceListTrait()
		{
			this._preferences = new List<BiomePreferenceListTrait.BiomePreference>();
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x006321FD File Offset: 0x006303FD
		public void Add(BiomePreferenceListTrait.BiomePreference preference)
		{
			this._preferences.Add(preference);
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x0063220B File Offset: 0x0063040B
		public void Add(AffectionLevel level, AShoppingBiome biome)
		{
			this._preferences.Add(new BiomePreferenceListTrait.BiomePreference(level, biome));
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x00632220 File Offset: 0x00630420
		public void ModifyShopPrice(HelperInfo info, ShopHelper shopHelperInstance)
		{
			BiomePreferenceListTrait.BiomePreference biomePreference = null;
			for (int i = 0; i < this._preferences.Count; i++)
			{
				BiomePreferenceListTrait.BiomePreference biomePreference2 = this._preferences[i];
				if (biomePreference2.Biome.IsInBiome(info.player) && (biomePreference == null || biomePreference.Affection < biomePreference2.Affection))
				{
					biomePreference = biomePreference2;
				}
			}
			if (biomePreference != null)
			{
				this.ApplyPreference(biomePreference, info, shopHelperInstance);
			}
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x00632284 File Offset: 0x00630484
		private void ApplyPreference(BiomePreferenceListTrait.BiomePreference preference, HelperInfo info, ShopHelper shopHelperInstance)
		{
			string nameKey = preference.Biome.NameKey;
			AffectionLevel affection = preference.Affection;
			if (affection <= AffectionLevel.Dislike)
			{
				if (affection != AffectionLevel.Hate)
				{
					if (affection != AffectionLevel.Dislike)
					{
						return;
					}
					shopHelperInstance.DislikeBiome(nameKey);
					return;
				}
				else
				{
					shopHelperInstance.HateBiome(nameKey);
				}
			}
			else
			{
				if (affection == AffectionLevel.Like)
				{
					shopHelperInstance.LikeBiome(nameKey);
					return;
				}
				if (affection == AffectionLevel.Love)
				{
					shopHelperInstance.LoveBiome(nameKey);
					return;
				}
			}
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x006322DD File Offset: 0x006304DD
		public IEnumerator<BiomePreferenceListTrait.BiomePreference> GetEnumerator()
		{
			return this._preferences.GetEnumerator();
		}

		// Token: 0x06003EEF RID: 16111 RVA: 0x006322DD File Offset: 0x006304DD
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._preferences.GetEnumerator();
		}

		// Token: 0x04006CAC RID: 27820
		private List<BiomePreferenceListTrait.BiomePreference> _preferences;

		// Token: 0x02000754 RID: 1876
		public class BiomePreference
		{
			// Token: 0x06003EF0 RID: 16112 RVA: 0x006322EF File Offset: 0x006304EF
			public BiomePreference(AffectionLevel affection, AShoppingBiome biome)
			{
				this.Affection = affection;
				this.Biome = biome;
			}

			// Token: 0x04006CAD RID: 27821
			public AffectionLevel Affection;

			// Token: 0x04006CAE RID: 27822
			public AShoppingBiome Biome;
		}
	}
}
