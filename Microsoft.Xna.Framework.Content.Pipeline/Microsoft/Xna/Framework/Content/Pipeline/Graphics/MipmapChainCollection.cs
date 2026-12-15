using System;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000E2 RID: 226
	public sealed class MipmapChainCollection : Collection<MipmapChain>
	{
		// Token: 0x06000547 RID: 1351 RVA: 0x0001B2AC File Offset: 0x0001A6AC
		internal MipmapChainCollection(int initialSize, bool fixedSize)
		{
			for (int i = 0; i < initialSize; i++)
			{
				base.Add(new MipmapChain());
			}
			this.fixedSize = fixedSize;
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0001B2E0 File Offset: 0x0001A6E0
		protected override void ClearItems()
		{
			if (this.fixedSize)
			{
				throw new NotSupportedException(Resources.CantResizeMipmapChainCollection);
			}
			base.ClearItems();
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0001B308 File Offset: 0x0001A708
		protected override void InsertItem(int index, MipmapChain item)
		{
			if (this.fixedSize)
			{
				throw new NotSupportedException(Resources.CantResizeMipmapChainCollection);
			}
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0001B340 File Offset: 0x0001A740
		protected override void RemoveItem(int index)
		{
			if (this.fixedSize)
			{
				throw new NotSupportedException(Resources.CantResizeMipmapChainCollection);
			}
			base.RemoveItem(index);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001B368 File Offset: 0x0001A768
		protected override void SetItem(int index, MipmapChain item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}

		// Token: 0x040002BA RID: 698
		private bool fixedSize;
	}
}
