using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation
{
	// Token: 0x0200085C RID: 2140
	public class ShapeBranch : GenShape
	{
		// Token: 0x06004390 RID: 17296 RVA: 0x006489C5 File Offset: 0x00646BC5
		public ShapeBranch()
		{
			this._offset = new Point(10, -5);
		}

		// Token: 0x06004391 RID: 17297 RVA: 0x006489DC File Offset: 0x00646BDC
		public ShapeBranch(Point offset)
		{
			this._offset = offset;
		}

		// Token: 0x06004392 RID: 17298 RVA: 0x006489EB File Offset: 0x00646BEB
		public ShapeBranch(double angle, double distance)
		{
			this._offset = new Point((int)(Math.Cos(angle) * distance), (int)(Math.Sin(angle) * distance));
		}

		// Token: 0x06004393 RID: 17299 RVA: 0x00648A10 File Offset: 0x00646C10
		private bool PerformSegment(Point origin, GenAction action, Point start, Point end, int size)
		{
			size = Math.Max(1, size);
			Utils.TileActionAttempt <>9__0;
			for (int i = -(size >> 1); i < size - (size >> 1); i++)
			{
				for (int j = -(size >> 1); j < size - (size >> 1); j++)
				{
					Point p = new Point(start.X + i, start.Y + j);
					Utils.TileActionAttempt plot;
					if ((plot = <>9__0) == null)
					{
						plot = (<>9__0 = ((int tileX, int tileY) => this.UnitApply(action, origin, tileX, tileY, new object[0]) || !this._quitOnFail));
					}
					if (!Utils.PlotLine(p, end, plot, false))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06004394 RID: 17300 RVA: 0x00648AB0 File Offset: 0x00646CB0
		public override bool Perform(Point origin, GenAction action)
		{
			Vector2D vector2D;
			vector2D..ctor((double)this._offset.X, (double)this._offset.Y);
			double num = vector2D.Length();
			int num2 = (int)(num / 6.0);
			if (this._endPoints != null)
			{
				this._endPoints.Add(new Point(origin.X + this._offset.X, origin.Y + this._offset.Y));
			}
			if (!this.PerformSegment(origin, action, origin, new Point(origin.X + this._offset.X, origin.Y + this._offset.Y), num2))
			{
				return false;
			}
			int num3 = (int)(num / 8.0);
			for (int i = 0; i < num3; i++)
			{
				double num4 = ((double)i + 1.0) / ((double)num3 + 1.0);
				Point point = new Point((int)(num4 * (double)this._offset.X), (int)(num4 * (double)this._offset.Y));
				Vector2D vector2D2;
				vector2D2..ctor((double)(this._offset.X - point.X), (double)(this._offset.Y - point.Y));
				vector2D2 = vector2D2.RotatedBy((GenBase._random.NextDouble() * 0.5 + 1.0) * (double)((GenBase._random.Next(2) == 0) ? -1 : 1), default(Vector2D)) * 0.75;
				Point point2 = new Point((int)vector2D2.X + point.X, (int)vector2D2.Y + point.Y);
				if (this._endPoints != null)
				{
					this._endPoints.Add(new Point(point2.X + origin.X, point2.Y + origin.Y));
				}
				if (!this.PerformSegment(origin, action, new Point(point.X + origin.X, point.Y + origin.Y), new Point(point2.X + origin.X, point2.Y + origin.Y), num2 - 1))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x00648CF8 File Offset: 0x00646EF8
		public ShapeBranch OutputEndpoints(List<Point> endpoints)
		{
			this._endPoints = endpoints;
			return this;
		}

		// Token: 0x04006EAB RID: 28331
		private Point _offset;

		// Token: 0x04006EAC RID: 28332
		private List<Point> _endPoints;
	}
}
