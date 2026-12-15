using System;
using Terraria.DataStructures;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000954 RID: 2388
	public class Roller
	{
		// Token: 0x06004975 RID: 18805 RVA: 0x00695E5D File Offset: 0x0069405D
		public void Roll(Projectile projectile, FishingAttempt fisher)
		{
			FishingContext context = this._context;
			context.Player = Main.player[projectile.owner];
			context.Fisher = fisher;
		}

		// Token: 0x040072A7 RID: 29351
		private FishingContext _context = new FishingContext();

		// Token: 0x040072A8 RID: 29352
		private FishDropRuleList _ruleList = new FishDropRuleList();
	}
}
