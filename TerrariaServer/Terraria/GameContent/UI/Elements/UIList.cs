using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006AC RID: 1708
	public class UIList : UIElement, IEnumerable<UIElement>, IEnumerable
	{
		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06003BB3 RID: 15283 RVA: 0x0061CA19 File Offset: 0x0061AC19
		public int Count
		{
			get
			{
				return this._items.Count;
			}
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x0061CA28 File Offset: 0x0061AC28
		public UIList()
		{
			this._innerList.OverflowHidden = false;
			this._innerList.Width.Set(0f, 1f);
			this._innerList.Height.Set(0f, 1f);
			this.OverflowHidden = true;
			base.Append(this._innerList);
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x0061CAAF File Offset: 0x0061ACAF
		public float GetTotalHeight()
		{
			return this._innerListHeight;
		}

		// Token: 0x06003BB6 RID: 15286 RVA: 0x0061CAB8 File Offset: 0x0061ACB8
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

		// Token: 0x06003BB7 RID: 15287 RVA: 0x0061CB11 File Offset: 0x0061AD11
		public virtual void Add(UIElement item)
		{
			this._items.Add(item);
			this._innerList.Append(item);
			this.UpdateOrder();
			this._innerList.Recalculate();
		}

		// Token: 0x06003BB8 RID: 15288 RVA: 0x0061CB3C File Offset: 0x0061AD3C
		public virtual bool Remove(UIElement item)
		{
			this._innerList.RemoveChild(item);
			this.UpdateOrder();
			return this._items.Remove(item);
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x0061CB5C File Offset: 0x0061AD5C
		public virtual void Clear()
		{
			this._innerList.RemoveAllChildren();
			this._items.Clear();
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x0061CB74 File Offset: 0x0061AD74
		public override void Recalculate()
		{
			base.Recalculate();
			this.UpdateScrollbar();
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x0061CB82 File Offset: 0x0061AD82
		public override void ScrollWheel(UIScrollWheelEvent evt)
		{
			base.ScrollWheel(evt);
			if (this._scrollbar != null)
			{
				this._scrollbar.ViewPosition -= (float)evt.ScrollWheelValue;
			}
		}

		// Token: 0x06003BBC RID: 15292 RVA: 0x0061CBAC File Offset: 0x0061ADAC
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

		// Token: 0x06003BBD RID: 15293 RVA: 0x0061CC48 File Offset: 0x0061AE48
		private void UpdateScrollbar()
		{
			if (this._scrollbar == null)
			{
				return;
			}
			float height = base.GetInnerDimensions().Height;
			this._scrollbar.SetView(height, this._innerListHeight);
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x0061CC7C File Offset: 0x0061AE7C
		public void SetScrollbar(UIScrollbar scrollbar)
		{
			this._scrollbar = scrollbar;
			this.UpdateScrollbar();
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x0061CC8B File Offset: 0x0061AE8B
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

		// Token: 0x06003BC0 RID: 15296 RVA: 0x0061CCC5 File Offset: 0x0061AEC5
		public int SortMethod(UIElement item1, UIElement item2)
		{
			return item1.CompareTo(item2);
		}

		// Token: 0x06003BC1 RID: 15297 RVA: 0x0061CCD0 File Offset: 0x0061AED0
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

		// Token: 0x06003BC2 RID: 15298 RVA: 0x0061CD40 File Offset: 0x0061AF40
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this._scrollbar != null)
			{
				this._innerList.Top.Set(-this._scrollbar.GetValue(), 0f);
			}
			this.Recalculate();
		}

		// Token: 0x06003BC3 RID: 15299 RVA: 0x0061CD71 File Offset: 0x0061AF71
		public IEnumerator<UIElement> GetEnumerator()
		{
			return ((IEnumerable<UIElement>)this._items).GetEnumerator();
		}

		// Token: 0x06003BC4 RID: 15300 RVA: 0x0061CD71 File Offset: 0x0061AF71
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<UIElement>)this._items).GetEnumerator();
		}

		// Token: 0x04006A7B RID: 27259
		protected List<UIElement> _items = new List<UIElement>();

		// Token: 0x04006A7C RID: 27260
		protected UIScrollbar _scrollbar;

		// Token: 0x04006A7D RID: 27261
		private UIElement _innerList = new UIList.UIInnerList();

		// Token: 0x04006A7E RID: 27262
		private float _innerListHeight;

		// Token: 0x04006A7F RID: 27263
		public float ListPadding = 5f;

		// Token: 0x04006A80 RID: 27264
		public Action<List<UIElement>> ManualSortMethod;

		// Token: 0x020006AD RID: 1709
		// (Invoke) Token: 0x06003BC6 RID: 15302
		public delegate bool ElementSearchMethod(UIElement element);

		// Token: 0x020006AE RID: 1710
		private class UIInnerList : UIElement
		{
			// Token: 0x06003BC9 RID: 15305 RVA: 0x0012871C File Offset: 0x0012691C
			public override bool ContainsPoint(Vector2 point)
			{
				return true;
			}

			// Token: 0x06003BCA RID: 15306 RVA: 0x0061CD80 File Offset: 0x0061AF80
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

			// Token: 0x06003BCB RID: 15307 RVA: 0x0061CE50 File Offset: 0x0061B050
			public override Rectangle GetViewCullingArea()
			{
				return base.Parent.GetDimensions().ToRectangle();
			}
		}
	}
}
