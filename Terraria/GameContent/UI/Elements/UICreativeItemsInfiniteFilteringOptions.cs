using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000853 RID: 2131
	public class UICreativeItemsInfiniteFilteringOptions : UIElement
	{
		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06004283 RID: 17027 RVA: 0x00640114 File Offset: 0x0063E314
		// (remove) Token: 0x06004284 RID: 17028 RVA: 0x0064014C File Offset: 0x0063E34C
		public event Action OnClickingOption;

		// Token: 0x06004285 RID: 17029 RVA: 0x00640184 File Offset: 0x0063E384
		public UICreativeItemsInfiniteFilteringOptions(EntryFilterer<Item, IItemEntryFilter> filterer, string snapPointsName, UICreativeItemsInfiniteFilteringOptions.ColorTheme theme = UICreativeItemsInfiniteFilteringOptions.ColorTheme.Blue)
		{
			this._theme = theme;
			this._filterer = filterer;
			int num = 40;
			int count = this._filterer.AvailableFilters.Count;
			int num2 = num * count;
			this.Height = new StyleDimension((float)num, 0f);
			this.Width = new StyleDimension((float)num2, 0f);
			this.Top = new StyleDimension(4f, 0f);
			base.SetPadding(0f);
			string text = "Images/UI/Creative/Infinite_Tabs_B";
			if (this._theme == UICreativeItemsInfiniteFilteringOptions.ColorTheme.Cyan)
			{
				text = "Images/UI/Creative/Infinite_Tabs_B_2";
			}
			Asset<Texture2D> asset = Main.Assets.Request<Texture2D>(text, 1);
			for (int i = 0; i < this._filterer.AvailableFilters.Count; i++)
			{
				IItemEntryFilter itemEntryFilter = this._filterer.AvailableFilters[i];
				asset.Frame(2, 4, 0, 0, 0, 0).OffsetSize(-2, -2);
				UIImageFramed uiimageFramed = new UIImageFramed(asset, asset.Frame(2, 4, 0, 0, 0, 0).OffsetSize(-2, -2));
				uiimageFramed.Left.Set((float)(num * i), 0f);
				uiimageFramed.OnLeftClick += this.singleFilterButtonClick;
				uiimageFramed.OnMouseOver += this.button_OnMouseOver;
				uiimageFramed.SetPadding(0f);
				uiimageFramed.SetSnapPoint(snapPointsName, i, null, null);
				this.AddOnHover(itemEntryFilter, uiimageFramed, i);
				UIElement image = itemEntryFilter.GetImage();
				image.IgnoresMouseInteraction = true;
				image.Left = new StyleDimension(6f, 0f);
				image.HAlign = 0f;
				uiimageFramed.Append(image);
				this._filtersByButtons[uiimageFramed] = itemEntryFilter;
				this._iconsByButtons[uiimageFramed] = image;
				base.Append(uiimageFramed);
				this.UpdateVisuals(uiimageFramed, i);
			}
		}

		// Token: 0x06004286 RID: 17030 RVA: 0x005F0255 File Offset: 0x005EE455
		private void button_OnMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06004287 RID: 17031 RVA: 0x00640388 File Offset: 0x0063E588
		private void singleFilterButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			UIImageFramed uiimageFramed = evt.Target as UIImageFramed;
			if (uiimageFramed == null)
			{
				return;
			}
			IItemEntryFilter item;
			if (!this._filtersByButtons.TryGetValue(uiimageFramed, out item))
			{
				return;
			}
			int num = this._filterer.AvailableFilters.IndexOf(item);
			if (num == -1)
			{
				return;
			}
			if (!this._filterer.ActiveFilters.Contains(item))
			{
				this._filterer.ActiveFilters.Clear();
			}
			this._filterer.ToggleFilter(num);
			this.UpdateVisuals(uiimageFramed, num);
			if (this.OnClickingOption != null)
			{
				this.OnClickingOption();
			}
		}

		// Token: 0x06004288 RID: 17032 RVA: 0x00640418 File Offset: 0x0063E618
		private void UpdateVisuals(UIImageFramed button, int indexOfFilter)
		{
			bool flag = this._filterer.IsFilterActive(indexOfFilter);
			bool isMouseHovering = button.IsMouseHovering;
			int frameX = flag.ToInt();
			int frameY = flag.ToInt() * 2 + isMouseHovering.ToInt();
			button.SetFrame(2, 4, frameX, frameY, -2, -2);
			IColorable colorable = this._iconsByButtons[button] as IColorable;
			if (colorable != null)
			{
				colorable.Color = (flag ? Color.White : (Color.White * 0.5f));
			}
		}

		// Token: 0x06004289 RID: 17033 RVA: 0x00640498 File Offset: 0x0063E698
		private void AddOnHover(IItemEntryFilter filter, UIElement button, int indexOfFilter)
		{
			button.OnUpdate += delegate(UIElement element)
			{
				this.ShowButtonName(element, filter, indexOfFilter);
			};
			button.OnUpdate += delegate(UIElement element)
			{
				this.UpdateVisuals(button as UIImageFramed, indexOfFilter);
			};
		}

		// Token: 0x0600428A RID: 17034 RVA: 0x006404F8 File Offset: 0x0063E6F8
		private void ShowButtonName(UIElement element, IItemEntryFilter number, int indexOfFilter)
		{
			if (!element.IsMouseHovering)
			{
				return;
			}
			string textValue = Language.GetTextValue(number.GetDisplayNameKey());
			Main.instance.MouseTextNoOverride(textValue, 0, 0, -1, -1, -1, -1, 0);
		}

		// Token: 0x04006DA6 RID: 28070
		private EntryFilterer<Item, IItemEntryFilter> _filterer;

		// Token: 0x04006DA7 RID: 28071
		private Dictionary<UIImageFramed, IItemEntryFilter> _filtersByButtons = new Dictionary<UIImageFramed, IItemEntryFilter>();

		// Token: 0x04006DA8 RID: 28072
		private Dictionary<UIImageFramed, UIElement> _iconsByButtons = new Dictionary<UIImageFramed, UIElement>();

		// Token: 0x04006DAA RID: 28074
		private const int barFramesX = 2;

		// Token: 0x04006DAB RID: 28075
		private const int barFramesY = 4;

		// Token: 0x04006DAC RID: 28076
		private UICreativeItemsInfiniteFilteringOptions.ColorTheme _theme;

		// Token: 0x02000854 RID: 2132
		public enum ColorTheme
		{
			// Token: 0x04006DAE RID: 28078
			Blue,
			// Token: 0x04006DAF RID: 28079
			Cyan
		}
	}
}
