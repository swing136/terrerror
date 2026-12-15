using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI
{
	// Token: 0x02000242 RID: 578
	public class UIMouseEvent : UIEvent
	{
		// Token: 0x06001E90 RID: 7824 RVA: 0x00520336 File Offset: 0x0051E536
		public UIMouseEvent(UIElement target, Vector2 mousePosition) : base(target)
		{
			this.MousePosition = mousePosition;
		}

		// Token: 0x040018C6 RID: 6342
		public readonly Vector2 MousePosition;
	}
}
