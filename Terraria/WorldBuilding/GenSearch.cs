using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001C7 RID: 455
	public abstract class GenSearch : GenBase
	{
		// Token: 0x06001D7F RID: 7551 RVA: 0x00528781 File Offset: 0x00526981
		public GenSearch Conditions(params GenCondition[] conditions)
		{
			this._conditions = conditions;
			return this;
		}

		// Token: 0x06001D80 RID: 7552
		public abstract Point Find(Point origin);

		// Token: 0x06001D81 RID: 7553 RVA: 0x0052878C File Offset: 0x0052698C
		protected bool Check(int x, int y)
		{
			for (int i = 0; i < this._conditions.Length; i++)
			{
				if (this._requireAll ^ this._conditions[i].IsValid(x, y))
				{
					return !this._requireAll;
				}
			}
			return this._requireAll;
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x005287D4 File Offset: 0x005269D4
		public GenSearch RequireAll(bool mode)
		{
			this._requireAll = mode;
			return this;
		}

		// Token: 0x040017F0 RID: 6128
		public static Point NOT_FOUND = new Point(int.MaxValue, int.MaxValue);

		// Token: 0x040017F1 RID: 6129
		private bool _requireAll = true;

		// Token: 0x040017F2 RID: 6130
		private GenCondition[] _conditions;
	}
}
