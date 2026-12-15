using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Bestiary;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000661 RID: 1633
	public class UIBestiaryEntryGrid : UIElement
	{
		// Token: 0x1400004E RID: 78
		// (add) Token: 0x060039C6 RID: 14790 RVA: 0x0060E7B0 File Offset: 0x0060C9B0
		// (remove) Token: 0x060039C7 RID: 14791 RVA: 0x0060E7E8 File Offset: 0x0060C9E8
		public event Action OnGridContentsChanged;

		// Token: 0x060039C8 RID: 14792 RVA: 0x0060E820 File Offset: 0x0060CA20
		public UIBestiaryEntryGrid(List<BestiaryEntry> workingSet, UIElement.MouseEvent clickOnEntryEvent)
		{
			this.Width = new StyleDimension(0f, 1f);
			this.Height = new StyleDimension(0f, 1f);
			this._workingSetEntries = workingSet;
			this._clickOnEntryEvent = clickOnEntryEvent;
			base.SetPadding(0f);
			this.UpdateEntries();
			this.FillBestiarySpaceWithEntries();
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x0060E882 File Offset: 0x0060CA82
		public void UpdateEntries()
		{
			this._lastEntry = this._workingSetEntries.Count;
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x0060E898 File Offset: 0x0060CA98
		public void FillBestiarySpaceWithEntries()
		{
			base.RemoveAllChildren();
			this.UpdateEntries();
			int num;
			int num2;
			int num3;
			this.GetEntriesToShow(out num, out num2, out num3);
			this.FixBestiaryRange(0, num3);
			int atEntryIndex = this._atEntryIndex;
			int num4 = Math.Min(this._lastEntry, atEntryIndex + num3);
			List<BestiaryEntry> list = new List<BestiaryEntry>();
			for (int i = atEntryIndex; i < num4; i++)
			{
				list.Add(this._workingSetEntries[i]);
			}
			int num5 = 0;
			float num6 = 0.5f / (float)num;
			float num7 = 0.5f / (float)num2;
			for (int j = 0; j < num2; j++)
			{
				int num8 = 0;
				while (num8 < num && num5 < list.Count)
				{
					UIElement uielement = new UIBestiaryEntryButton(list[num5], false);
					num5++;
					uielement.OnLeftClick += this._clickOnEntryEvent;
					uielement.VAlign = (uielement.HAlign = 0.5f);
					uielement.Left.Set(0f, (float)num8 / (float)num - 0.5f + num6);
					uielement.Top.Set(0f, (float)j / (float)num2 - 0.5f + num7);
					uielement.SetSnapPoint("Entries", num5, new Vector2?(new Vector2(0.2f, 0.7f)), null);
					base.Append(uielement);
					num8++;
				}
			}
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x0060EA09 File Offset: 0x0060CC09
		public override void Recalculate()
		{
			base.Recalculate();
			this.FillBestiarySpaceWithEntries();
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x0060EA18 File Offset: 0x0060CC18
		public void GetEntriesToShow(out int maxEntriesWidth, out int maxEntriesHeight, out int maxEntriesToHave)
		{
			Rectangle rectangle = base.GetDimensions().ToRectangle();
			maxEntriesWidth = rectangle.Width / 72;
			maxEntriesHeight = rectangle.Height / 72;
			int num = 0;
			maxEntriesToHave = maxEntriesWidth * maxEntriesHeight - num;
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x0060EA58 File Offset: 0x0060CC58
		public string GetRangeText()
		{
			int num;
			int num2;
			int num3;
			this.GetEntriesToShow(out num, out num2, out num3);
			int atEntryIndex = this._atEntryIndex;
			int num4 = Math.Min(this._lastEntry, atEntryIndex + num3);
			int num5 = Math.Min(atEntryIndex + 1, num4);
			return string.Format("{0}-{1} ({2})", num5, num4, this._lastEntry);
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x0060EAB8 File Offset: 0x0060CCB8
		public void MakeButtonGoByOffset(UIElement element, int howManyPages)
		{
			element.OnLeftClick += delegate(UIMouseEvent e, UIElement v)
			{
				this.OffsetLibraryByPages(howManyPages);
			};
		}

		// Token: 0x060039CF RID: 14799 RVA: 0x0060EAEC File Offset: 0x0060CCEC
		public void OffsetLibraryByPages(int howManyPages)
		{
			int num;
			int num2;
			int num3;
			this.GetEntriesToShow(out num, out num2, out num3);
			this.OffsetLibrary(howManyPages * num3);
		}

		// Token: 0x060039D0 RID: 14800 RVA: 0x0060EB10 File Offset: 0x0060CD10
		public void OffsetLibrary(int offset)
		{
			int num;
			int num2;
			int maxEntriesToHave;
			this.GetEntriesToShow(out num, out num2, out maxEntriesToHave);
			this.FixBestiaryRange(offset, maxEntriesToHave);
			this.FillBestiarySpaceWithEntries();
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x0060EB37 File Offset: 0x0060CD37
		private void FixBestiaryRange(int offset, int maxEntriesToHave)
		{
			this._atEntryIndex = Utils.Clamp<int>(this._atEntryIndex + offset, 0, Math.Max(0, this._lastEntry - maxEntriesToHave));
			if (this.OnGridContentsChanged != null)
			{
				this.OnGridContentsChanged();
			}
		}

		// Token: 0x040068D1 RID: 26833
		private List<BestiaryEntry> _workingSetEntries;

		// Token: 0x040068D2 RID: 26834
		private UIElement.MouseEvent _clickOnEntryEvent;

		// Token: 0x040068D3 RID: 26835
		private int _atEntryIndex;

		// Token: 0x040068D4 RID: 26836
		private int _lastEntry;
	}
}
