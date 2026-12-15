using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200016E RID: 366
	public abstract class GenShape : GenBase
	{
		// Token: 0x0600193C RID: 6460
		public abstract bool Perform(Point origin, GenAction action);

		// Token: 0x0600193D RID: 6461 RVA: 0x004F420E File Offset: 0x004F240E
		protected bool UnitApply(GenAction action, Point origin, int x, int y, params object[] args)
		{
			if (this._outputData != null)
			{
				this._outputData.Add(x - origin.X, y - origin.Y);
			}
			return action.Apply(origin, x, y, args);
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x004F4240 File Offset: 0x004F2440
		public GenShape Output(ShapeData outputData)
		{
			this._outputData = outputData;
			return this;
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x004F424A File Offset: 0x004F244A
		public GenShape QuitOnFail(bool value = true)
		{
			this._quitOnFail = value;
			return this;
		}

		// Token: 0x0400151B RID: 5403
		private ShapeData _outputData;

		// Token: 0x0400151C RID: 5404
		protected bool _quitOnFail;
	}
}
