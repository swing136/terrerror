using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Golf
{
	// Token: 0x0200084D RID: 2125
	public class GolfBallTrackRecord
	{
		// Token: 0x06004348 RID: 17224 RVA: 0x00645C04 File Offset: 0x00643E04
		public void RecordHit(Vector2 position)
		{
			this._hitLocations.Add(position);
		}

		// Token: 0x06004349 RID: 17225 RVA: 0x00645C14 File Offset: 0x00643E14
		public int GetAccumulatedScore()
		{
			double num;
			int num2;
			this.GetTrackInfo(out num, out num2);
			int num3 = (int)(num / 16.0);
			int num4 = num2 + 2;
			return num3 / num4;
		}

		// Token: 0x0600434A RID: 17226 RVA: 0x00645C40 File Offset: 0x00643E40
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

		// Token: 0x04006E7F RID: 28287
		private List<Vector2> _hitLocations = new List<Vector2>();
	}
}
