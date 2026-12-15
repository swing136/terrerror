using System;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000E1 RID: 225
	[ContentSerializerCollectionItemName("Mipmap")]
	public sealed class MipmapChain : Collection<BitmapContent>
	{
		// Token: 0x06000542 RID: 1346 RVA: 0x0001B220 File Offset: 0x0001A620
		public MipmapChain()
		{
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001B234 File Offset: 0x0001A634
		public MipmapChain(BitmapContent bitmap)
		{
			base.Add(bitmap);
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001B250 File Offset: 0x0001A650
		public static implicit operator MipmapChain(BitmapContent bitmap)
		{
			return new MipmapChain(bitmap);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001B264 File Offset: 0x0001A664
		protected override void InsertItem(int index, BitmapContent item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001B288 File Offset: 0x0001A688
		protected override void SetItem(int index, BitmapContent item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}
	}
}
