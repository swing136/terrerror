using System;

namespace Terraria.UI
{
	// Token: 0x02000244 RID: 580
	public class UIState : UIElement
	{
		// Token: 0x06001E92 RID: 7826 RVA: 0x00520357 File Offset: 0x0051E557
		public UIState()
		{
			this.Width.Precent = 1f;
			this.Height.Precent = 1f;
			this.Recalculate();
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void PreUpdate()
		{
		}

		// Token: 0x040018C8 RID: 6344
		public bool NoGamepadSupport;
	}
}
