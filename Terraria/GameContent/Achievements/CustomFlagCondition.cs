using System;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005B3 RID: 1459
	public class CustomFlagCondition : AchievementCondition
	{
		// Token: 0x06003307 RID: 13063 RVA: 0x005D4507 File Offset: 0x005D2707
		private CustomFlagCondition(string name) : base(name)
		{
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x005D4510 File Offset: 0x005D2710
		public static AchievementCondition Create(string name)
		{
			return new CustomFlagCondition(name);
		}
	}
}
