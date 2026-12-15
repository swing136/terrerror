using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.Creative;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000676 RID: 1654
	public class UICreativeItemGrid : UIDynamicItemCollection<Item>
	{
		// Token: 0x06003A56 RID: 14934 RVA: 0x001F2F6D File Offset: 0x001F116D
		protected override Item GetItem(Item entry)
		{
			return entry;
		}

		// Token: 0x06003A57 RID: 14935 RVA: 0x00612444 File Offset: 0x00610644
		protected override void DrawSlot(SpriteBatch spriteBatch, Item item, Vector2 pos, bool hovering)
		{
			ItemsSacrificedUnlocksTracker itemSacrifices = Main.LocalPlayerCreativeTracker.ItemSacrifices;
			int context = itemSacrifices.IsFullyResearched(item.type) ? 29 : 34;
			if (hovering)
			{
				this._item.SetDefaults(item.type, null);
				item = this._item;
				Main.LocalPlayer.mouseInterface = true;
				ItemSlot.Handle(ref item, context, true);
				itemSacrifices.ClearNewlyResearchedStatus(item.type);
			}
			UILinkPointNavigator.Shortcuts.ItemSlotShouldHighlightAsSelected = hovering;
			ItemSlot.DrawNewAndShinyHighlightOverride = itemSacrifices.IsNewlyResearched(item.type);
			ItemSlot.Draw(spriteBatch, ref item, context, pos, default(Color));
			ItemSlot.DrawNewAndShinyHighlightOverride = false;
		}

		// Token: 0x04006941 RID: 26945
		private Item _item = new Item();
	}
}
