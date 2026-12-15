using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200085F RID: 2143
	public class UIItemIcon : UIElement
	{
		// Token: 0x060042BD RID: 17085 RVA: 0x006414D3 File Offset: 0x0063F6D3
		public UIItemIcon(Item item, bool blackedOut)
		{
			this._item = item;
			this.Width.Set(32f, 0f);
			this.Height.Set(32f, 0f);
			this._blackedOut = blackedOut;
		}

		// Token: 0x060042BE RID: 17086 RVA: 0x00641514 File Offset: 0x0063F714
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			ItemSlot.DrawItemIcon(this._item, 31, spriteBatch, dimensions.Center(), this._item.scale, 32f, this._blackedOut ? Color.Black : Color.White, 1f, false);
		}

		// Token: 0x04006DD0 RID: 28112
		private Item _item;

		// Token: 0x04006DD1 RID: 28113
		private bool _blackedOut;
	}
}
