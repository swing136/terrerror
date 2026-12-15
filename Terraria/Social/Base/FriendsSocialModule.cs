using System;

namespace Terraria.Social.Base
{
	// Token: 0x02000371 RID: 881
	public abstract class FriendsSocialModule : ISocialModule
	{
		// Token: 0x0600285F RID: 10335
		public abstract string GetUsername();

		// Token: 0x06002860 RID: 10336
		public abstract void OpenJoinInterface();

		// Token: 0x06002861 RID: 10337
		public abstract void Initialize();

		// Token: 0x06002862 RID: 10338
		public abstract void Shutdown();
	}
}
