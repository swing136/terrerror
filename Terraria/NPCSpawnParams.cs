using System;

namespace Terraria
{
	// Token: 0x0200007D RID: 125
	public struct NPCSpawnParams
	{
		// Token: 0x0600069E RID: 1694 RVA: 0x0017E490 File Offset: 0x0017C690
		public NPCSpawnParams WithScale(float scaleOverride)
		{
			return new NPCSpawnParams
			{
				sizeScaleOverride = new float?(scaleOverride),
				playerCountForMultiplayerDifficultyOverride = this.playerCountForMultiplayerDifficultyOverride,
				difficultyOverride = this.difficultyOverride
			};
		}

		// Token: 0x040004A2 RID: 1186
		public float? sizeScaleOverride;

		// Token: 0x040004A3 RID: 1187
		public int? playerCountForMultiplayerDifficultyOverride;

		// Token: 0x040004A4 RID: 1188
		public float? difficultyOverride;
	}
}
