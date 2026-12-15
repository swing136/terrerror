using System;

namespace Microsoft.Xna.Framework.Input.Touch
{
	// Token: 0x02000075 RID: 117
	public struct TouchPanelCapabilities
	{
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x00024B5D File Offset: 0x00022D5D
		// (set) Token: 0x060010FE RID: 4350 RVA: 0x00024B65 File Offset: 0x00022D65
		public bool IsConnected { get; private set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x00024B6E File Offset: 0x00022D6E
		// (set) Token: 0x06001100 RID: 4352 RVA: 0x00024B76 File Offset: 0x00022D76
		public int MaximumTouchCount { get; private set; }

		// Token: 0x06001101 RID: 4353 RVA: 0x00024B7F File Offset: 0x00022D7F
		internal TouchPanelCapabilities(bool isConnected, int maximumTouchCount)
		{
			this = default(TouchPanelCapabilities);
			this.IsConnected = isConnected;
			this.MaximumTouchCount = maximumTouchCount;
		}
	}
}
