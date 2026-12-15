using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Bestiary;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200066A RID: 1642
	public class UIBestiaryEntryInfoPage : UIPanel
	{
		// Token: 0x060039F8 RID: 14840 RVA: 0x0060FF08 File Offset: 0x0060E108
		public UIBestiaryEntryInfoPage()
		{
			this.Width.Set(230f, 0f);
			this.Height.Set(0f, 1f);
			base.SetPadding(0f);
			this.BorderColor = new Color(89, 116, 213, 255);
			this.BackgroundColor = new Color(73, 94, 171);
			UIList uilist = new UIList
			{
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f)
			};
			uilist.SetPadding(2f);
			uilist.PaddingBottom = 4f;
			uilist.PaddingTop = 4f;
			base.Append(uilist);
			this._list = uilist;
			uilist.ListPadding = 4f;
			uilist.ManualSortMethod = new Action<List<UIElement>>(this.ManualIfnoSortingMethod);
			UIScrollbar uiscrollbar = new UIScrollbar(UIScrollbar.ColorTheme.Blue);
			uiscrollbar.SetView(100f, 1000f);
			uiscrollbar.Height.Set(-20f, 1f);
			uiscrollbar.HAlign = 1f;
			uiscrollbar.VAlign = 0.5f;
			uiscrollbar.Left.Set(-6f, 0f);
			this._scrollbar = uiscrollbar;
			this._list.SetScrollbar(this._scrollbar);
			this.CheckScrollBar();
			this.AppendBorderOverEverything();
		}

		// Token: 0x060039F9 RID: 14841 RVA: 0x00610074 File Offset: 0x0060E274
		public void UpdateScrollbar(int scrollWheelValue)
		{
			if (this._scrollbar != null)
			{
				this._scrollbar.ViewPosition -= (float)scrollWheelValue;
			}
		}

		// Token: 0x060039FA RID: 14842 RVA: 0x00610094 File Offset: 0x0060E294
		private void AppendBorderOverEverything()
		{
			UIPanel uipanel = new UIPanel
			{
				Width = new StyleDimension(0f, 1f),
				Height = new StyleDimension(0f, 1f),
				IgnoresMouseInteraction = true
			};
			uipanel.BorderColor = new Color(89, 116, 213, 255);
			uipanel.BackgroundColor = Color.Transparent;
			base.Append(uipanel);
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x0001997E File Offset: 0x00017B7E
		private void ManualIfnoSortingMethod(List<UIElement> list)
		{
		}

		// Token: 0x060039FC RID: 14844 RVA: 0x00610103 File Offset: 0x0060E303
		public override void Recalculate()
		{
			base.Recalculate();
			this.CheckScrollBar();
		}

		// Token: 0x060039FD RID: 14845 RVA: 0x00610114 File Offset: 0x0060E314
		private void CheckScrollBar()
		{
			if (this._scrollbar != null)
			{
				bool flag = this._scrollbar.CanScroll;
				flag = true;
				if (this._isScrollbarAttached && !flag)
				{
					base.RemoveChild(this._scrollbar);
					this._isScrollbarAttached = false;
					this._list.Width.Set(0f, 1f);
					return;
				}
				if (!this._isScrollbarAttached && flag)
				{
					base.Append(this._scrollbar);
					this._isScrollbarAttached = true;
					this._list.Width.Set(-20f, 1f);
				}
			}
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x006101AD File Offset: 0x0060E3AD
		public void FillInfoForEntry(BestiaryEntry entry, ExtraBestiaryInfoPageInformation extraInfo)
		{
			this._list.Clear();
			if (entry == null)
			{
				return;
			}
			this.AddInfoToList(entry, extraInfo);
			this.Recalculate();
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x006101CC File Offset: 0x0060E3CC
		private BestiaryUICollectionInfo GetUICollectionInfo(BestiaryEntry entry, ExtraBestiaryInfoPageInformation extraInfo)
		{
			IBestiaryUICollectionInfoProvider uiinfoProvider = entry.UIInfoProvider;
			BestiaryUICollectionInfo result;
			if (uiinfoProvider != null)
			{
				result = uiinfoProvider.GetEntryUICollectionInfo();
			}
			else
			{
				result = default(BestiaryUICollectionInfo);
			}
			result.OwnerEntry = entry;
			return result;
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x00610200 File Offset: 0x0060E400
		private void AddInfoToList(BestiaryEntry entry, ExtraBestiaryInfoPageInformation extraInfo)
		{
			BestiaryUICollectionInfo uicollectionInfo = this.GetUICollectionInfo(entry, extraInfo);
			IEnumerable<IGrouping<UIBestiaryEntryInfoPage.BestiaryInfoCategory, IBestiaryInfoElement>> enumerable = from x in new List<IBestiaryInfoElement>(entry.Info).GroupBy(new Func<IBestiaryInfoElement, UIBestiaryEntryInfoPage.BestiaryInfoCategory>(this.GetBestiaryInfoCategory))
			orderby x.Key
			select x;
			UIElement item = null;
			foreach (IGrouping<UIBestiaryEntryInfoPage.BestiaryInfoCategory, IBestiaryInfoElement> source in enumerable)
			{
				if (source.Count<IBestiaryInfoElement>() != 0)
				{
					bool flag = false;
					foreach (IBestiaryInfoElement bestiaryInfoElement in source.OrderByDescending(new Func<IBestiaryInfoElement, float>(this.GetIndividualElementPriority)))
					{
						UIElement uielement = bestiaryInfoElement.ProvideUIElement(uicollectionInfo);
						if (uielement != null)
						{
							this._list.Add(uielement);
							flag = true;
						}
					}
					if (flag)
					{
						UIHorizontalSeparator uihorizontalSeparator = new UIHorizontalSeparator(2, true)
						{
							Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
							Color = new Color(89, 116, 213, 255) * 0.9f
						};
						this._list.Add(uihorizontalSeparator);
						item = uihorizontalSeparator;
					}
				}
			}
			this._list.Remove(item);
		}

		// Token: 0x06003A01 RID: 14849 RVA: 0x00610364 File Offset: 0x0060E564
		private float GetIndividualElementPriority(IBestiaryInfoElement element)
		{
			IBestiaryPrioritizedElement bestiaryPrioritizedElement = element as IBestiaryPrioritizedElement;
			if (bestiaryPrioritizedElement != null)
			{
				return bestiaryPrioritizedElement.OrderPriority;
			}
			return 0f;
		}

		// Token: 0x06003A02 RID: 14850 RVA: 0x00610388 File Offset: 0x0060E588
		private UIBestiaryEntryInfoPage.BestiaryInfoCategory GetBestiaryInfoCategory(IBestiaryInfoElement element)
		{
			if (element is NPCPortraitInfoElement)
			{
				return UIBestiaryEntryInfoPage.BestiaryInfoCategory.Portrait;
			}
			if (element is FlavorTextBestiaryInfoElement)
			{
				return UIBestiaryEntryInfoPage.BestiaryInfoCategory.FlavorText;
			}
			if (element is NamePlateInfoElement)
			{
				return UIBestiaryEntryInfoPage.BestiaryInfoCategory.Nameplate;
			}
			if (element is ItemFromCatchingNPCBestiaryInfoElement)
			{
				return UIBestiaryEntryInfoPage.BestiaryInfoCategory.ItemsFromCatchingNPC;
			}
			if (element is ItemDropBestiaryInfoElement)
			{
				return UIBestiaryEntryInfoPage.BestiaryInfoCategory.ItemsFromDrops;
			}
			if (element is NPCStatsReportInfoElement || element is NPCKillCounterInfoElement)
			{
				return UIBestiaryEntryInfoPage.BestiaryInfoCategory.Stats;
			}
			return UIBestiaryEntryInfoPage.BestiaryInfoCategory.Misc;
		}

		// Token: 0x040068F8 RID: 26872
		private UIList _list;

		// Token: 0x040068F9 RID: 26873
		private UIScrollbar _scrollbar;

		// Token: 0x040068FA RID: 26874
		private bool _isScrollbarAttached;

		// Token: 0x0200066B RID: 1643
		private enum BestiaryInfoCategory
		{
			// Token: 0x040068FC RID: 26876
			Nameplate,
			// Token: 0x040068FD RID: 26877
			Portrait,
			// Token: 0x040068FE RID: 26878
			FlavorText,
			// Token: 0x040068FF RID: 26879
			Stats,
			// Token: 0x04006900 RID: 26880
			ItemsFromCatchingNPC,
			// Token: 0x04006901 RID: 26881
			ItemsFromDrops,
			// Token: 0x04006902 RID: 26882
			Misc
		}
	}
}
