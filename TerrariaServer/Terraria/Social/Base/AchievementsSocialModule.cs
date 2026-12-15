using System;

namespace Terraria.Social.Base
{
	// Token: 0x0200031D RID: 797
	public abstract class AchievementsSocialModule : ISocialModule
	{
		// Token: 0x0600249A RID: 9370
		public abstract void Initialize();

		// Token: 0x0600249B RID: 9371
		public abstract void Shutdown();

		// Token: 0x0600249C RID: 9372
		public abstract byte[] GetEncryptionKey();

		// Token: 0x0600249D RID: 9373
		public abstract string GetSavePath();

		// Token: 0x0600249E RID: 9374
		public abstract void UpdateIntStat(string name, int value);

		// Token: 0x0600249F RID: 9375
		public abstract void UpdateFloatStat(string name, float value);

		// Token: 0x060024A0 RID: 9376
		public abstract void CompleteAchievement(string name);

		// Token: 0x060024A1 RID: 9377
		public abstract bool IsAchievementCompleted(string name);

		// Token: 0x060024A2 RID: 9378
		public abstract void StoreStats();
	}
}
