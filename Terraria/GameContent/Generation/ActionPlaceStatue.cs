using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation
{
	// Token: 0x0200095E RID: 2398
	public class ActionPlaceStatue : GenAction
	{
		// Token: 0x0600498C RID: 18828 RVA: 0x006965BF File Offset: 0x006947BF
		public ActionPlaceStatue(int index = -1)
		{
			this._statueIndex = index;
		}

		// Token: 0x0600498D RID: 18829 RVA: 0x006965D0 File Offset: 0x006947D0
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

		// Token: 0x040072BB RID: 29371
		private int _statueIndex;
	}
}
