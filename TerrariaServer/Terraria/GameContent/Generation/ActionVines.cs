using System;
using Microsoft.Xna.Framework;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation
{
	// Token: 0x02000859 RID: 2137
	public class ActionVines : GenAction
	{
		// Token: 0x06004385 RID: 17285 RVA: 0x00647C71 File Offset: 0x00645E71
		public ActionVines(int minLength = 6, int maxLength = 10, int vineId = 52)
		{
			this._minLength = minLength;
			this._maxLength = maxLength;
			this._vineId = vineId;
		}

		// Token: 0x06004386 RID: 17286 RVA: 0x00647C90 File Offset: 0x00645E90
		public override bool Apply(Point origin, int x, int y, params object[] args)
		{
			int num = GenBase._random.Next(this._minLength, this._maxLength + 1);
			int num2 = 0;
			while (num2 < num && !GenBase._tiles[x, y + num2].active())
			{
				GenBase._tiles[x, y + num2].type = (ushort)this._vineId;
				GenBase._tiles[x, y + num2].active(true);
				num2++;
			}
			return num2 > 0 && base.UnitApply(origin, x, y, args);
		}

		// Token: 0x04006EA5 RID: 28325
		private int _minLength;

		// Token: 0x04006EA6 RID: 28326
		private int _maxLength;

		// Token: 0x04006EA7 RID: 28327
		private int _vineId;
	}
}
