using System;

namespace Terraria.Net
{
	// Token: 0x0200037B RID: 891
	public abstract class RemoteAddress
	{
		// Token: 0x06002896 RID: 10390
		public abstract string GetIdentifier();

		// Token: 0x06002897 RID: 10391
		public abstract string GetFriendlyName();

		// Token: 0x06002898 RID: 10392
		public abstract bool IsLocalHost();

		// Token: 0x0400203E RID: 8254
		public AddressType Type;
	}
}
