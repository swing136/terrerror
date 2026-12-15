using System;

namespace Terraria.UI
{
	// Token: 0x02000241 RID: 577
	public class UIEvent
	{
		// Token: 0x06001E8F RID: 7823 RVA: 0x00520327 File Offset: 0x0051E527
		public UIEvent(UIElement target)
		{
			this.Target = target;
		}

		// Token: 0x040018C5 RID: 6341
		public readonly UIElement Target;
	}
}
