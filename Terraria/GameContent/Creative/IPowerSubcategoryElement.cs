using System;
using Terraria.GameContent.UI.Elements;

namespace Terraria.GameContent.Creative
{
	// Token: 0x020006F1 RID: 1777
	public interface IPowerSubcategoryElement
	{
		// Token: 0x06003847 RID: 14407
		GroupOptionButton<int> GetOptionButton(CreativePowerUIElementRequestInfo info, int optionIndex, int currentOptionIndex);
	}
}
