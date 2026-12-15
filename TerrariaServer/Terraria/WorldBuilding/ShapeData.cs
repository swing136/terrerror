using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200017D RID: 381
	public class ShapeData
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06001974 RID: 6516 RVA: 0x004F4B57 File Offset: 0x004F2D57
		public int Count
		{
			get
			{
				return this._points.Count;
			}
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x004F4B64 File Offset: 0x004F2D64
		public ShapeData()
		{
			this._points = new HashSet<Point16>();
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x004F4B77 File Offset: 0x004F2D77
		public ShapeData(ShapeData original)
		{
			this._points = new HashSet<Point16>(original._points);
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x004F4B90 File Offset: 0x004F2D90
		public void Add(int x, int y)
		{
			Point16 item = new Point16(x, y);
			if (!this._points.Contains(item))
			{
				this._points.Add(item);
			}
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x004F4BC4 File Offset: 0x004F2DC4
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

		// Token: 0x06001979 RID: 6521 RVA: 0x004F4BF4 File Offset: 0x004F2DF4
		public void Remove(int x, int y)
		{
			Point16 item = new Point16(x, y);
			if (this._points.Contains(item))
			{
				this._points.Remove(item);
			}
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x004F4C28 File Offset: 0x004F2E28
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

		// Token: 0x0600197B RID: 6523 RVA: 0x004F4C56 File Offset: 0x004F2E56
		public HashSet<Point16> GetData()
		{
			return this._points;
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x004F4C5E File Offset: 0x004F2E5E
		public void Clear()
		{
			this._points.Clear();
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x004F4C6B File Offset: 0x004F2E6B
		public bool Contains(int x, int y)
		{
			return this._points.Contains(new Point16(x, y));
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x004F4C80 File Offset: 0x004F2E80
		public void Add(ShapeData shapeData, Point localOrigin, Point remoteOrigin)
		{
			foreach (Point16 point in shapeData.GetData())
			{
				this.Add(remoteOrigin.X - localOrigin.X + (int)point.X, remoteOrigin.Y - localOrigin.Y + (int)point.Y);
			}
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x004F4CFC File Offset: 0x004F2EFC
		public void Subtract(ShapeData shapeData, Point localOrigin, Point remoteOrigin)
		{
			foreach (Point16 point in shapeData.GetData())
			{
				this.Remove(remoteOrigin.X - localOrigin.X + (int)point.X, remoteOrigin.Y - localOrigin.Y + (int)point.Y);
			}
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x004F4D78 File Offset: 0x004F2F78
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

		// Token: 0x040015C2 RID: 5570
		private HashSet<Point16> _points;
	}
}
