using System;
using Microsoft.Xna.Framework;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation
{
	// Token: 0x02000960 RID: 2400
	public class ActionVines : GenAction
	{
		// Token: 0x06004990 RID: 18832 RVA: 0x0069664D File Offset: 0x0069484D
		public ActionVines(int minLength = 6, int maxLength = 10, int vineId = 52)
		{
			this._minLength = minLength;
			this._maxLength = maxLength;
			this._vineId = vineId;
		}

		// Token: 0x06004991 RID: 18833 RVA: 0x0069666C File Offset: 0x0069486C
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

		// Token: 0x040072BC RID: 29372
		private int _minLength;

		// Token: 0x040072BD RID: 29373
		private int _maxLength;

		// Token: 0x040072BE RID: 29374
		private int _vineId;
	}
}
