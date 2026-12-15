using System;
using Microsoft.Xna.Framework;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation
{
	// Token: 0x0200095F RID: 2399
	public class ActionStalagtite : GenAction
	{
		// Token: 0x0600498E RID: 18830 RVA: 0x00696638 File Offset: 0x00694838
		public override bool Apply(Point origin, int x, int y, params object[] args)
		{
			WorldGen.PlaceTight(x, y, false);
			return base.UnitApply(origin, x, y, args);
		}
	}
}
