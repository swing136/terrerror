using System;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using ReLogic.Utilities;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000971 RID: 2417
	public class DungeonBounds
	{
		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060049CF RID: 18895 RVA: 0x0069A71B File Offset: 0x0069891B
		public Rectangle Hitbox
		{
			get
			{
				if (this._hitbox != null)
				{
					return this._hitbox.Value;
				}
				return Rectangle.Empty;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060049D0 RID: 18896 RVA: 0x0069A73B File Offset: 0x0069893B
		public int X
		{
			get
			{
				return this._boundsLeft;
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060049D1 RID: 18897 RVA: 0x0069A743 File Offset: 0x00698943
		public int Y
		{
			get
			{
				return this._boundsTop;
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060049D2 RID: 18898 RVA: 0x0069A74B File Offset: 0x0069894B
		public int Width
		{
			get
			{
				return this._boundsRight - this._boundsLeft;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060049D3 RID: 18899 RVA: 0x0069A75A File Offset: 0x0069895A
		public int Height
		{
			get
			{
				return this._boundsBottom - this._boundsTop;
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060049D4 RID: 18900 RVA: 0x0069A769 File Offset: 0x00698969
		public int Size
		{
			get
			{
				if (this.Width <= this.Height)
				{
					return this.Height;
				}
				return this.Width;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060049D5 RID: 18901 RVA: 0x0069A73B File Offset: 0x0069893B
		// (set) Token: 0x060049D6 RID: 18902 RVA: 0x0069A786 File Offset: 0x00698986
		public int Left
		{
			get
			{
				return this._boundsLeft;
			}
			set
			{
				this._boundsLeft = (int)MathHelper.Clamp((float)value, 10f, (float)(Main.maxTilesX - 10));
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060049D7 RID: 18903 RVA: 0x0069A7A4 File Offset: 0x006989A4
		// (set) Token: 0x060049D8 RID: 18904 RVA: 0x0069A7AC File Offset: 0x006989AC
		public int Right
		{
			get
			{
				return this._boundsRight;
			}
			set
			{
				this._boundsRight = (int)MathHelper.Clamp((float)value, 10f, (float)(Main.maxTilesX - 10));
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060049D9 RID: 18905 RVA: 0x0069A743 File Offset: 0x00698943
		// (set) Token: 0x060049DA RID: 18906 RVA: 0x0069A7CA File Offset: 0x006989CA
		public int Top
		{
			get
			{
				return this._boundsTop;
			}
			set
			{
				this._boundsTop = (int)MathHelper.Clamp((float)value, 10f, (float)(Main.maxTilesY - 10));
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060049DB RID: 18907 RVA: 0x0069A7E8 File Offset: 0x006989E8
		// (set) Token: 0x060049DC RID: 18908 RVA: 0x0069A7F0 File Offset: 0x006989F0
		public int Bottom
		{
			get
			{
				return this._boundsBottom;
			}
			set
			{
				this._boundsBottom = (int)MathHelper.Clamp((float)value, 10f, (float)(Main.maxTilesY - 10));
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060049DD RID: 18909 RVA: 0x0069A80E File Offset: 0x00698A0E
		public Point Center
		{
			get
			{
				return new Point((this.Left + this.Right) / 2, (this.Top + this.Bottom) / 2);
			}
		}

		// Token: 0x060049DE RID: 18910 RVA: 0x0069A833 File Offset: 0x00698A33
		public Point RandomPointInBounds(UnifiedRandom genRand)
		{
			return new Point(genRand.Next(this.Left, this.Right + 1), genRand.Next(this.Top, this.Bottom + 1));
		}

		// Token: 0x060049DF RID: 18911 RVA: 0x0069A862 File Offset: 0x00698A62
		public void Inflate(int amount)
		{
			this.SetBounds(this.Left - amount, this.Top - amount, this.Right + amount, this.Bottom + amount);
		}

		// Token: 0x060049E0 RID: 18912 RVA: 0x0069A88A File Offset: 0x00698A8A
		public void Shrink(int amount)
		{
			this.SetBounds(this.Left + amount, this.Top + amount, this.Right - amount, this.Bottom - amount);
		}

		// Token: 0x060049E1 RID: 18913 RVA: 0x0069A8B2 File Offset: 0x00698AB2
		public bool ContainsWithFluff(Vector2 point, int fluff)
		{
			if (fluff == 0)
			{
				return this.Contains((int)point.X, (int)point.Y);
			}
			return this.ContainsWithFluff((int)point.X, (int)point.Y, fluff);
		}

		// Token: 0x060049E2 RID: 18914 RVA: 0x0069A8E1 File Offset: 0x00698AE1
		public bool ContainsWithFluff(Vector2D point, int fluff)
		{
			if (fluff == 0)
			{
				return this.Contains((int)point.X, (int)point.Y);
			}
			return this.ContainsWithFluff((int)point.X, (int)point.Y, fluff);
		}

		// Token: 0x060049E3 RID: 18915 RVA: 0x0069A910 File Offset: 0x00698B10
		public bool ContainsWithFluff(Point point, int fluff)
		{
			if (fluff == 0)
			{
				return this.Contains(point.X, point.Y);
			}
			return this.ContainsWithFluff(point.X, point.Y, fluff);
		}

		// Token: 0x060049E4 RID: 18916 RVA: 0x0069A93C File Offset: 0x00698B3C
		public bool ContainsWithFluff(int x, int y, int fluff)
		{
			if (fluff == 0)
			{
				return this.Contains(x, y);
			}
			if (this._hitbox == null)
			{
				return false;
			}
			Rectangle rectangle = new Rectangle(this._hitbox.Value.Left - fluff, this._hitbox.Value.Top - fluff, this._hitbox.Value.Width + fluff * 2, this._hitbox.Value.Height + fluff * 2);
			return rectangle.Contains(x, y);
		}

		// Token: 0x060049E5 RID: 18917 RVA: 0x0069A9C6 File Offset: 0x00698BC6
		public bool Contains(Vector2D point)
		{
			return this.Contains((int)point.X, (int)point.Y);
		}

		// Token: 0x060049E6 RID: 18918 RVA: 0x0069A9DC File Offset: 0x00698BDC
		public bool Contains(Point point)
		{
			return this.Contains(point.X, point.Y);
		}

		// Token: 0x060049E7 RID: 18919 RVA: 0x0069A9F0 File Offset: 0x00698BF0
		public bool Contains(int x, int y)
		{
			return this._hitbox != null && this._hitbox.Value.Contains(x, y);
		}

		// Token: 0x060049E8 RID: 18920 RVA: 0x0069AA21 File Offset: 0x00698C21
		public bool Intersects(DungeonBounds bounds)
		{
			return bounds.HasHitbox() && this.Intersects(bounds.Hitbox);
		}

		// Token: 0x060049E9 RID: 18921 RVA: 0x0069AA3C File Offset: 0x00698C3C
		public bool Intersects(Rectangle hitbox)
		{
			return this._hitbox != null && this._hitbox.Value.Intersects(hitbox);
		}

		// Token: 0x060049EA RID: 18922 RVA: 0x0069AA6C File Offset: 0x00698C6C
		public bool IntersectsWithLineThreePointCheck(Point startPoint, Point endPoint)
		{
			return this.IntersectsWithLineThreePointCheck(startPoint.ToVector2D(), endPoint.ToVector2D());
		}

		// Token: 0x060049EB RID: 18923 RVA: 0x0069AA80 File Offset: 0x00698C80
		public bool IntersectsWithLineThreePointCheck(int startPointX, int startPointY, int endPointX, int endPointY)
		{
			return this.IntersectsWithLineThreePointCheck(new Vector2D((double)startPointX, (double)startPointY), new Vector2D((double)endPointX, (double)endPointY));
		}

		// Token: 0x060049EC RID: 18924 RVA: 0x0069AA9C File Offset: 0x00698C9C
		public bool IntersectsWithLineThreePointCheck(Vector2D startPoint, Vector2D endPoint)
		{
			return this._hitbox != null && (this.Contains(startPoint) || this.Contains(endPoint) || this.Contains((startPoint + endPoint) / 2.0));
		}

		// Token: 0x060049ED RID: 18925 RVA: 0x0069AAEA File Offset: 0x00698CEA
		public bool HasHitbox()
		{
			return this._hitbox != null;
		}

		// Token: 0x060049EE RID: 18926 RVA: 0x0069AAF7 File Offset: 0x00698CF7
		public void SetBoundsLeft(int minX)
		{
			this.Left = minX;
		}

		// Token: 0x060049EF RID: 18927 RVA: 0x0069AB00 File Offset: 0x00698D00
		public void SetBoundsRight(int maxX)
		{
			this.Right = maxX;
		}

		// Token: 0x060049F0 RID: 18928 RVA: 0x0069AB09 File Offset: 0x00698D09
		public void SetBoundsTop(int minY)
		{
			this.Top = minY;
		}

		// Token: 0x060049F1 RID: 18929 RVA: 0x0069AB12 File Offset: 0x00698D12
		public void SetBoundsBottom(int maxY)
		{
			this.Bottom = maxY;
		}

		// Token: 0x060049F2 RID: 18930 RVA: 0x0069AB1B File Offset: 0x00698D1B
		public void SetBounds(Rectangle rect)
		{
			this.SetBounds(rect.Left, rect.Top, rect.Right, rect.Bottom);
		}

		// Token: 0x060049F3 RID: 18931 RVA: 0x0069AB3F File Offset: 0x00698D3F
		public void SetBounds(int minX, int minY, int maxX, int maxY)
		{
			this.Left = minX;
			this.Right = maxX;
			this.Top = minY;
			this.Bottom = maxY;
			this.CalculateHitbox();
		}

		// Token: 0x060049F4 RID: 18932 RVA: 0x0069AB68 File Offset: 0x00698D68
		public void UpdateBounds(int x, int y)
		{
			if (x < this._boundsLeft)
			{
				this.Left = x;
			}
			if (x > this._boundsRight)
			{
				this.Right = x;
			}
			if (y < this._boundsTop)
			{
				this.Top = y;
			}
			if (y > this._boundsBottom)
			{
				this.Bottom = y;
			}
		}

		// Token: 0x060049F5 RID: 18933 RVA: 0x0069ABB8 File Offset: 0x00698DB8
		public void UpdateBounds(DungeonBounds bounds)
		{
			if (this.Width == 0 || this.Height == 0)
			{
				this.SetBounds(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
				return;
			}
			this.UpdateBounds(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
		}

		// Token: 0x060049F6 RID: 18934 RVA: 0x0069AC14 File Offset: 0x00698E14
		public void UpdateBounds(int minX, int minY, int maxX, int maxY)
		{
			if (minX < this._boundsLeft)
			{
				this.Left = minX;
			}
			if (maxX > this._boundsRight)
			{
				this.Right = maxX;
			}
			if (minY < this._boundsTop)
			{
				this.Top = minY;
			}
			if (maxY > this._boundsBottom)
			{
				this.Bottom = maxY;
			}
		}

		// Token: 0x060049F7 RID: 18935 RVA: 0x0069AC64 File Offset: 0x00698E64
		public Rectangle CalculateHitbox()
		{
			if (this.Right <= this.Left)
			{
				this.Right = this.Left + 1;
			}
			if (this.Bottom <= this.Top)
			{
				this.Bottom = this.Top + 1;
			}
			this._hitbox = new Rectangle?(new Rectangle(this.X, this.Y, this.Width, this.Height));
			return this._hitbox.Value;
		}

		// Token: 0x060049F8 RID: 18936 RVA: 0x0069ACDC File Offset: 0x00698EDC
		public void Reset()
		{
			this._hitbox = null;
			this.Left = 0;
			this.Right = 0;
			this.Top = 0;
			this.Bottom = 0;
		}

		// Token: 0x060049F9 RID: 18937 RVA: 0x0069AD08 File Offset: 0x00698F08
		public override string ToString()
		{
			return string.Format("Bounds: {0}, {1}, {2}, {3} | {4} x {5}", new object[]
			{
				this.Left,
				this.Top,
				this.Right,
				this.Bottom,
				this.Width,
				this.Height
			});
		}

		// Token: 0x040072F5 RID: 29429
		[JsonProperty]
		private Rectangle? _hitbox;

		// Token: 0x040072F6 RID: 29430
		private int _boundsLeft;

		// Token: 0x040072F7 RID: 29431
		private int _boundsRight;

		// Token: 0x040072F8 RID: 29432
		private int _boundsTop;

		// Token: 0x040072F9 RID: 29433
		private int _boundsBottom;
	}
}
