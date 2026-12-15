using System;
using System.Collections.Generic;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x02000756 RID: 1878
	public class PersonalityDatabase
	{
		// Token: 0x06003EF3 RID: 16115 RVA: 0x00632379 File Offset: 0x00630579
		public PersonalityDatabase()
		{
			this._personalityProfiles = new Dictionary<int, PersonalityProfile>();
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x00632397 File Offset: 0x00630597
		public void Register(int npcId, IShopPersonalityTrait trait)
		{
			if (!this._personalityProfiles.ContainsKey(npcId))
			{
				this._personalityProfiles[npcId] = new PersonalityProfile();
			}
			this._personalityProfiles[npcId].ShopModifiers.Add(trait);
		}

		// Token: 0x06003EF5 RID: 16117 RVA: 0x006323D0 File Offset: 0x006305D0
		public void Register(IShopPersonalityTrait trait, params int[] npcIds)
		{
			for (int i = 0; i < npcIds.Length; i++)
			{
				this.Register(trait, new int[]
				{
					npcIds[i]
				});
			}
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x00632400 File Offset: 0x00630600
		public PersonalityProfile GetByNPCID(int npcId)
		{
			PersonalityProfile result;
			if (this._personalityProfiles.TryGetValue(npcId, out result))
			{
				return result;
			}
			return this._trashEntry;
		}

		// Token: 0x04006CB1 RID: 27825
		private Dictionary<int, PersonalityProfile> _personalityProfiles;

		// Token: 0x04006CB2 RID: 27826
		private PersonalityProfile _trashEntry = new PersonalityProfile();
	}
}
