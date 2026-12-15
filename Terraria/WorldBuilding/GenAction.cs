using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000172 RID: 370
	public abstract class GenAction : GenBase
	{
		// Token: 0x06001CB5 RID: 7349
		public abstract bool Apply(Point origin, int x, int y, params object[] args);

		// Token: 0x06001CB6 RID: 7350 RVA: 0x00526A51 File Offset: 0x00524C51
		protected bool UnitApply(Point origin, int x, int y, params object[] args)
		{
			if (this.OutputData != null)
			{
				this.OutputData.Add(x - origin.X, y - origin.Y);
			}
			return this.NextAction == null || this.NextAction.Apply(origin, x, y, args);
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00526A90 File Offset: 0x00524C90
		public GenAction IgnoreFailures()
		{
			this._returnFalseOnFailure = false;
			return this;
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x00526A9A File Offset: 0x00524C9A
		protected bool Fail()
		{
			return !this._returnFalseOnFailure;
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00526AA5 File Offset: 0x00524CA5
		public GenAction Output(ShapeData data)
		{
			this.OutputData = data;
			return this;
		}

		// Token: 0x04001783 RID: 6019
		public GenAction NextAction;

		// Token: 0x04001784 RID: 6020
		public ShapeData OutputData;

		// Token: 0x04001785 RID: 6021
		private bool _returnFalseOnFailure = true;
	}
}
