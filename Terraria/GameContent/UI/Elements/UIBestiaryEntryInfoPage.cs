using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Bestiary;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000859 RID: 2137
	public class UIBestiaryEntryInfoPage : UIPanel
	{
		// Token: 0x0600429F RID: 17055 RVA: 0x00640DE4 File Offset: 0x0063EFE4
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

		// Token: 0x060042A0 RID: 17056 RVA: 0x00640F50 File Offset: 0x0063F150
		public void UpdateScrollbar(int scrollWheelValue)
		{
			if (this._scrollbar != null)
			{
				this._scrollbar.ViewPosition -= (float)scrollWheelValue;
			}
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x00640F70 File Offset: 0x0063F170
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

		// Token: 0x060042A2 RID: 17058 RVA: 0x0000B7AA File Offset: 0x000099AA
		private void ManualIfnoSortingMethod(List<UIElement> list)
		{
		}

		// Token: 0x060042A3 RID: 17059 RVA: 0x00640FDF File Offset: 0x0063F1DF
		public override void Recalculate()
		{
			base.Recalculate();
			this.CheckScrollBar();
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x00640FF0 File Offset: 0x0063F1F0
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

		// Token: 0x060042A5 RID: 17061 RVA: 0x00641089 File Offset: 0x0063F289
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

		// Token: 0x060042A6 RID: 17062 RVA: 0x006410A8 File Offset: 0x0063F2A8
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

		// Token: 0x060042A7 RID: 17063 RVA: 0x006410DC File Offset: 0x0063F2DC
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

		// Token: 0x060042A8 RID: 17064 RVA: 0x00641240 File Offset: 0x0063F440
		private float GetIndividualElementPriority(IBestiaryInfoElement element)
		{
			IBestiaryPrioritizedElement bestiaryPrioritizedElement = element as IBestiaryPrioritizedElement;
			if (bestiaryPrioritizedElement != null)
			{
				return bestiaryPrioritizedElement.OrderPriority;
			}
			return 0f;
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x00641264 File Offset: 0x0063F464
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

		// Token: 0x04006DBD RID: 28093
		private UIList _list;

		// Token: 0x04006DBE RID: 28094
		private UIScrollbar _scrollbar;

		// Token: 0x04006DBF RID: 28095
		private bool _isScrollbarAttached;

		// Token: 0x0200085A RID: 2138
		private enum BestiaryInfoCategory
		{
			// Token: 0x04006DC1 RID: 28097
			Nameplate,
			// Token: 0x04006DC2 RID: 28098
			Portrait,
			// Token: 0x04006DC3 RID: 28099
			FlavorText,
			// Token: 0x04006DC4 RID: 28100
			Stats,
			// Token: 0x04006DC5 RID: 28101
			ItemsFromCatchingNPC,
			// Token: 0x04006DC6 RID: 28102
			ItemsFromDrops,
			// Token: 0x04006DC7 RID: 28103
			Misc
		}
	}
}
