using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200065A RID: 1626
	public interface IGroupOptionButton
	{
		// Token: 0x0600399C RID: 14748
		void SetColorsBasedOnSelectionState(Color pickedColor, Color unpickedColor, float opacityPicked, float opacityNotPicked);

		// Token: 0x0600399D RID: 14749
		void SetBorderColor(Color color);
	}
}
