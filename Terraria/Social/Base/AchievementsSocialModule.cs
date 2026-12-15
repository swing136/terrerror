using System;

namespace Terraria.Social.Base
{
	// Token: 0x02000373 RID: 883
	public abstract class AchievementsSocialModule : ISocialModule
	{
		// Token: 0x06002875 RID: 10357
		public abstract void Initialize();

		// Token: 0x06002876 RID: 10358
		public abstract void Shutdown();

		// Token: 0x06002877 RID: 10359
		public abstract byte[] GetEncryptionKey();

		// Token: 0x06002878 RID: 10360
		public abstract string GetSavePath();

		// Token: 0x06002879 RID: 10361
		public abstract void UpdateIntStat(string name, int value);

		// Token: 0x0600287A RID: 10362
		public abstract void UpdateFloatStat(string name, float value);

		// Token: 0x0600287B RID: 10363
		public abstract void CompleteAchievement(string name);

		// Token: 0x0600287C RID: 10364
		public abstract bool IsAchievementCompleted(string name);

		// Token: 0x0600287D RID: 10365
		public abstract void StoreStats();
	}
}
