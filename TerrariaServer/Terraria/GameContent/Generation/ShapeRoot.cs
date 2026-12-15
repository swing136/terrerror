using System;
using Microsoft.Xna.Framework;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation
{
	// Token: 0x0200085F RID: 2143
	public class ShapeRoot : GenShape
	{
		// Token: 0x0600439A RID: 17306 RVA: 0x00648EB0 File Offset: 0x006470B0
		public ShapeRoot(double angle, double distance = 10.0, double startingSize = 4.0, double endingSize = 1.0)
		{
			this._angle = angle;
			this._distance = distance;
			this._startingSize = startingSize;
			this._endingSize = endingSize;
		}

		// Token: 0x0600439B RID: 17307 RVA: 0x00648ED8 File Offset: 0x006470D8
		private bool DoRoot(Point origin, GenAction action, double angle, double distance, double startingSize)
		{
			double num = (double)origin.X;
			double num2 = (double)origin.Y;
			for (double num3 = 0.0; num3 < distance * 0.85; num3 += 1.0)
			{
				double num4 = num3 / distance;
				double num5 = Utils.Lerp(startingSize, this._endingSize, num4);
				num += Math.Cos(angle);
				num2 += Math.Sin(angle);
				angle += (double)GenBase._random.NextFloat() - 0.5 + (double)GenBase._random.NextFloat() * (this._angle - 1.5707963705062866) * 0.1 * (1.0 - num4);
				angle = angle * 0.4 + 0.45 * Utils.Clamp<double>(angle, this._angle - 2.0 * (1.0 - 0.5 * num4), this._angle + 2.0 * (1.0 - 0.5 * num4)) + Utils.Lerp(this._angle, 1.5707963705062866, num4) * 0.15;
				for (int i = 0; i < (int)num5; i++)
				{
					for (int j = 0; j < (int)num5; j++)
					{
						if (!base.UnitApply(action, origin, (int)num + i, (int)num2 + j, new object[0]) && this._quitOnFail)
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x0600439C RID: 17308 RVA: 0x00649068 File Offset: 0x00647268
		public override bool Perform(Point origin, GenAction action)
		{
			return this.DoRoot(origin, action, this._angle, this._distance, this._startingSize);
		}

		// Token: 0x04006EB2 RID: 28338
		private double _angle;

		// Token: 0x04006EB3 RID: 28339
		private double _startingSize;

		// Token: 0x04006EB4 RID: 28340
		private double _endingSize;

		// Token: 0x04006EB5 RID: 28341
		private double _distance;
	}
}
