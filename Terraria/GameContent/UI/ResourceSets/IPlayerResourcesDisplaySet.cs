using System;
using Terraria.DataStructures;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x02000833 RID: 2099
	public interface IPlayerResourcesDisplaySet : IConfigKeyHolder
	{
		// Token: 0x060041AB RID: 16811
		void Draw();

		// Token: 0x060041AC RID: 16812
		void TryToHover();
	}
}
