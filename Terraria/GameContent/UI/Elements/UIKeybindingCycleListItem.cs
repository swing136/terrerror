using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.UI.Chat;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000878 RID: 2168
	public class UIKeybindingCycleListItem : UIElement
	{
		// Token: 0x06004376 RID: 17270 RVA: 0x006470A0 File Offset: 0x006452A0
		public UIKeybindingCycleListItem(Func<string> getTitle, Func<string> getValue, Color color)
		{
			this._color = color;
			Func<string> getTitle2;
			if (getTitle == null)
			{
				getTitle2 = (() => "???");
			}
			else
			{
				getTitle2 = getTitle;
			}
			this._getTitle = getTitle2;
			Func<string> getValue2;
			if (getValue == null)
			{
				getValue2 = (() => "???");
			}
			else
			{
				getValue2 = getValue;
			}
			this._getValue = getValue2;
		}

		// Token: 0x06004377 RID: 17271 RVA: 0x00647110 File Offset: 0x00645310
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			float num = 6f;
			base.DrawSelf(spriteBatch);
			CalculatedStyle dimensions = base.GetDimensions();
			float num2 = dimensions.Width + 1f;
			Vector2 vector = new Vector2(dimensions.X, dimensions.Y);
			Vector2 vector2 = new Vector2(0.8f);
			Color color = base.IsMouseHovering ? Color.White : Color.Silver;
			color = Color.Lerp(color, Color.White, base.IsMouseHovering ? 0.5f : 0f);
			Color color2 = base.IsMouseHovering ? this._color : this._color.MultiplyRGBA(new Color(180, 180, 180));
			Vector2 position = vector;
			Utils.DrawSettingsPanel(spriteBatch, position, num2, color2);
			position.X += 8f;
			position.Y += 2f + num;
			ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value, this._getTitle(), position, color, 0f, Vector2.Zero, vector2, num2, 2f);
			position.X -= 17f;
			string text = this._getValue();
			Vector2 stringSize = ChatManager.GetStringSize(FontAssets.ItemStack.Value, text, vector2, -1f);
			position = new Vector2(dimensions.X + dimensions.Width - stringSize.X - 10f, dimensions.Y + 2f + num);
			GlyphTagHandler.GlyphsScale = 0.85f;
			ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value, text, position, color, 0f, Vector2.Zero, vector2, num2, 2f);
			GlyphTagHandler.GlyphsScale = 1f;
		}

		// Token: 0x04006E8F RID: 28303
		private Color _color;

		// Token: 0x04006E90 RID: 28304
		private Func<string> _getTitle;

		// Token: 0x04006E91 RID: 28305
		private Func<string> _getValue;
	}
}
