using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000166 RID: 358
	public abstract class GenSearch : GenBase
	{
		// Token: 0x0600192A RID: 6442 RVA: 0x004F3F77 File Offset: 0x004F2177
		public GenSearch Conditions(params GenCondition[] conditions)
		{
			this._conditions = conditions;
			return this;
		}

		// Token: 0x0600192B RID: 6443
		public abstract Point Find(Point origin);

		// Token: 0x0600192C RID: 6444 RVA: 0x004F3F84 File Offset: 0x004F2184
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

		// Token: 0x0600192D RID: 6445 RVA: 0x004F3FCC File Offset: 0x004F21CC
		public GenSearch RequireAll(bool mode)
		{
			this._requireAll = mode;
			return this;
		}

		// Token: 0x04001510 RID: 5392
		public static Point NOT_FOUND = new Point(int.MaxValue, int.MaxValue);

		// Token: 0x04001511 RID: 5393
		private bool _requireAll = true;

		// Token: 0x04001512 RID: 5394
		private GenCondition[] _conditions;
	}
}
