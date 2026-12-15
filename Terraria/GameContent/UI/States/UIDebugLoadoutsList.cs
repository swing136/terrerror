using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Testing;
using Terraria.UI;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020007BB RID: 1979
	public class UIDebugLoadoutsList : UIState
	{
		// Token: 0x06003C73 RID: 15475 RVA: 0x0060BB3A File Offset: 0x00609D3A
		public UIDebugLoadoutsList()
		{
			this.BuildPage();
		}

		// Token: 0x06003C74 RID: 15476 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void OnDeactivate()
		{
		}

		// Token: 0x06003C75 RID: 15477 RVA: 0x0060BB60 File Offset: 0x00609D60
		private void BuildPage()
		{
			base.RemoveAllChildren();
			UIElement uielement = new UIElement();
			uielement.Width.Set(0f, 0.8f);
			uielement.MaxWidth.Set(800f, 0f);
			uielement.MinWidth.Set(600f, 0f);
			uielement.Top.Set(220f, 0f);
			uielement.Height.Set(-220f, 1f);
			uielement.HAlign = 0.5f;
			base.Append(uielement);
			UIPanel uipanel = new UIPanel();
			uipanel.Width.Set(0f, 1f);
			uipanel.Height.Set(-110f, 1f);
			uipanel.BackgroundColor = new Color(33, 43, 79) * 0.95f;
			uielement.Append(uipanel);
			UIWrappedSearchBar uiwrappedSearchBar = new UIWrappedSearchBar(delegate()
			{
				UserInterface.ActiveInstance.SetState(this);
			}, null, UIWrappedSearchBar.ColorTheme.Blue)
			{
				Width = new StyleDimension(200f, 0f),
				Top = new StyleDimension(20f, 0f)
			};
			uiwrappedSearchBar.OnSearchContentsChanged += this.searchbar_OnSearchContentsChanged;
			uipanel.Append(uiwrappedSearchBar);
			this._loadoutList.Width.Set(-25f, 1f);
			this._loadoutList.Height.Set(-60f, 1f);
			this._loadoutList.VAlign = 1f;
			this._loadoutList.ListPadding = 5f;
			uipanel.Append(this._loadoutList);
			UITextPanel<string> uitextPanel = new UITextPanel<string>("Loadouts", 1f, true);
			uitextPanel.HAlign = 0.5f;
			uitextPanel.Top.Set(-33f, 0f);
			uitextPanel.SetPadding(13f);
			uitextPanel.BackgroundColor = new Color(73, 94, 171);
			uielement.Append(uitextPanel);
			UITextPanel<LocalizedText> uitextPanel2 = new UITextPanel<LocalizedText>(Language.GetText("UI.Back"), 0.7f, true);
			uitextPanel2.Width.Set(-10f, 0.5f);
			uitextPanel2.Height.Set(50f, 0f);
			uitextPanel2.VAlign = 1f;
			uitextPanel2.HAlign = 0.5f;
			uitextPanel2.Top.Set(-45f, 0f);
			uitextPanel2.OnMouseOver += UIDebugLoadoutsList.FadedMouseOver;
			uitextPanel2.OnMouseOut += UIDebugLoadoutsList.FadedMouseOut;
			uitextPanel2.OnLeftClick += this.GoBackClick;
			uielement.Append(uitextPanel2);
			UIScrollbar uiscrollbar = new UIScrollbar(UIScrollbar.ColorTheme.Blue);
			uiscrollbar.SetView(100f, 1000f);
			uiscrollbar.Height.Set(0f, 1f);
			uiscrollbar.HAlign = 1f;
			uipanel.Append(uiscrollbar);
			this._loadoutList.SetScrollbar(uiscrollbar);
			this.PopulateLoadouts();
			uiwrappedSearchBar.SetContents(UIDebugLoadoutsList._lastSearch, false);
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x0060BE68 File Offset: 0x0060A068
		private void searchbar_OnSearchContentsChanged(string searchContents)
		{
			if (searchContents == null)
			{
				searchContents = string.Empty;
			}
			UIDebugLoadoutsList._lastSearch = searchContents;
			string text = searchContents.ToLowerInvariant().Trim();
			bool flag = string.IsNullOrWhiteSpace(text);
			this._loadoutList.Clear();
			foreach (UIDebugLoadoutItem uidebugLoadoutItem in this._loadouts)
			{
				if (flag || UIDebugLoadoutsList.DoesCommandMatchSearch(text, uidebugLoadoutItem))
				{
					this._loadoutList.Add(uidebugLoadoutItem);
				}
			}
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x0060BEFC File Offset: 0x0060A0FC
		private static bool DoesCommandMatchSearch(string lowerContents, UIDebugLoadoutItem command)
		{
			return command.Name.ToLowerInvariant().Contains(lowerContents);
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x0060BF14 File Offset: 0x0060A114
		private void GoBackClick(UIMouseEvent evt, UIElement listeningElement)
		{
			IngameFancyUI.Close(false);
		}

		// Token: 0x06003C79 RID: 15481 RVA: 0x0060BF1C File Offset: 0x0060A11C
		private static void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x0060BF71 File Offset: 0x0060A171
		private static void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.8f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x0060BFB0 File Offset: 0x0060A1B0
		private void PopulateLoadouts()
		{
			foreach (string text in ScenarioTestLoadout.FindAll().ToList<string>())
			{
				ScenarioTestLoadout loadout;
				if (ScenarioTestLoadout.TryReadFromFilePath(out loadout, text))
				{
					UIDebugLoadoutItem item = new UIDebugLoadoutItem(loadout, new FileInfo(text).Name.Replace(".json", ""));
					this._loadouts.Add(item);
					this._loadoutList.Add(item);
				}
			}
		}

		// Token: 0x0400691B RID: 26907
		private readonly UIList _loadoutList = new UIList();

		// Token: 0x0400691C RID: 26908
		private readonly List<UIDebugLoadoutItem> _loadouts = new List<UIDebugLoadoutItem>();

		// Token: 0x0400691D RID: 26909
		private static string _lastSearch;
	}
}
