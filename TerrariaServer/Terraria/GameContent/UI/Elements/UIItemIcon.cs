using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000681 RID: 1665
	public class UIItemIcon : UIElement
	{
		// Token: 0x06003A90 RID: 14992 RVA: 0x00613A6F File Offset: 0x00611C6F
		public UIItemIcon(Item item, bool blackedOut)
		{
			this._item = item;
			this.Width.Set(32f, 0f);
			this.Height.Set(32f, 0f);
			this._blackedOut = blackedOut;
		}

		// Token: 0x06003A91 RID: 14993 RVA: 0x00613AB0 File Offset: 0x00611CB0
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			ItemSlot.DrawItemIcon(this._item, 31, spriteBatch, dimensions.Center(), this._item.scale, 32f, this._blackedOut ? Color.Black : Color.White, 1f, false);
		}

		// Token: 0x04006971 RID: 26993
		private Item _item;

		// Token: 0x04006972 RID: 26994
		private bool _blackedOut;
	}
}
