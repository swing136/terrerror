using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x02000540 RID: 1344
	public class ChumBucketProjectileHelper
	{
		// Token: 0x06003081 RID: 12417 RVA: 0x005BBC6D File Offset: 0x005B9E6D
		public void OnPreUpdateAllProjectiles()
		{
			Utils.Swap<Dictionary<Point, int>>(ref this._chumCountsPendingForThisFrame, ref this._chumCountsFromLastFrame);
			this._chumCountsPendingForThisFrame.Clear();
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x005BBC8C File Offset: 0x005B9E8C
		public void AddChumLocation(Vector2 spot)
		{
			Point key = spot.ToTileCoordinates();
			int num = 0;
			this._chumCountsPendingForThisFrame.TryGetValue(key, out num);
			num++;
			this._chumCountsPendingForThisFrame[key] = num;
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x005BBCC4 File Offset: 0x005B9EC4
		public int GetChumsInLocation(Point tileCoords)
		{
			int result = 0;
			this._chumCountsFromLastFrame.TryGetValue(tileCoords, out result);
			return result;
		}

		// Token: 0x04006082 RID: 24706
		private Dictionary<Point, int> _chumCountsPendingForThisFrame = new Dictionary<Point, int>();

		// Token: 0x04006083 RID: 24707
		private Dictionary<Point, int> _chumCountsFromLastFrame = new Dictionary<Point, int>();
	}
}
