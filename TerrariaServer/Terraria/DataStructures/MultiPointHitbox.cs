using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000A93 RID: 2707
	public class MultiPointHitbox
	{
		// Token: 0x06004F61 RID: 20321 RVA: 0x006D4264 File Offset: 0x006D2464
		public MultiPointHitbox(Point pointSize, Vector2[] points)
		{
			this.PointSize = pointSize;
			this.Points = points;
			Rectangle rectangle = Utils.CenteredRectangle(points[0], Vector2.Zero);
			foreach (Vector2 v in points)
			{
				rectangle = rectangle.Including(v.ToPoint());
			}
			this.BoundingRect = rectangle;
		}

		// Token: 0x06004F62 RID: 20322 RVA: 0x006D42C4 File Offset: 0x006D24C4
		public bool Intersects(Rectangle targetRect)
		{
			targetRect.Inflate(this.PointSize.X / 2, this.PointSize.Y / 2);
			if (!this.BoundingRect.Intersects(targetRect))
			{
				return false;
			}
			foreach (Vector2 v in this.Points)
			{
				if (targetRect.Contains(v.ToPoint()))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040076AA RID: 30378
		public readonly Point PointSize;

		// Token: 0x040076AB RID: 30379
		public readonly Vector2[] Points;

		// Token: 0x040076AC RID: 30380
		public readonly Rectangle BoundingRect;
	}
}
