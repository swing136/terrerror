using System;
using Microsoft.Xna.Framework;
using Terraria.Achievements;

namespace Terraria.UI
{
	// Token: 0x0200022C RID: 556
	public class AchievementAdvisorCard
	{
		// Token: 0x06001FB3 RID: 8115 RVA: 0x0053217C File Offset: 0x0053037C
		public AchievementAdvisorCard(Achievement achievement, float order)
		{
			this.achievement = achievement;
			this.order = order;
			this.achievementIndex = Main.Achievements.GetIconIndex(achievement.Name);
			this.frame = new Rectangle(this.achievementIndex % 8 * 66, this.achievementIndex / 8 * 66, 64, 64);
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x005321D8 File Offset: 0x005303D8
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

		// Token: 0x040019B8 RID: 6584
		private const int _iconSize = 64;

		// Token: 0x040019B9 RID: 6585
		private const int _iconSizeWithSpace = 66;

		// Token: 0x040019BA RID: 6586
		private const int _iconsPerRow = 8;

		// Token: 0x040019BB RID: 6587
		public Achievement achievement;

		// Token: 0x040019BC RID: 6588
		public float order;

		// Token: 0x040019BD RID: 6589
		public Rectangle frame;

		// Token: 0x040019BE RID: 6590
		public int achievementIndex;
	}
}
