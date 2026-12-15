using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent
{
	// Token: 0x02000579 RID: 1401
	public interface ITownNPCProfile
	{
		// Token: 0x060031BD RID: 12733
		int RollVariation();

		// Token: 0x060031BE RID: 12734
		string GetNameForVariant(NPC npc);

		// Token: 0x060031BF RID: 12735
		Asset<Texture2D> GetTextureNPCShouldUse(NPC npc);

		// Token: 0x060031C0 RID: 12736
		int GetHeadTextureIndex(NPC npc);
	}
}
