using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200088A RID: 2186
	public class UIList : UIElement, IEnumerable<UIElement>, IEnumerable
	{
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060043E9 RID: 17385 RVA: 0x0064AB29 File Offset: 0x00648D29
		public int Count
		{
			get
			{
				return this._items.Count;
			}
		}

		// Token: 0x060043EA RID: 17386 RVA: 0x0064AB38 File Offset: 0x00648D38
		public UIList()
		{
			this._innerList.OverflowHidden = false;
			this._innerList.Width.Set(0f, 1f);
			this._innerList.Height.Set(0f, 1f);
			this.OverflowHidden = true;
			base.Append(this._innerList);
		}

		// Token: 0x060043EB RID: 17387 RVA: 0x0064ABBF File Offset: 0x00648DBF
		public float GetTotalHeight()
		{
			return this._innerListHeight;
		}

		// Token: 0x060043EC RID: 17388 RVA: 0x0064ABC8 File Offset: 0x00648DC8
		public void Goto(UIList.ElementSearchMethod searchMethod)
		{
			for (int i = 0; i < this._items.Count; i++)
			{
				if (searchMethod(this._items[i]))
				{
					this._scrollbar.ViewPosition = this._items[i].Top.Pixels;
					return;
				}
			}
		}

		// Token: 0x060043ED RID: 17389 RVA: 0x0064AC21 File Offset: 0x00648E21
		public virtual void Add(UIElement item)
		{
			this._items.Add(item);
			this._innerList.Append(item);
			this.UpdateOrder();
			this._innerList.Recalculate();
		}

		// Token: 0x060043EE RID: 17390 RVA: 0x0064AC4C File Offset: 0x00648E4C
		public virtual bool Remove(UIElement item)
		{
			this._innerList.RemoveChild(item);
			this.UpdateOrder();
			return this._items.Remove(item);
		}

		// Token: 0x060043EF RID: 17391 RVA: 0x0064AC6C File Offset: 0x00648E6C
		public virtual void Clear()
		{
			this._innerList.RemoveAllChildren();
			this._items.Clear();
		}

		// Token: 0x060043F0 RID: 17392 RVA: 0x0064AC84 File Offset: 0x00648E84
		public override void Recalculate()
		{
			base.Recalculate();
			this.UpdateScrollbar();
		}

		// Token: 0x060043F1 RID: 17393 RVA: 0x0064AC92 File Offset: 0x00648E92
		public override void ScrollWheel(UIScrollWheelEvent evt)
		{
			base.ScrollWheel(evt);
			if (this._scrollbar != null)
			{
				this._scrollbar.ViewPosition -= (float)evt.ScrollWheelValue;
			}
		}

		// Token: 0x060043F2 RID: 17394 RVA: 0x0064ACBC File Offset: 0x00648EBC
		public override void RecalculateChildren()
		{
			base.RecalculateChildren();
			float num = 0f;
			for (int i = 0; i < this._items.Count; i++)
			{
				float num2 = (this._items.Count == 1) ? 0f : this.ListPadding;
				this._items[i].Top.Set(num, 0f);
				this._items[i].Recalculate();
				CalculatedStyle outerDimensions = this._items[i].GetOuterDimensions();
				num += outerDimensions.Height + num2;
			}
			this._innerListHeight = num;
		}

		// Token: 0x060043F3 RID: 17395 RVA: 0x0064AD58 File Offset: 0x00648F58
		private void UpdateScrollbar()
		{
			if (this._scrollbar == null)
			{
				return;
			}
			float height = base.GetInnerDimensions().Height;
			this._scrollbar.SetView(height, this._innerListHeight);
		}

		// Token: 0x060043F4 RID: 17396 RVA: 0x0064AD8C File Offset: 0x00648F8C
		public void SetScrollbar(UIScrollbar scrollbar)
		{
			this._scrollbar = scrollbar;
			this.UpdateScrollbar();
		}

		// Token: 0x060043F5 RID: 17397 RVA: 0x0064AD9B File Offset: 0x00648F9B
		public void UpdateOrder()
		{
			if (this.ManualSortMethod != null)
			{
				this.ManualSortMethod(this._items);
			}
			else
			{
				this._items.Sort(new Comparison<UIElement>(this.SortMethod));
			}
			this.UpdateScrollbar();
		}

		// Token: 0x060043F6 RID: 17398 RVA: 0x0064ADD5 File Offset: 0x00648FD5
		public int SortMethod(UIElement item1, UIElement item2)
		{
			return item1.CompareTo(item2);
		}

		// Token: 0x060043F7 RID: 17399 RVA: 0x0064ADE0 File Offset: 0x00648FE0
		public override List<SnapPoint> GetSnapPoints()
		{
			List<SnapPoint> list = new List<SnapPoint>();
			SnapPoint item;
			if (base.GetSnapPoint(out item))
			{
				list.Add(item);
			}
			foreach (UIElement uielement in this._items)
			{
				list.AddRange(uielement.GetSnapPoints());
			}
			return list;
		}

		// Token: 0x060043F8 RID: 17400 RVA: 0x0064AE50 File Offset: 0x00649050
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this._scrollbar != null)
			{
				this._innerList.Top.Set(-this._scrollbar.GetValue(), 0f);
			}
			this.Recalculate();
		}

		// Token: 0x060043F9 RID: 17401 RVA: 0x0064AE81 File Offset: 0x00649081
		public IEnumerator<UIElement> GetEnumerator()
		{
			return ((IEnumerable<UIElement>)this._items).GetEnumerator();
		}

		// Token: 0x060043FA RID: 17402 RVA: 0x0064AE81 File Offset: 0x00649081
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<UIElement>)this._items).GetEnumerator();
		}

		// Token: 0x04006F00 RID: 28416
		protected List<UIElement> _items = new List<UIElement>();

		// Token: 0x04006F01 RID: 28417
		protected UIScrollbar _scrollbar;

		// Token: 0x04006F02 RID: 28418
		private UIElement _innerList = new UIList.UIInnerList();

		// Token: 0x04006F03 RID: 28419
		private float _innerListHeight;

		// Token: 0x04006F04 RID: 28420
		public float ListPadding = 5f;

		// Token: 0x04006F05 RID: 28421
		public Action<List<UIElement>> ManualSortMethod;

		// Token: 0x0200088B RID: 2187
		// (Invoke) Token: 0x060043FC RID: 17404
		public delegate bool ElementSearchMethod(UIElement element);

		// Token: 0x0200088C RID: 2188
		private class UIInnerList : UIElement
		{
			// Token: 0x060043FF RID: 17407 RVA: 0x0003AE5D File Offset: 0x0003905D
			public override bool ContainsPoint(Vector2 point)
			{
				return true;
			}

			// Token: 0x06004400 RID: 17408 RVA: 0x0064AE90 File Offset: 0x00649090
			protected override void DrawChildren(SpriteBatch spriteBatch)
			{
				Vector2 position = base.Parent.GetDimensions().Position();
				Vector2 dimensions = new Vector2(base.Parent.GetDimensions().Width, base.Parent.GetDimensions().Height);
				foreach (UIElement uielement in this.Elements)
				{
					Vector2 position2 = uielement.GetDimensions().Position();
					Vector2 dimensions2 = new Vector2(uielement.GetDimensions().Width, uielement.GetDimensions().Height);
					if (Collision.CheckAABBvAABBCollision(position, dimensions, position2, dimensions2))
					{
						uielement.Draw(spriteBatch);
					}
				}
			}

			// Token: 0x06004401 RID: 17409 RVA: 0x0064AF60 File Offset: 0x00649160
			public override Rectangle GetViewCullingArea()
			{
				return base.Parent.GetDimensions().ToRectangle();
			}
		}
	}
}
