using System;
using Terraria.Localization;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000823 RID: 2083
	public class ItemVariantCondition
	{
		// Token: 0x06004260 RID: 16992 RVA: 0x006421B3 File Offset: 0x006403B3
		public ItemVariantCondition(NetworkText description, ItemVariantCondition.Condition condition)
		{
			this.Description = description;
			this.IsMet = condition;
		}

		// Token: 0x06004261 RID: 16993 RVA: 0x006421C9 File Offset: 0x006403C9
		public override string ToString()
		{
			return this.Description.ToString();
		}

		// Token: 0x04006DE1 RID: 28129
		public readonly NetworkText Description;

		// Token: 0x04006DE2 RID: 28130
		public readonly ItemVariantCondition.Condition IsMet;

		// Token: 0x02000824 RID: 2084
		// (Invoke) Token: 0x06004263 RID: 16995
		public delegate bool Condition();
	}
}
