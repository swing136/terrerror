using System;
using Microsoft.Xna.Framework;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation
{
	// Token: 0x02000858 RID: 2136
	public class ActionStalagtite : GenAction
	{
		// Token: 0x06004383 RID: 17283 RVA: 0x00647C5C File Offset: 0x00645E5C
		public override bool Apply(Point origin, int x, int y, params object[] args)
		{
			WorldGen.PlaceTight(x, y, false);
			return base.UnitApply(origin, x, y, args);
		}
	}
}
