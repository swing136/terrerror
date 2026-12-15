using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation
{
	// Token: 0x02000857 RID: 2135
	public class ActionPlaceStatue : GenAction
	{
		// Token: 0x06004381 RID: 17281 RVA: 0x00647BE3 File Offset: 0x00645DE3
		public ActionPlaceStatue(int index = -1)
		{
			this._statueIndex = index;
		}

		// Token: 0x06004382 RID: 17282 RVA: 0x00647BF4 File Offset: 0x00645DF4
		public override bool Apply(Point origin, int x, int y, params object[] args)
		{
			Point16 point;
			if (this._statueIndex == -1)
			{
				point = GenVars.statueList[GenBase._random.Next(2, GenVars.statueList.Length)];
			}
			else
			{
				point = GenVars.statueList[this._statueIndex];
			}
			WorldGen.PlaceTile(x, y, (int)point.X, true, false, -1, (int)point.Y);
			return base.UnitApply(origin, x, y, args);
		}

		// Token: 0x04006EA4 RID: 28324
		private int _statueIndex;
	}
}
