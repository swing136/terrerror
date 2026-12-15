using System;
using Terraria.DataStructures;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x02000845 RID: 2117
	public class Roller
	{
		// Token: 0x06004333 RID: 17203 RVA: 0x0064562D File Offset: 0x0064382D
		public void Roll(Projectile projectile, FishingAttempt fisher)
		{
			FishingContext context = this._context;
			context.Player = Main.player[projectile.owner];
			context.Fisher = fisher;
		}

		// Token: 0x04006E72 RID: 28274
		private FishingContext _context = new FishingContext();

		// Token: 0x04006E73 RID: 28275
		private FishDropRuleList _ruleList = new FishDropRuleList();
	}
}
