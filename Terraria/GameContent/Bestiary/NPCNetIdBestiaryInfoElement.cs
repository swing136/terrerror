using System;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200075C RID: 1884
	public class NPCNetIdBestiaryInfoElement : IBestiaryInfoElement, IBestiaryEntryDisplayIndex
	{
		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06003A9F RID: 15007 RVA: 0x005FCF83 File Offset: 0x005FB183
		// (set) Token: 0x06003AA0 RID: 15008 RVA: 0x005FCF8B File Offset: 0x005FB18B
		public int NetId { get; private set; }

		// Token: 0x06003AA1 RID: 15009 RVA: 0x005FCF94 File Offset: 0x005FB194
		public NPCNetIdBestiaryInfoElement(int npcNetId)
		{
			this.NetId = npcNetId;
		}

		// Token: 0x06003AA2 RID: 15010 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06003AA3 RID: 15011 RVA: 0x005FCFA3 File Offset: 0x005FB1A3
		public int BestiaryDisplayIndex
		{
			get
			{
				return ContentSamples.NpcBestiarySortingId[this.NetId];
			}
		}
	}
}
