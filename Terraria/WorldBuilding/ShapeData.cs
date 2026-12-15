using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001DE RID: 478
	public class ShapeData
	{
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x0052935F File Offset: 0x0052755F
		public int Count
		{
			get
			{
				return this._points.Count;
			}
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x0052936C File Offset: 0x0052756C
		public ShapeData()
		{
			this._points = new HashSet<Point16>();
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x0052937F File Offset: 0x0052757F
		public ShapeData(ShapeData original)
		{
			this._points = new HashSet<Point16>(original._points);
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x00529398 File Offset: 0x00527598
		public void Add(int x, int y)
		{
			Point16 item = new Point16(x, y);
			if (!this._points.Contains(item))
			{
				this._points.Add(item);
			}
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x005293CC File Offset: 0x005275CC
		public void AddBounds(int minX, int minY, int maxX, int maxY)
		{
			for (int i = minX; i <= maxX; i++)
			{
				for (int j = minY; j <= maxY; j++)
				{
					this.Add(i, j);
				}
			}
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x005293FC File Offset: 0x005275FC
		public void Remove(int x, int y)
		{
			Point16 item = new Point16(x, y);
			if (this._points.Contains(item))
			{
				this._points.Remove(item);
			}
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x00529430 File Offset: 0x00527630
		public void RemoveBounds(int minX, int minY, int maxX, int maxY)
		{
			for (int i = minX; i <= maxX; i++)
			{
				for (int j = minY; j <= maxY; j++)
				{
					this.Remove(i, j);
				}
			}
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x0052945E File Offset: 0x0052765E
		public HashSet<Point16> GetData()
		{
			return this._points;
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x00529466 File Offset: 0x00527666
		public void Clear()
		{
			this._points.Clear();
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x00529473 File Offset: 0x00527673
		public bool Contains(int x, int y)
		{
			return this._points.Contains(new Point16(x, y));
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x00529488 File Offset: 0x00527688
		public void Add(ShapeData shapeData, Point localOrigin, Point remoteOrigin)
		{
			foreach (Point16 point in shapeData.GetData())
			{
				this.Add(remoteOrigin.X - localOrigin.X + (int)point.X, remoteOrigin.Y - localOrigin.Y + (int)point.Y);
			}
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x00529504 File Offset: 0x00527704
		public void Subtract(ShapeData shapeData, Point localOrigin, Point remoteOrigin)
		{
			foreach (Point16 point in shapeData.GetData())
			{
				this.Remove(remoteOrigin.X - localOrigin.X + (int)point.X, remoteOrigin.Y - localOrigin.Y + (int)point.Y);
			}
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x00529580 File Offset: 0x00527780
		public static Rectangle GetBounds(Point origin, params ShapeData[] shapes)
		{
			int num = (int)shapes[0]._points.First<Point16>().X;
			int num2 = num;
			int num3 = (int)shapes[0]._points.First<Point16>().Y;
			int num4 = num3;
			for (int i = 0; i < shapes.Length; i++)
			{
				foreach (Point16 point in shapes[i]._points)
				{
					num = Math.Max(num, (int)point.X);
					num2 = Math.Min(num2, (int)point.X);
					num3 = Math.Max(num3, (int)point.Y);
					num4 = Math.Min(num4, (int)point.Y);
				}
			}
			return new Rectangle(num2 + origin.X, num4 + origin.Y, num - num2, num3 - num4);
		}

		// Token: 0x040018A2 RID: 6306
		private HashSet<Point16> _points;
	}
}
