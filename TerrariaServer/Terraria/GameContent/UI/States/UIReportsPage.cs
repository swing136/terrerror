using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020005F9 RID: 1529
	public class UIReportsPage : UIState
	{
		// Token: 0x060035B5 RID: 13749 RVA: 0x005EC791 File Offset: 0x005EA991
		public UIReportsPage(UIState stateToGoBackTo, int menuIdToGoBackTo, List<IProvideReports> reporters)
		{
			this._previousUIState = stateToGoBackTo;
			this._menuIdToGoBackTo = menuIdToGoBackTo;
			this._reporters = reporters;
		}

		// Token: 0x060035B6 RID: 13750 RVA: 0x005EC7AE File Offset: 0x005EA9AE
		public override void OnInitialize()
		{
			this.BuildPage();
		}

		// Token: 0x060035B7 RID: 13751 RVA: 0x005EC7B8 File Offset: 0x005EA9B8
		private void BuildPage()
		{
			base.RemoveAllChildren();
			UIElement uielement = new UIElement();
			uielement.Width.Set(0f, 0.8f);
			uielement.MaxWidth.Set(500f, 0f);
			uielement.MinWidth.Set(300f, 0f);
			uielement.Top.Set(230f, 0f);
			uielement.Height.Set(-uielement.Top.Pixels, 1f);
			uielement.HAlign = 0.5f;
			base.Append(uielement);
			UIPanel uipanel = new UIPanel();
			uipanel.Width.Set(0f, 1f);
			uipanel.Height.Set(-110f, 1f);
			uipanel.BackgroundColor = new Color(33, 43, 79) * 0.8f;
			uielement.Append(uipanel);
			UIElement uielement2 = new UIElement
			{
				Width = StyleDimension.Fill,
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f)
			};
			uipanel.Append(uielement2);
			UIElement uielement3 = new UIElement
			{
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension(28f, 0f)
			};
			uielement3.SetPadding(0f);
			uielement2.Append(uielement3);
			uielement3.Append(new UIText(Language.GetTextValue("UI.ReportsPage"), 0.7f, true)
			{
				HAlign = 0.5f,
				VAlign = 0f
			});
			UIElement uielement4 = new UIElement
			{
				HAlign = 0.5f,
				VAlign = 1f,
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(-40f, 1f),
				Top = new StyleDimension(-2f, 0f)
			};
			uielement2.Append(uielement4);
			this._container = uielement4;
			float num = 0f;
			UISlicedImage uislicedImage = new UISlicedImage(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1))
			{
				HAlign = 0.5f,
				VAlign = 1f,
				Width = StyleDimension.FromPixelsAndPercent(-num * 2f, 1f),
				Left = StyleDimension.FromPixels(-num),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Top = StyleDimension.FromPixels(2f)
			};
			uislicedImage.SetSliceDepths(10);
			uislicedImage.Color = Color.LightGray * 0.5f;
			uielement4.Append(uislicedImage);
			UIList uilist = new UIList
			{
				HAlign = 0.5f,
				VAlign = 0f,
				Width = StyleDimension.FromPixelsAndPercent(-10f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				PaddingRight = 20f
			};
			uilist.ListPadding = 40f;
			uilist.ManualSortMethod = new Action<List<UIElement>>(this.ManualIfnoSortingMethod);
			UIElement item = new UIElement();
			uilist.Add(item);
			this.PopulateLogs(uilist);
			uielement4.Append(uilist);
			this._list = uilist;
			UIScrollbar uiscrollbar = new UIScrollbar(UIScrollbar.ColorTheme.Blue);
			uiscrollbar.SetView(100f, 1000f);
			uiscrollbar.Height.Set(0f, 1f);
			uiscrollbar.HAlign = 1f;
			this._scrollbar = uiscrollbar;
			uilist.SetScrollbar(uiscrollbar);
			uiscrollbar.GoToBottom();
			UITextPanel<LocalizedText> uitextPanel = new UITextPanel<LocalizedText>(Language.GetText("UI.Back"), 0.7f, true);
			uitextPanel.Width.Set(-10f, 0.5f);
			uitextPanel.Height.Set(50f, 0f);
			uitextPanel.VAlign = 1f;
			uitextPanel.HAlign = 0.5f;
			uitextPanel.Top.Set(-45f, 0f);
			uitextPanel.OnMouseOver += UIReportsPage.FadedMouseOver;
			uitextPanel.OnMouseOut += UIReportsPage.FadedMouseOut;
			uitextPanel.OnLeftClick += this.GoBackClick;
			uitextPanel.SetSnapPoint("GoBack", 0, null, null);
			uielement.Append(uitextPanel);
		}

		// Token: 0x060035B8 RID: 13752 RVA: 0x0001997E File Offset: 0x00017B7E
		private void ManualIfnoSortingMethod(List<UIElement> list)
		{
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x005ECC20 File Offset: 0x005EAE20
		private void PopulateLogs(UIList listContents)
		{
			List<IssueReport> list = (from report in this._reporters.SelectMany((IProvideReports reporter) => reporter.GetReports())
			orderby report.timeReported
			select report).ToList<IssueReport>();
			if (list.Count == 0)
			{
				UIText item = new UIText(Language.GetTextValue("Workshop.ReportLogsInitialMessage"), 1f, false)
				{
					HAlign = 0f,
					VAlign = 0f,
					Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
					Height = StyleDimension.FromPixelsAndPercent(0f, 0f),
					IsWrapped = true,
					WrappedTextBottomPadding = 0f,
					TextOriginX = 0.5f,
					TextColor = Color.Gray
				};
				listContents.Add(item);
			}
			for (int i = 0; i < list.Count; i++)
			{
				UIText uitext = new UIText(list[i].reportText, 1f, false)
				{
					HAlign = 0f,
					VAlign = 0f,
					Width = StyleDimension.FromPixelsAndPercent(-10f, 1f),
					Height = StyleDimension.FromPixelsAndPercent(0f, 0f),
					IsWrapped = true,
					WrappedTextBottomPadding = 0f,
					TextOriginX = 0f
				};
				listContents.Add(uitext);
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
				UIImage element = new UIImage(asset)
				{
					Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
					Height = StyleDimension.FromPixels((float)asset.Height()),
					ScaleToFit = true,
					VAlign = 1f
				};
				uitext.Append(element);
			}
			UIElement item2 = new UIElement();
			listContents.Add(item2);
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x005ECE14 File Offset: 0x005EB014
		public override void Recalculate()
		{
			if (this._scrollbar != null)
			{
				if (this._isScrollbarAttached && !this._scrollbar.CanScroll)
				{
					this._container.RemoveChild(this._scrollbar);
					this._isScrollbarAttached = false;
					this._list.Width.Set(0f, 1f);
				}
				else if (!this._isScrollbarAttached && this._scrollbar.CanScroll)
				{
					this._container.Append(this._scrollbar);
					this._isScrollbarAttached = true;
					this._list.Width.Set(-25f, 1f);
				}
			}
			base.Recalculate();
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x005ECEC2 File Offset: 0x005EB0C2
		private void GoBackClick(UIMouseEvent evt, UIElement listeningElement)
		{
			Main.MenuUI.SetState(this._previousUIState);
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			Main.menuMode = this._menuIdToGoBackTo;
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x005ECEF4 File Offset: 0x005EB0F4
		private static void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x060035BD RID: 13757 RVA: 0x005E25D9 File Offset: 0x005E07D9
		private static void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.8f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x060035BE RID: 13758 RVA: 0x005ECF49 File Offset: 0x005EB149
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			this.SetupGamepadPoints(spriteBatch);
		}

		// Token: 0x060035BF RID: 13759 RVA: 0x005ECF5C File Offset: 0x005EB15C
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 1;
			int num = 3000;
			int idRangeEndExclusive = num;
			List<SnapPoint> snapPoints = this.GetSnapPoints();
			for (int i = 0; i < snapPoints.Count; i++)
			{
				SnapPoint snapPoint = snapPoints[i];
				string name = snapPoint.Name;
				if (name == "GoBack")
				{
					this._helper.MakeLinkPointFromSnapPoint(idRangeEndExclusive++, snapPoint);
				}
			}
			this._helper.MoveToVisuallyClosestPoint(num, idRangeEndExclusive);
		}

		// Token: 0x040065C7 RID: 26055
		private UIState _previousUIState;

		// Token: 0x040065C8 RID: 26056
		private int _menuIdToGoBackTo;

		// Token: 0x040065C9 RID: 26057
		private UIElement _container;

		// Token: 0x040065CA RID: 26058
		private UIList _list;

		// Token: 0x040065CB RID: 26059
		private UIScrollbar _scrollbar;

		// Token: 0x040065CC RID: 26060
		private bool _isScrollbarAttached;

		// Token: 0x040065CD RID: 26061
		private const string _backPointName = "GoBack";

		// Token: 0x040065CE RID: 26062
		private List<IProvideReports> _reporters;

		// Token: 0x040065CF RID: 26063
		private UIGamepadHelper _helper;
	}
}
