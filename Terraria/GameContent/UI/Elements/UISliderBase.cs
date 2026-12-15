using System;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000871 RID: 2161
	public class UISliderBase : UIElement
	{
		// Token: 0x06004355 RID: 17237 RVA: 0x006454EC File Offset: 0x006436EC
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

		// Token: 0x06004356 RID: 17238 RVA: 0x00645511 File Offset: 0x00643711
		public static void EscapeElements()
		{
			UISliderBase.CurrentLockedSlider = null;
			UISliderBase.CurrentAimedSlider = null;
		}

		// Token: 0x04006E6D RID: 28269
		internal const int UsageLevel_NotSelected = 0;

		// Token: 0x04006E6E RID: 28270
		internal const int UsageLevel_SelectedAndLocked = 1;

		// Token: 0x04006E6F RID: 28271
		internal const int UsageLevel_OtherElementIsLocked = 2;

		// Token: 0x04006E70 RID: 28272
		public static UIElement CurrentLockedSlider;

		// Token: 0x04006E71 RID: 28273
		public static UIElement CurrentAimedSlider;
	}
}
