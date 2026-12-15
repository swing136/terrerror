using System;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009DB RID: 2523
	public class NamePlateInfoElement : IBestiaryInfoElement, IProvideSearchFilterString
	{
		// Token: 0x06004C15 RID: 19477 RVA: 0x006BCF38 File Offset: 0x006BB138
		public NamePlateInfoElement(string languageKey, int npcNetId)
		{
			this._key = languageKey;
			this._npcNetId = npcNetId;
		}

		// Token: 0x06004C16 RID: 19478 RVA: 0x006BCF50 File Offset: 0x006BB150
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

		// Token: 0x06004C17 RID: 19479 RVA: 0x006BCFF7 File Offset: 0x006BB1F7
		public string GetSearchString(ref BestiaryUICollectionInfo info)
		{
			if (info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
			{
				return null;
			}
			return Language.GetText(this._key).Value;
		}

		// Token: 0x04007431 RID: 29745
		private string _key;

		// Token: 0x04007432 RID: 29746
		private int _npcNetId;
	}
}
