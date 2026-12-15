using System;
using Terraria.Localization;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000822 RID: 2082
	public class ItemVariant
	{
		// Token: 0x0600425E RID: 16990 RVA: 0x00642197 File Offset: 0x00640397
		public ItemVariant(NetworkText description)
		{
			this.Description = description;
		}

		// Token: 0x0600425F RID: 16991 RVA: 0x006421A6 File Offset: 0x006403A6
		public override string ToString()
		{
			return this.Description.ToString();
		}

		// Token: 0x04006DE0 RID: 28128
		public readonly NetworkText Description;
	}
}
