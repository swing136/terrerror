using System;

namespace Terraria.Net
{
	// Token: 0x02000363 RID: 867
	public abstract class RemoteAddress
	{
		// Token: 0x060026CC RID: 9932
		public abstract string GetIdentifier();

		// Token: 0x060026CD RID: 9933
		public abstract string GetFriendlyName();

		// Token: 0x060026CE RID: 9934
		public abstract bool IsLocalHost();

		// Token: 0x04001EFE RID: 7934
		public AddressType Type;
	}
}
