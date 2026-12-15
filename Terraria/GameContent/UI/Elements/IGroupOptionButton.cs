using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000869 RID: 2153
	public interface IGroupOptionButton
	{
		// Token: 0x06004311 RID: 17169
		void SetColorsBasedOnSelectionState(Color pickedColor, Color unpickedColor, float opacityPicked, float opacityNotPicked);

		// Token: 0x06004312 RID: 17170
		void SetBorderColor(Color color);
	}
}
