using System;

namespace Open.Nat
{
	// Token: 0x0200000D RID: 13
	internal class DeviceEventArgs : EventArgs
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00002BF7 File Offset: 0x00000DF7
		public DeviceEventArgs(NatDevice device)
		{
			this.Device = device;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002C06 File Offset: 0x00000E06
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002C0E File Offset: 0x00000E0E
		public NatDevice Device { get; private set; }
	}
}
