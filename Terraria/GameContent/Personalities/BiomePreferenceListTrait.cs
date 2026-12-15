using System;
using System.Collections;
using System.Collections.Generic;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008AE RID: 2222
	public class BiomePreferenceListTrait : IShopPersonalityTrait, IEnumerable<BiomePreferenceListTrait.BiomePreference>, IEnumerable
	{
		// Token: 0x06004549 RID: 17737 RVA: 0x00653CAE File Offset: 0x00651EAE
		public BiomePreferenceListTrait()
		{
			this._preferences = new List<BiomePreferenceListTrait.BiomePreference>();
		}

		// Token: 0x0600454A RID: 17738 RVA: 0x00653CC1 File Offset: 0x00651EC1
		public void Add(BiomePreferenceListTrait.BiomePreference preference)
		{
			this._preferences.Add(preference);
		}

		// Token: 0x0600454B RID: 17739 RVA: 0x00653CCF File Offset: 0x00651ECF
		public void Add(AffectionLevel level, AShoppingBiome biome)
		{
			this._preferences.Add(new BiomePreferenceListTrait.BiomePreference(level, biome));
		}

		// Token: 0x0600454C RID: 17740 RVA: 0x00653CE4 File Offset: 0x00651EE4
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

		// Token: 0x0600454D RID: 17741 RVA: 0x00653D48 File Offset: 0x00651F48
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

		// Token: 0x0600454E RID: 17742 RVA: 0x00653DA1 File Offset: 0x00651FA1
		public IEnumerator<BiomePreferenceListTrait.BiomePreference> GetEnumerator()
		{
			return this._preferences.GetEnumerator();
		}

		// Token: 0x0600454F RID: 17743 RVA: 0x00653DA1 File Offset: 0x00651FA1
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._preferences.GetEnumerator();
		}

		// Token: 0x04006FC0 RID: 28608
		private List<BiomePreferenceListTrait.BiomePreference> _preferences;

		// Token: 0x020008AF RID: 2223
		public class BiomePreference
		{
			// Token: 0x06004550 RID: 17744 RVA: 0x00653DB3 File Offset: 0x00651FB3
			public BiomePreference(AffectionLevel affection, AShoppingBiome biome)
			{
				this.Affection = affection;
				this.Biome = biome;
			}

			// Token: 0x04006FC1 RID: 28609
			public AffectionLevel Affection;

			// Token: 0x04006FC2 RID: 28610
			public AShoppingBiome Biome;
		}
	}
}
