using System;
using System.Collections.Generic;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008B1 RID: 2225
	public class PersonalityDatabase
	{
		// Token: 0x06004553 RID: 17747 RVA: 0x00653E3D File Offset: 0x0065203D
		public PersonalityDatabase()
		{
			this._personalityProfiles = new Dictionary<int, PersonalityProfile>();
		}

		// Token: 0x06004554 RID: 17748 RVA: 0x00653E5B File Offset: 0x0065205B
		public void Register(int npcId, IShopPersonalityTrait trait)
		{
			if (!this._personalityProfiles.ContainsKey(npcId))
			{
				this._personalityProfiles[npcId] = new PersonalityProfile();
			}
			this._personalityProfiles[npcId].ShopModifiers.Add(trait);
		}

		// Token: 0x06004555 RID: 17749 RVA: 0x00653E94 File Offset: 0x00652094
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

		// Token: 0x06004556 RID: 17750 RVA: 0x00653EC4 File Offset: 0x006520C4
		public PersonalityProfile GetByNPCID(int npcId)
		{
			PersonalityProfile result;
			if (this._personalityProfiles.TryGetValue(npcId, out result))
			{
				return result;
			}
			return this._trashEntry;
		}

		// Token: 0x04006FC5 RID: 28613
		private Dictionary<int, PersonalityProfile> _personalityProfiles;

		// Token: 0x04006FC6 RID: 28614
		private PersonalityProfile _trashEntry = new PersonalityProfile();
	}
}
