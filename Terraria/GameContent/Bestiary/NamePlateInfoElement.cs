using System;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200075A RID: 1882
	public class NamePlateInfoElement : IBestiaryInfoElement, IProvideSearchFilterString
	{
		// Token: 0x06003A9B RID: 15003 RVA: 0x005FCEA8 File Offset: 0x005FB0A8
		public NamePlateInfoElement(string languageKey, int npcNetId)
		{
			this._key = languageKey;
			this._npcNetId = npcNetId;
		}

		// Token: 0x06003A9C RID: 15004 RVA: 0x005FCEC0 File Offset: 0x005FB0C0
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			UIElement uielement;
			if (info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
			{
				uielement = new UIText("???", 1f, false);
			}
			else
			{
				uielement = new UIText(Language.GetText(this._key), 1f, false);
			}
			uielement.HAlign = 0.5f;
			uielement.VAlign = 0.5f;
			uielement.Top = new StyleDimension(2f, 0f);
			uielement.IgnoresMouseInteraction = true;
			UIElement uielement2 = new UIElement();
			uielement2.Width = new StyleDimension(0f, 1f);
			uielement2.Height = new StyleDimension(24f, 0f);
			uielement2.Append(uielement);
			return uielement2;
		}

		// Token: 0x06003A9D RID: 15005 RVA: 0x005FCF67 File Offset: 0x005FB167
		public string GetSearchString(ref BestiaryUICollectionInfo info)
		{
			if (info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
			{
				return null;
			}
			return Language.GetText(this._key).Value;
		}

		// Token: 0x0400672F RID: 26415
		private string _key;

		// Token: 0x04006730 RID: 26416
		private int _npcNetId;
	}
}
