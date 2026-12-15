using System;

namespace Terraria.Social.Base
{
	// Token: 0x0200035A RID: 858
	public abstract class DLCSocialModule : ISocialModule
	{
		// Token: 0x060027E6 RID: 10214
		public abstract void Initialize();

		// Token: 0x060027E7 RID: 10215
		public abstract void Shutdown();

		// Token: 0x060027E8 RID: 10216
		public abstract bool HasDLC(DLCName dlc);
	}
}
