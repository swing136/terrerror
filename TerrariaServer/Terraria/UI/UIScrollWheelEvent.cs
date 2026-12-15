using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI
{
	// Token: 0x02000243 RID: 579
	public class UIScrollWheelEvent : UIMouseEvent
	{
		// Token: 0x06001E91 RID: 7825 RVA: 0x00520346 File Offset: 0x0051E546
		public UIScrollWheelEvent(UIElement target, Vector2 mousePosition, int scrollWheelValue) : base(target, mousePosition)
		{
			this.ScrollWheelValue = scrollWheelValue;
		}

		// Token: 0x040018C7 RID: 6343
		public readonly int ScrollWheelValue;
	}
}
