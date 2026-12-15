using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI
{
	// Token: 0x02000295 RID: 661
	public class UIMouseEvent : UIEvent
	{
		// Token: 0x06002244 RID: 8772 RVA: 0x00547A7A File Offset: 0x00545C7A
		public UIMouseEvent(UIElement target, Vector2 mousePosition) : base(target)
		{
			this.MousePosition = mousePosition;
		}

		// Token: 0x04001B39 RID: 6969
		public readonly Vector2 MousePosition;
	}
}
