using System;
using Microsoft.Xna.Framework;
using Terraria.Achievements;

namespace Terraria.UI
{
	// Token: 0x020001CF RID: 463
	public class AchievementAdvisorCard
	{
		// Token: 0x06001BB9 RID: 7097 RVA: 0x005081D0 File Offset: 0x005063D0
		public AchievementAdvisorCard(Achievement achievement, float order)
		{
			this.achievement = achievement;
			this.order = order;
			this.achievementIndex = Main.Achievements.GetIconIndex(achievement.Name);
			this.frame = new Rectangle(this.achievementIndex % 8 * 66, this.achievementIndex / 8 * 66, 64, 64);
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x0050822C File Offset: 0x0050642C
		public bool IsAchievableInWorld()
		{
			string name = this.achievement.Name;
			if (name == "MASTERMIND")
			{
				return WorldGen.crimson;
			}
			if (!(name == "WORM_FODDER"))
			{
				return !(name == "PLAY_ON_A_SPECIAL_SEED") || Main.specialSeedWorld;
			}
			return !WorldGen.crimson;
		}

		// Token: 0x04001718 RID: 5912
		private const int _iconSize = 64;

		// Token: 0x04001719 RID: 5913
		private const int _iconSizeWithSpace = 66;

		// Token: 0x0400171A RID: 5914
		private const int _iconsPerRow = 8;

		// Token: 0x0400171B RID: 5915
		public Achievement achievement;

		// Token: 0x0400171C RID: 5916
		public float order;

		// Token: 0x0400171D RID: 5917
		public Rectangle frame;

		// Token: 0x0400171E RID: 5918
		public int achievementIndex;
	}
}
