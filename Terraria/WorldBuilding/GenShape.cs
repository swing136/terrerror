using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001D4 RID: 468
	public abstract class GenShape : GenBase
	{
		// Token: 0x06001DB0 RID: 7600
		public abstract bool Perform(Point origin, GenAction action);

		// Token: 0x06001DB1 RID: 7601 RVA: 0x00528D2F File Offset: 0x00526F2F
		protected bool UnitApply(GenAction action, Point origin, int x, int y, params object[] args)
		{
			if (this._outputData != null)
			{
				this._outputData.Add(x - origin.X, y - origin.Y);
			}
			return action.Apply(origin, x, y, args);
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x00528D61 File Offset: 0x00526F61
		public GenShape Output(ShapeData outputData)
		{
			this._outputData = outputData;
			return this;
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x00528D6B File Offset: 0x00526F6B
		public GenShape QuitOnFail(bool value = true)
		{
			this._quitOnFail = value;
			return this;
		}

		// Token: 0x0400188F RID: 6287
		private ShapeData _outputData;

		// Token: 0x04001890 RID: 6288
		protected bool _quitOnFail;
	}
}
