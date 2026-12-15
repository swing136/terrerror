using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameContent.UI.States;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200083D RID: 2109
	public class UIWrappedSearchBar : UIElement
	{
		// Token: 0x14000050 RID: 80
		// (add) Token: 0x060041F1 RID: 16881 RVA: 0x0063C950 File Offset: 0x0063AB50
		// (remove) Token: 0x060041F2 RID: 16882 RVA: 0x0063C988 File Offset: 0x0063AB88
		public event Action<string> OnSearchContentsChanged;

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x060041F3 RID: 16883 RVA: 0x0063C9BD File Offset: 0x0063ABBD
		public bool HasContents
		{
			get
			{
				return this._searchBar.HasContents;
			}
		}

		// Token: 0x060041F4 RID: 16884 RVA: 0x0063C9CA File Offset: 0x0063ABCA
		public void SetContents(string contents, bool forced = false)
		{
			this._searchBar.SetContents(contents, forced);
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x060041F5 RID: 16885 RVA: 0x0063C9D9 File Offset: 0x0063ABD9
		public bool IsWritingText
		{
			get
			{
				return this._searchBar.IsWritingText;
			}
		}

		// Token: 0x060041F6 RID: 16886 RVA: 0x0063C9E6 File Offset: 0x0063ABE6
		public void ToggleTakingText()
		{
			this._searchBar.ToggleTakingText();
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x060041F7 RID: 16887 RVA: 0x0063C9F3 File Offset: 0x0063ABF3
		// (set) Token: 0x060041F8 RID: 16888 RVA: 0x0063CA00 File Offset: 0x0063AC00
		public int MaxInputLength
		{
			get
			{
				return this._searchBar.MaxInputLength;
			}
			set
			{
				this._searchBar.MaxInputLength = value;
			}
		}

		// Token: 0x060041F9 RID: 16889 RVA: 0x0063CA0E File Offset: 0x0063AC0E
		public void SetSearchSnapPoint(string name, int id, Vector2? anchor = null, Vector2? offset = null)
		{
			this._searchButton.SetSnapPoint(name, id, anchor, offset);
		}

		// Token: 0x060041FA RID: 16890 RVA: 0x0063CA20 File Offset: 0x0063AC20
		public void SetSearchCancelSnapPoint(string name, int id, Vector2? anchor = null, Vector2? offset = null)
		{
			this._searchCancelButton.SetSnapPoint(name, id, anchor, offset);
		}

		// Token: 0x060041FB RID: 16891 RVA: 0x0063CA34 File Offset: 0x0063AC34
		public UIWrappedSearchBar(Action goBackFromVirtualKeyboard, LocalizedText emptyText = null, UIWrappedSearchBar.ColorTheme theme = UIWrappedSearchBar.ColorTheme.Blue)
		{
			this._theme = theme;
			this._goBackFromVirtualKeyboard = goBackFromVirtualKeyboard;
			this._emptyText = ((emptyText != null) ? emptyText : Language.GetText("UI.PlayerNameSlot"));
			this.Height = new StyleDimension(24f, 0f);
			this.Width = new StyleDimension(0f, 1f);
			base.SetPadding(0f);
			this.AddSearchBar();
			this.SetContents(null, true);
		}

		// Token: 0x060041FC RID: 16892 RVA: 0x0063CAAE File Offset: 0x0063ACAE
		public void HideSearchButton()
		{
			base.RemoveChild(this._searchButton);
			this._searchBoxPanel.Width = new StyleDimension(-3f, 1f);
			this.Recalculate();
		}

		// Token: 0x060041FD RID: 16893 RVA: 0x0063CADC File Offset: 0x0063ACDC
		private void AddSearchBar()
		{
			string text = "Images/UI/Bestiary/Button_Search";
			if (this._theme == UIWrappedSearchBar.ColorTheme.Red)
			{
				text = "Images/UI/Bestiary/Button_Search_2";
			}
			UIImageButton uiimageButton = new UIImageButton(Main.Assets.Request<Texture2D>(text, 1), null)
			{
				VAlign = 0.5f
			};
			this._searchButton = uiimageButton;
			uiimageButton.OnLeftClick += this.Click_SearchArea;
			uiimageButton.SetHoverImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Button_Search_Border", 1), null);
			uiimageButton.SetVisibility(1f, 1f);
			base.Append(uiimageButton);
			UIPanel uipanel = new UIPanel
			{
				Width = new StyleDimension(-uiimageButton.Width.Pixels - 3f, 1f),
				Height = new StyleDimension(0f, 1f),
				VAlign = 0.5f,
				HAlign = 1f
			};
			this._searchBoxPanel = uipanel;
			uipanel.BackgroundColor = new Color(35, 40, 83);
			uipanel.BorderColor = new Color(35, 40, 83);
			if (this._theme == UIWrappedSearchBar.ColorTheme.Red)
			{
				uipanel.BackgroundColor = Utils.ShiftBlueToCyanTheme(uipanel.BackgroundColor);
				uipanel.BorderColor = Utils.ShiftBlueToCyanTheme(uipanel.BorderColor);
			}
			uipanel.SetPadding(0f);
			base.Append(uipanel);
			UISearchBar uisearchBar = new UISearchBar(this._emptyText, 0.8f)
			{
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension(0f, 1f),
				HAlign = 0f,
				VAlign = 0.5f,
				Left = new StyleDimension(0f, 0f),
				IgnoresMouseInteraction = true
			};
			this._searchBar = uisearchBar;
			uipanel.OnLeftClick += this.Click_SearchArea;
			uipanel.OnRightClick += this.SearchBox_OnRightClick;
			uisearchBar.OnContentsChanged += this.UpdateSearchContents;
			uipanel.Append(uisearchBar);
			uisearchBar.OnStartTakingInput += this.OnStartTakingInput;
			uisearchBar.OnEndTakingInput += this.OnEndTakingInput;
			uisearchBar.OnNeedingVirtualKeyboard += this.OpenVirtualKeyboardWhenNeeded;
			UIImageButton uiimageButton2 = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/SearchCancel", 1), null)
			{
				HAlign = 1f,
				VAlign = 0.5f,
				Left = new StyleDimension(-2f, 0f)
			};
			this._searchCancelButton = uiimageButton2;
			uiimageButton2.OnMouseOver += this.searchCancelButton_OnMouseOver;
			uiimageButton2.OnLeftClick += this.searchCancelButton_OnClick;
			uipanel.Append(uiimageButton2);
		}

		// Token: 0x060041FE RID: 16894 RVA: 0x0063CD97 File Offset: 0x0063AF97
		private void searchCancelButton_OnClick(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this.HasContents)
			{
				this.SetContents(null, true);
				SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
				return;
			}
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x060041FF RID: 16895 RVA: 0x005F0255 File Offset: 0x005EE455
		private void searchCancelButton_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06004200 RID: 16896 RVA: 0x0063CDD4 File Offset: 0x0063AFD4
		private void OpenVirtualKeyboardWhenNeeded()
		{
			UIVirtualKeyboard uivirtualKeyboard = new UIVirtualKeyboard(this._emptyText.Value, this._searchString, new UIVirtualKeyboard.KeyboardSubmitEvent(this.SubmitVirtualText), new Action(this.GoBackFromVirtualKeyboard), 0, true, this.MaxInputLength);
			if (this.CustomOpenVirtualKeyboard != null)
			{
				this.CustomOpenVirtualKeyboard(uivirtualKeyboard);
				return;
			}
			UserInterface.ActiveInstance.SetState(uivirtualKeyboard);
		}

		// Token: 0x06004201 RID: 16897 RVA: 0x0063CE38 File Offset: 0x0063B038
		private void SubmitVirtualText(string text)
		{
			this.SetContents(text.Trim(), false);
			this.GoBackFromVirtualKeyboard();
		}

		// Token: 0x06004202 RID: 16898 RVA: 0x0063CE4D File Offset: 0x0063B04D
		private void GoBackFromVirtualKeyboard()
		{
			if (this._searchBar.IsWritingText)
			{
				this._searchBar.ToggleTakingText();
			}
			this._goBackFromVirtualKeyboard();
		}

		// Token: 0x06004203 RID: 16899 RVA: 0x0063CE72 File Offset: 0x0063B072
		private void OnStartTakingInput()
		{
			this._searchBoxPanel.BorderColor = Main.OurFavoriteColor;
		}

		// Token: 0x06004204 RID: 16900 RVA: 0x0063CE84 File Offset: 0x0063B084
		private void OnEndTakingInput()
		{
			this._searchBoxPanel.BorderColor = new Color(35, 40, 83);
			if (this._theme == UIWrappedSearchBar.ColorTheme.Red)
			{
				this._searchBoxPanel.BorderColor = Utils.ShiftBlueToCyanTheme(this._searchBoxPanel.BorderColor);
			}
		}

		// Token: 0x06004205 RID: 16901 RVA: 0x0063CEC0 File Offset: 0x0063B0C0
		private void UpdateSearchContents(string contents)
		{
			this._searchString = contents;
			if (this.OnSearchContentsChanged != null)
			{
				this.OnSearchContentsChanged(contents);
			}
		}

		// Token: 0x06004206 RID: 16902 RVA: 0x0063CEDD File Offset: 0x0063B0DD
		private void Click_SearchArea(UIMouseEvent evt, UIElement listeningElement)
		{
			if (evt.Target.Parent == this._searchBoxPanel)
			{
				return;
			}
			this.ToggleTakingText();
		}

		// Token: 0x06004207 RID: 16903 RVA: 0x0063CEF9 File Offset: 0x0063B0F9
		private void SearchBox_OnRightClick(UIMouseEvent evt, UIElement listeningElement)
		{
			this.SetContents(null, true);
			if (!this.IsWritingText)
			{
				this.ToggleTakingText();
			}
		}

		// Token: 0x06004208 RID: 16904 RVA: 0x0063CF14 File Offset: 0x0063B114
		public override void Update(GameTime gameTime)
		{
			base.Update(gameTime);
			if (this.IsWritingText && (Main.mouseLeft || Main.mouseRight))
			{
				if (!this.Elements.Any((UIElement e) => e.IsMouseHovering))
				{
					this.ToggleTakingText();
				}
			}
		}

		// Token: 0x04006D42 RID: 27970
		private Action _goBackFromVirtualKeyboard;

		// Token: 0x04006D43 RID: 27971
		private LocalizedText _emptyText;

		// Token: 0x04006D44 RID: 27972
		private UISearchBar _searchBar;

		// Token: 0x04006D45 RID: 27973
		private UIPanel _searchBoxPanel;

		// Token: 0x04006D46 RID: 27974
		private UIElement _searchButton;

		// Token: 0x04006D47 RID: 27975
		private UIElement _searchCancelButton;

		// Token: 0x04006D48 RID: 27976
		private string _searchString;

		// Token: 0x04006D4A RID: 27978
		public Action<UIState> CustomOpenVirtualKeyboard;

		// Token: 0x04006D4B RID: 27979
		private UIWrappedSearchBar.ColorTheme _theme;

		// Token: 0x0200083E RID: 2110
		public enum ColorTheme
		{
			// Token: 0x04006D4D RID: 27981
			Blue,
			// Token: 0x04006D4E RID: 27982
			Red
		}
	}
}
