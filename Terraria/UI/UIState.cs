using System;

namespace Terraria.UI
{
	// Token: 0x02000297 RID: 663
	public class UIState : UIElement
	{
		// Token: 0x06002246 RID: 8774 RVA: 0x00547A9B File Offset: 0x00545C9B
		public UIState()
		{
			this.Width.Precent = 1f;
			this.Height.Precent = 1f;
			this.Recalculate();
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void PreUpdate()
		{
		}

		// Token: 0x04001B3B RID: 6971
		public bool NoGamepadSupport;
	}
}
