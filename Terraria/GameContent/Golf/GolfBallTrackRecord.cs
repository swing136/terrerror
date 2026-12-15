using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Golf
{
	// Token: 0x020006C2 RID: 1730
	public class GolfBallTrackRecord
	{
		// Token: 0x06003776 RID: 14198 RVA: 0x005EADB0 File Offset: 0x005E8FB0
		public void RecordHit(Vector2 position)
		{
			this._hitLocations.Add(position);
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x005EADC0 File Offset: 0x005E8FC0
		public int GetAccumulatedScore()
		{
			double num;
			int num2;
			this.GetTrackInfo(out num, out num2);
			int num3 = (int)(num / 16.0);
			int num4 = num2 + 2;
			return num3 / num4;
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x005EADEC File Offset: 0x005E8FEC
		private void GetTrackInfo(out double totalDistancePassed, out int hitsMade)
		{
			hitsMade = 0;
			totalDistancePassed = 0.0;
			int i = 0;
			while (i < this._hitLocations.Count - 1)
			{
				totalDistancePassed += (double)Vector2.Distance(this._hitLocations[i], this._hitLocations[i + 1]);
				i++;
				hitsMade++;
			}
		}

		// Token: 0x0400659F RID: 26015
		private List<Vector2> _hitLocations = new List<Vector2>();
	}
}
