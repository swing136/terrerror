using System;
using Terraria.UI;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x02000815 RID: 2069
	public class UISortableElement : UIElement
	{
		// Token: 0x06004060 RID: 16480 RVA: 0x0062FCD9 File Offset: 0x0062DED9
		public UISortableElement(int index)
		{
			this.OrderIndex = index;
		}

		// Token: 0x06004061 RID: 16481 RVA: 0x0062FCE8 File Offset: 0x0062DEE8
		public override int CompareTo(object obj)
		{
			UISortableElement uisortableElement = obj as UISortableElement;
			if (uisortableElement != null)
			{
				return this.OrderIndex.CompareTo(uisortableElement.OrderIndex);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x04006BE9 RID: 27625
		public int OrderIndex;
	}
}
