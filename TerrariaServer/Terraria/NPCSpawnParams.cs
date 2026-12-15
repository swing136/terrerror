using System;

namespace Terraria
{
	// Token: 0x0200008C RID: 140
	public struct NPCSpawnParams
	{
		// Token: 0x0600097B RID: 2427 RVA: 0x00165394 File Offset: 0x00163594
		public NPCSpawnParams WithScale(float scaleOverride)
		{
			return new NPCSpawnParams
			{
				sizeScaleOverride = new float?(scaleOverride),
				playerCountForMultiplayerDifficultyOverride = this.playerCountForMultiplayerDifficultyOverride,
				difficultyOverride = this.difficultyOverride
			};
		}

		// Token: 0x04000A14 RID: 2580
		public float? sizeScaleOverride;

		// Token: 0x04000A15 RID: 2581
		public int? playerCountForMultiplayerDifficultyOverride;

		// Token: 0x04000A16 RID: 2582
		public float? difficultyOverride;
	}
}
