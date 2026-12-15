using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000756 RID: 1878
	public class FlavorTextBestiaryInfoElement : IBestiaryInfoElement
	{
		// Token: 0x06003A91 RID: 14993 RVA: 0x005FCA81 File Offset: 0x005FAC81
		public FlavorTextBestiaryInfoElement(string languageKey)
		{
			this._key = languageKey;
		}

		// Token: 0x06003A92 RID: 14994 RVA: 0x005FCA90 File Offset: 0x005FAC90
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			if (info.UnlockState < BestiaryEntryUnlockState.CanShowStats_2)
			{
				return null;
			}
			UIPanel uipanel = new UIPanel(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Stat_Panel", 1), null, 12, 7);
			uipanel.Width = new StyleDimension(-11f, 1f);
			uipanel.Height = new StyleDimension(109f, 0f);
			uipanel.BackgroundColor = new Color(43, 56, 101);
			uipanel.BorderColor = Color.Transparent;
			uipanel.Left = new StyleDimension(3f, 0f);
			uipanel.PaddingLeft = 4f;
			uipanel.PaddingRight = 4f;
			UIText uitext = new UIText(Language.GetText(this._key), 0.8f, false)
			{
				HAlign = 0f,
				VAlign = 0f,
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				IsWrapped = true
			};
			FlavorTextBestiaryInfoElement.AddDynamicResize(uipanel, uitext);
			uipanel.Append(uitext);
			return uipanel;
		}

		// Token: 0x06003A93 RID: 14995 RVA: 0x005FCBA0 File Offset: 0x005FADA0
		private static void AddDynamicResize(UIElement container, UIText text)
		{
			text.OnInternalTextChange += delegate()
			{
				container.Height = new StyleDimension(text.MinHeight.Pixels, 0f);
			};
		}

		// Token: 0x04006727 RID: 26407
		private string _key;
	}
}
