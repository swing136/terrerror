using System;

namespace Terraria.Social.Base
{
	// Token: 0x0200030D RID: 781
	public abstract class DLCSocialModule : ISocialModule
	{
		// Token: 0x06002441 RID: 9281
		public abstract void Initialize();

		// Token: 0x06002442 RID: 9282
		public abstract void Shutdown();

		// Token: 0x06002443 RID: 9283
		public abstract bool HasDLC(DLCName dlc);
	}
}
