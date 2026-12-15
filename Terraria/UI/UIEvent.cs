using System;

namespace Terraria.UI
{
	// Token: 0x02000294 RID: 660
	public class UIEvent
	{
		// Token: 0x06002243 RID: 8771 RVA: 0x00547A6B File Offset: 0x00545C6B
		public UIEvent(UIElement target)
		{
			this.Target = target;
		}

		// Token: 0x04001B38 RID: 6968
		public readonly UIElement Target;
	}
}
