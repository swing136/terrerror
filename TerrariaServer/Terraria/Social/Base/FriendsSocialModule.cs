using System;

namespace Terraria.Social.Base
{
	// Token: 0x0200031F RID: 799
	public abstract class FriendsSocialModule : ISocialModule
	{
		// Token: 0x060024B5 RID: 9397
		public abstract string GetUsername();

		// Token: 0x060024B6 RID: 9398
		public abstract void OpenJoinInterface();

		// Token: 0x060024B7 RID: 9399
		public abstract void Initialize();

		// Token: 0x060024B8 RID: 9400
		public abstract void Shutdown();
	}
}
