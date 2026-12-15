using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200083C RID: 2108
	public class UIItemSlot : UIElement
	{
		// Token: 0x060041EE RID: 16878 RVA: 0x0063C860 File Offset: 0x0063AA60
		public UIItemSlot(Item[] itemArray, int itemIndex, int itemSlotContext)
		{
			this._itemArray = itemArray;
			this._itemIndex = itemIndex;
			this._itemSlotContext = itemSlotContext;
			this.Width = new StyleDimension(48f, 0f);
			this.Height = new StyleDimension(48f, 0f);
		}

		// Token: 0x060041EF RID: 16879 RVA: 0x0063C8B2 File Offset: 0x0063AAB2
		private void HandleItemSlotLogic()
		{
			if (!base.IsMouseHovering)
			{
				return;
			}
			Main.LocalPlayer.mouseInterface = true;
			ItemSlot.Handle(this._itemArray, this._itemSlotContext, this._itemIndex, true);
		}

		// Token: 0x060041F0 RID: 16880 RVA: 0x0063C8E0 File Offset: 0x0063AAE0
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			this.HandleItemSlotLogic();
			Item item = this._itemArray[this._itemIndex];
			Vector2 position = base.GetDimensions().Center() + new Vector2(52f, 52f) * -0.5f * Main.inventoryScale;
			ItemSlot.Draw(spriteBatch, ref item, this._itemSlotContext, position, default(Color));
		}

		// Token: 0x04006D3F RID: 27967
		private Item[] _itemArray;

		// Token: 0x04006D40 RID: 27968
		private int _itemIndex;

		// Token: 0x04006D41 RID: 27969
		private int _itemSlotContext;
	}
}
