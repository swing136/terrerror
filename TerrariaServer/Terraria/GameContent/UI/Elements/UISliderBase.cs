using System;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000694 RID: 1684
	public class UISliderBase : UIElement
	{
		// Token: 0x06003B26 RID: 15142 RVA: 0x00617258 File Offset: 0x00615458
		internal int GetUsageLevel()
		{
			int result = 0;
			if (UISliderBase.CurrentLockedSlider == this)
			{
				result = 1;
			}
			else if (UISliderBase.CurrentLockedSlider != null)
			{
				result = 2;
			}
			return result;
		}

		// Token: 0x06003B27 RID: 15143 RVA: 0x0061727D File Offset: 0x0061547D
		public static void EscapeElements()
		{
			UISliderBase.CurrentLockedSlider = null;
			UISliderBase.CurrentAimedSlider = null;
		}

		// Token: 0x040069F1 RID: 27121
		internal const int UsageLevel_NotSelected = 0;

		// Token: 0x040069F2 RID: 27122
		internal const int UsageLevel_SelectedAndLocked = 1;

		// Token: 0x040069F3 RID: 27123
		internal const int UsageLevel_OtherElementIsLocked = 2;

		// Token: 0x040069F4 RID: 27124
		public static UIElement CurrentLockedSlider;

		// Token: 0x040069F5 RID: 27125
		public static UIElement CurrentAimedSlider;
	}
}
