using System;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000A4 RID: 164
	public abstract class ChildCollection<TParent, TChild> : Collection<TChild> where TParent : class where TChild : class
	{
		// Token: 0x06000355 RID: 853 RVA: 0x00015080 File Offset: 0x00014480
		protected ChildCollection(TParent parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			this.parentNode = parent;
		}

		// Token: 0x06000356 RID: 854
		protected abstract TParent GetParent(TChild child);

		// Token: 0x06000357 RID: 855
		protected abstract void SetParent(TChild child, TParent parent);

		// Token: 0x06000358 RID: 856 RVA: 0x000150B0 File Offset: 0x000144B0
		protected override void ClearItems()
		{
			foreach (TChild child in this)
			{
				this.SetParent(child, default(TParent));
			}
			base.ClearItems();
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00015114 File Offset: 0x00014514
		protected override void InsertItem(int index, TChild item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (this.GetParent(item) != null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ChildAlreadyHasParent, new object[]
				{
					item
				}));
			}
			base.InsertItem(index, item);
			this.SetParent(item, this.parentNode);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00015180 File Offset: 0x00014580
		protected override void RemoveItem(int index)
		{
			TChild child = base[index];
			base.RemoveItem(index);
			this.SetParent(child, default(TParent));
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000151AC File Offset: 0x000145AC
		protected override void SetItem(int index, TChild item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			TChild tchild = base[index];
			if (!object.ReferenceEquals(tchild, item))
			{
				if (this.GetParent(item) != null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ChildAlreadyHasParent, new object[]
					{
						item
					}));
				}
				base.SetItem(index, item);
				this.SetParent(tchild, default(TParent));
				this.SetParent(item, this.parentNode);
			}
		}

		// Token: 0x04000236 RID: 566
		private TParent parentNode;
	}
}
