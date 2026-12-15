using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000110 RID: 272
	public abstract class GenAction : GenBase
	{
		// Token: 0x06001853 RID: 6227
		public abstract bool Apply(Point origin, int x, int y, params object[] args);

		// Token: 0x06001854 RID: 6228 RVA: 0x004F20F5 File Offset: 0x004F02F5
		protected bool UnitApply(Point origin, int x, int y, params object[] args)
		{
			if (this.OutputData != null)
			{
				this.OutputData.Add(x - origin.X, y - origin.Y);
			}
			return this.NextAction == null || this.NextAction.Apply(origin, x, y, args);
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x004F2134 File Offset: 0x004F0334
		public GenAction IgnoreFailures()
		{
			this._returnFalseOnFailure = false;
			return this;
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x004F213E File Offset: 0x004F033E
		protected bool Fail()
		{
			return !this._returnFalseOnFailure;
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x004F2149 File Offset: 0x004F0349
		public GenAction Output(ShapeData data)
		{
			this.OutputData = data;
			return this;
		}

		// Token: 0x0400149E RID: 5278
		public GenAction NextAction;

		// Token: 0x0400149F RID: 5279
		public ShapeData OutputData;

		// Token: 0x040014A0 RID: 5280
		private bool _returnFalseOnFailure = true;
	}
}
