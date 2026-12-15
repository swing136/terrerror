using System;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009DD RID: 2525
	public class NPCNetIdBestiaryInfoElement : IBestiaryInfoElement, IBestiaryEntryDisplayIndex
	{
		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06004C19 RID: 19481 RVA: 0x006BD013 File Offset: 0x006BB213
		// (set) Token: 0x06004C1A RID: 19482 RVA: 0x006BD01B File Offset: 0x006BB21B
		public int NetId { get; private set; }

		// Token: 0x06004C1B RID: 19483 RVA: 0x006BD024 File Offset: 0x006BB224
		public NPCNetIdBestiaryInfoElement(int npcNetId)
		{
			this.NetId = npcNetId;
		}

		// Token: 0x06004C1C RID: 19484 RVA: 0x00323B1B File Offset: 0x00321D1B
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06004C1D RID: 19485 RVA: 0x006BD033 File Offset: 0x006BB233
		public int BestiaryDisplayIndex
		{
			get
			{
				return ContentSamples.NpcBestiarySortingId[this.NetId];
			}
		}
	}
}
