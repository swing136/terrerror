using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent
{
	// Token: 0x02000561 RID: 1377
	public interface ITownNPCProfile
	{
		// Token: 0x06003169 RID: 12649
		int RollVariation();

		// Token: 0x0600316A RID: 12650
		string GetNameForVariant(NPC npc);

		// Token: 0x0600316B RID: 12651
		Asset<Texture2D> GetTextureNPCShouldUse(NPC npc);

		// Token: 0x0600316C RID: 12652
		int GetHeadTextureIndex(NPC npc);
	}
}
