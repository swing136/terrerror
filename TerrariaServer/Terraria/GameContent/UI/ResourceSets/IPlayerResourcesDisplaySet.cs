using System;
using Terraria.DataStructures;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x0200064C RID: 1612
	public interface IPlayerResourcesDisplaySet : IConfigKeyHolder
	{
		// Token: 0x0600394D RID: 14669
		void Draw();

		// Token: 0x0600394E RID: 14670
		void TryToHover();
	}
}
