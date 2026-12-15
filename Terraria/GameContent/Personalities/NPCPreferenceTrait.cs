using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x020008B0 RID: 2224
	public class NPCPreferenceTrait : IShopPersonalityTrait
	{
		// Token: 0x06004551 RID: 17745 RVA: 0x00653DCC File Offset: 0x00651FCC
		public void ModifyShopPrice(HelperInfo info, ShopHelper shopHelperInstance)
		{
			if (!info.nearbyNPCsByType[this.NpcId])
			{
				return;
			}
			AffectionLevel level = this.Level;
			if (level <= AffectionLevel.Dislike)
			{
				if (level != AffectionLevel.Hate)
				{
					if (level != AffectionLevel.Dislike)
					{
						return;
					}
					shopHelperInstance.DislikeNPC(this.NpcId);
					return;
				}
				else
				{
					shopHelperInstance.HateNPC(this.NpcId);
				}
			}
			else
			{
				if (level == AffectionLevel.Like)
				{
					shopHelperInstance.LikeNPC(this.NpcId);
					return;
				}
				if (level == AffectionLevel.Love)
				{
					shopHelperInstance.LoveNPC(this.NpcId);
					return;
				}
			}
		}

		// Token: 0x04006FC3 RID: 28611
		public AffectionLevel Level;

		// Token: 0x04006FC4 RID: 28612
		public int NpcId;
	}
}
