using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI
{
	// Token: 0x02000296 RID: 662
	public class UIScrollWheelEvent : UIMouseEvent
	{
		// Token: 0x06002245 RID: 8773 RVA: 0x00547A8A File Offset: 0x00545C8A
		public UIScrollWheelEvent(UIElement target, Vector2 mousePosition, int scrollWheelValue) : base(target, mousePosition)
		{
			this.ScrollWheelValue = scrollWheelValue;
		}

		// Token: 0x04001B3A RID: 6970
		public readonly int ScrollWheelValue;
	}
}
