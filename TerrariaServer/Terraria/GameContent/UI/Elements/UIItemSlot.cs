using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000682 RID: 1666
	public class UIItemSlot : UIElement
	{
		// Token: 0x06003A92 RID: 14994 RVA: 0x00613B04 File Offset: 0x00611D04
		public UIItemSlot(Item[] itemArray, int itemIndex, int itemSlotContext)
		{
			this._itemArray = itemArray;
			this._itemIndex = itemIndex;
			this._itemSlotContext = itemSlotContext;
			this.Width = new StyleDimension(48f, 0f);
			this.Height = new StyleDimension(48f, 0f);
		}

		// Token: 0x06003A93 RID: 14995 RVA: 0x00613B56 File Offset: 0x00611D56
		private void HandleItemSlotLogic()
		{
			if (!base.IsMouseHovering)
			{
				return;
			}
			Main.LocalPlayer.mouseInterface = true;
			ItemSlot.Handle(this._itemArray, this._itemSlotContext, this._itemIndex, true);
		}

		// Token: 0x06003A94 RID: 14996 RVA: 0x00613B84 File Offset: 0x00611D84
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			this.HandleItemSlotLogic();
			Item item = this._itemArray[this._itemIndex];
			Vector2 position = base.GetDimensions().Center() + new Vector2(52f, 52f) * -0.5f * Main.inventoryScale;
			ItemSlot.Draw(spriteBatch, ref item, this._itemSlotContext, position, default(Color));
		}

		// Token: 0x04006973 RID: 26995
		private Item[] _itemArray;

		// Token: 0x04006974 RID: 26996
		private int _itemIndex;

		// Token: 0x04006975 RID: 26997
		private int _itemSlotContext;
	}
}
