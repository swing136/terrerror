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
	// Token: 0x02000690 RID: 1680
	public class UIWrappedSearchBar : UIElement
	{
		// Token: 0x14000056 RID: 86
		// (add) Token: 0x06003B01 RID: 15105 RVA: 0x00616878 File Offset: 0x00614A78
		// (remove) Token: 0x06003B02 RID: 15106 RVA: 0x006168B0 File Offset: 0x00614AB0
		public event Action<string> OnSearchContentsChanged;

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06003B03 RID: 15107 RVA: 0x006168E5 File Offset: 0x00614AE5
		public bool HasContents
		{
			get
			{
				return this._searchBar.HasContents;
			}
		}

		// Token: 0x06003B04 RID: 15108 RVA: 0x006168F2 File Offset: 0x00614AF2
		public void SetContents(string contents, bool forced = false)
		{
			this._searchBar.SetContents(contents, forced);
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06003B05 RID: 15109 RVA: 0x00616901 File Offset: 0x00614B01
		public bool IsWritingText
		{
			get
			{
				return this._searchBar.IsWritingText;
			}
		}

		// Token: 0x06003B06 RID: 15110 RVA: 0x0061690E File Offset: 0x00614B0E
		public void ToggleTakingText()
		{
			this._searchBar.ToggleTakingText();
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06003B07 RID: 15111 RVA: 0x0061691B File Offset: 0x00614B1B
		// (set) Token: 0x06003B08 RID: 15112 RVA: 0x00616928 File Offset: 0x00614B28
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

		// Token: 0x06003B09 RID: 15113 RVA: 0x00616936 File Offset: 0x00614B36
		public void SetSearchSnapPoint(string name, int id, Vector2? anchor = null, Vector2? offset = null)
		{
			this._searchButton.SetSnapPoint(name, id, anchor, offset);
		}

		// Token: 0x06003B0A RID: 15114 RVA: 0x00616948 File Offset: 0x00614B48
		public void SetSearchCancelSnapPoint(string name, int id, Vector2? anchor = null, Vector2? offset = null)
		{
			this._searchCancelButton.SetSnapPoint(name, id, anchor, offset);
		}

		// Token: 0x06003B0B RID: 15115 RVA: 0x0061695C File Offset: 0x00614B5C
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

		// Token: 0x06003B0C RID: 15116 RVA: 0x006169D6 File Offset: 0x00614BD6
		public void HideSearchButton()
		{
			base.RemoveChild(this._searchButton);
			this._searchBoxPanel.Width = new StyleDimension(-3f, 1f);
			this.Recalculate();
		}

		// Token: 0x06003B0D RID: 15117 RVA: 0x00616A04 File Offset: 0x00614C04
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

		// Token: 0x06003B0E RID: 15118 RVA: 0x00616CBF File Offset: 0x00614EBF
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

		// Token: 0x06003B0F RID: 15119 RVA: 0x005FCCB2 File Offset: 0x005FAEB2
		private void searchCancelButton_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003B10 RID: 15120 RVA: 0x00616CFC File Offset: 0x00614EFC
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

		// Token: 0x06003B11 RID: 15121 RVA: 0x00616D60 File Offset: 0x00614F60
		private void SubmitVirtualText(string text)
		{
			this.SetContents(text.Trim(), false);
			this.GoBackFromVirtualKeyboard();
		}

		// Token: 0x06003B12 RID: 15122 RVA: 0x00616D75 File Offset: 0x00614F75
		private void GoBackFromVirtualKeyboard()
		{
			if (this._searchBar.IsWritingText)
			{
				this._searchBar.ToggleTakingText();
			}
			this._goBackFromVirtualKeyboard();
		}

		// Token: 0x06003B13 RID: 15123 RVA: 0x00616D9A File Offset: 0x00614F9A
		private void OnStartTakingInput()
		{
			this._searchBoxPanel.BorderColor = Main.OurFavoriteColor;
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x00616DAC File Offset: 0x00614FAC
		private void OnEndTakingInput()
		{
			this._searchBoxPanel.BorderColor = new Color(35, 40, 83);
			if (this._theme == UIWrappedSearchBar.ColorTheme.Red)
			{
				this._searchBoxPanel.BorderColor = Utils.ShiftBlueToCyanTheme(this._searchBoxPanel.BorderColor);
			}
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x00616DE8 File Offset: 0x00614FE8
		private void UpdateSearchContents(string contents)
		{
			this._searchString = contents;
			if (this.OnSearchContentsChanged != null)
			{
				this.OnSearchContentsChanged(contents);
			}
		}

		// Token: 0x06003B16 RID: 15126 RVA: 0x00616E05 File Offset: 0x00615005
		private void Click_SearchArea(UIMouseEvent evt, UIElement listeningElement)
		{
			if (evt.Target.Parent == this._searchBoxPanel)
			{
				return;
			}
			this.ToggleTakingText();
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x00616E21 File Offset: 0x00615021
		private void SearchBox_OnRightClick(UIMouseEvent evt, UIElement listeningElement)
		{
			this.SetContents(null, true);
			if (!this.IsWritingText)
			{
				this.ToggleTakingText();
			}
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x00616E3C File Offset: 0x0061503C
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

		// Token: 0x040069D7 RID: 27095
		private Action _goBackFromVirtualKeyboard;

		// Token: 0x040069D8 RID: 27096
		private LocalizedText _emptyText;

		// Token: 0x040069D9 RID: 27097
		private UISearchBar _searchBar;

		// Token: 0x040069DA RID: 27098
		private UIPanel _searchBoxPanel;

		// Token: 0x040069DB RID: 27099
		private UIElement _searchButton;

		// Token: 0x040069DC RID: 27100
		private UIElement _searchCancelButton;

		// Token: 0x040069DD RID: 27101
		private string _searchString;

		// Token: 0x040069DF RID: 27103
		public Action<UIState> CustomOpenVirtualKeyboard;

		// Token: 0x040069E0 RID: 27104
		private UIWrappedSearchBar.ColorTheme _theme;

		// Token: 0x02000691 RID: 1681
		public enum ColorTheme
		{
			// Token: 0x040069E2 RID: 27106
			Blue,
			// Token: 0x040069E3 RID: 27107
			Red
		}
	}
}
