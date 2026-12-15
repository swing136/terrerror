using System;
using Terraria.Localization;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000940 RID: 2368
	public class ItemVariantCondition
	{
		// Token: 0x060048F0 RID: 18672 RVA: 0x0069363B File Offset: 0x0069183B
		public ItemVariantCondition(NetworkText description, ItemVariantCondition.Condition condition)
		{
			this.Description = description;
			this.IsMet = condition;
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x00693651 File Offset: 0x00691851
		public override string ToString()
		{
			return this.Description.ToString();
		}

		// Token: 0x0400722C RID: 29228
		public readonly NetworkText Description;

		// Token: 0x0400722D RID: 29229
		public readonly ItemVariantCondition.Condition IsMet;

		// Token: 0x02000941 RID: 2369
		// (Invoke) Token: 0x060048F3 RID: 18675
		public delegate bool Condition();
	}
}
