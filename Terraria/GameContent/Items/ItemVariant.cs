using System;
using Terraria.Localization;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200093F RID: 2367
	public class ItemVariant
	{
		// Token: 0x060048EE RID: 18670 RVA: 0x0069361F File Offset: 0x0069181F
		public ItemVariant(NetworkText description)
		{
			this.Description = description;
		}

		// Token: 0x060048EF RID: 18671 RVA: 0x0069362E File Offset: 0x0069182E
		public override string ToString()
		{
			return this.Description.ToString();
		}

		// Token: 0x0400722B RID: 29227
		public readonly NetworkText Description;
	}
}
