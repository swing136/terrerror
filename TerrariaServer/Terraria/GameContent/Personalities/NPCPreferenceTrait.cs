using System;

namespace Terraria.GameContent.Personalities
{
	// Token: 0x02000755 RID: 1877
	public class NPCPreferenceTrait : IShopPersonalityTrait
	{
		// Token: 0x06003EF1 RID: 16113 RVA: 0x00632308 File Offset: 0x00630508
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

		// Token: 0x04006CAF RID: 27823
		public AffectionLevel Level;

		// Token: 0x04006CB0 RID: 27824
		public int NpcId;
	}
}
