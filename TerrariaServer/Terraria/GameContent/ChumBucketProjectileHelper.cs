using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x020004DB RID: 1243
	public class ChumBucketProjectileHelper
	{
		// Token: 0x06002EA6 RID: 11942 RVA: 0x005AF581 File Offset: 0x005AD781
		public void OnPreUpdateAllProjectiles()
		{
			Utils.Swap<Dictionary<Point, int>>(ref this._chumCountsPendingForThisFrame, ref this._chumCountsFromLastFrame);
			this._chumCountsPendingForThisFrame.Clear();
		}

		// Token: 0x06002EA7 RID: 11943 RVA: 0x005AF5A0 File Offset: 0x005AD7A0
		public void AddChumLocation(Vector2 spot)
		{
			Point key = spot.ToTileCoordinates();
			int num = 0;
			this._chumCountsPendingForThisFrame.TryGetValue(key, out num);
			num++;
			this._chumCountsPendingForThisFrame[key] = num;
		}

		// Token: 0x06002EA8 RID: 11944 RVA: 0x005AF5D8 File Offset: 0x005AD7D8
		public int GetChumsInLocation(Point tileCoords)
		{
			int result = 0;
			this._chumCountsFromLastFrame.TryGetValue(tileCoords, out result);
			return result;
		}

		// Token: 0x04005F25 RID: 24357
		private Dictionary<Point, int> _chumCountsPendingForThisFrame = new Dictionary<Point, int>();

		// Token: 0x04005F26 RID: 24358
		private Dictionary<Point, int> _chumCountsFromLastFrame = new Dictionary<Point, int>();
	}
}
