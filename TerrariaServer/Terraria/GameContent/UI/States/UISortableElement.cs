using System;
using Terraria.UI;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x02000631 RID: 1585
	public class UISortableElement : UIElement
	{
		// Token: 0x060037F9 RID: 14329 RVA: 0x005FFED0 File Offset: 0x005FE0D0
		public UISortableElement(int index)
		{
			this.OrderIndex = index;
		}

		// Token: 0x060037FA RID: 14330 RVA: 0x005FFEE0 File Offset: 0x005FE0E0
		public override int CompareTo(object obj)
		{
			UISortableElement uisortableElement = obj as UISortableElement;
			if (uisortableElement != null)
			{
				return this.OrderIndex.CompareTo(uisortableElement.OrderIndex);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x0400673D RID: 26429
		public int OrderIndex;
	}
}
