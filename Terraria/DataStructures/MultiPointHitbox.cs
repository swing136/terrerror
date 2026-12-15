using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000A7D RID: 2685
	public class MultiPointHitbox
	{
		// Token: 0x06004F47 RID: 20295 RVA: 0x006D58A0 File Offset: 0x006D3AA0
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

		// Token: 0x06004F48 RID: 20296 RVA: 0x006D5900 File Offset: 0x006D3B00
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

		// Token: 0x04007690 RID: 30352
		public readonly Point PointSize;

		// Token: 0x04007691 RID: 30353
		public readonly Vector2[] Points;

		// Token: 0x04007692 RID: 30354
		public readonly Rectangle BoundingRect;
	}
}
