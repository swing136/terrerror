using System;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005A6 RID: 1446
	public class CustomFlagCondition : AchievementCondition
	{
		// Token: 0x060032FE RID: 13054 RVA: 0x005D2803 File Offset: 0x005D0A03
		private CustomFlagCondition(string name) : base(name)
		{
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x005D280C File Offset: 0x005D0A0C
		public static AchievementCondition Create(string name)
		{
			return new CustomFlagCondition(name);
		}
	}
}
