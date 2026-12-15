using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.Creative;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000845 RID: 2117
	public class UICreativeItemGrid : UIDynamicItemCollection<Item>
	{
		// Token: 0x0600423D RID: 16957 RVA: 0x0020C069 File Offset: 0x0020A269
		protected override Item GetItem(Item entry)
		{
			return entry;
		}

		// Token: 0x0600423E RID: 16958 RVA: 0x0063E6A4 File Offset: 0x0063C8A4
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

		// Token: 0x04006D7D RID: 28029
		private Item _item = new Item();
	}
}
