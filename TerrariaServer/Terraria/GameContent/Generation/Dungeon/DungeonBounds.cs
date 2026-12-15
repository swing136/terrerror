using System;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using ReLogic.Utilities;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x0200086C RID: 2156
	public class DungeonBounds
	{
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x060043C7 RID: 17351 RVA: 0x0064BD4F File Offset: 0x00649F4F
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

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x060043C8 RID: 17352 RVA: 0x0064BD6F File Offset: 0x00649F6F
		public int X
		{
			get
			{
				return this._boundsLeft;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x060043C9 RID: 17353 RVA: 0x0064BD77 File Offset: 0x00649F77
		public int Y
		{
			get
			{
				return this._boundsTop;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x060043CA RID: 17354 RVA: 0x0064BD7F File Offset: 0x00649F7F
		public int Width
		{
			get
			{
				return this._boundsRight - this._boundsLeft;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x060043CB RID: 17355 RVA: 0x0064BD8E File Offset: 0x00649F8E
		public int Height
		{
			get
			{
				return this._boundsBottom - this._boundsTop;
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x060043CC RID: 17356 RVA: 0x0064BD9D File Offset: 0x00649F9D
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

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x060043CD RID: 17357 RVA: 0x0064BD6F File Offset: 0x00649F6F
		// (set) Token: 0x060043CE RID: 17358 RVA: 0x0064BDBA File Offset: 0x00649FBA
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

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060043CF RID: 17359 RVA: 0x0064BDD8 File Offset: 0x00649FD8
		// (set) Token: 0x060043D0 RID: 17360 RVA: 0x0064BDE0 File Offset: 0x00649FE0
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

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060043D1 RID: 17361 RVA: 0x0064BD77 File Offset: 0x00649F77
		// (set) Token: 0x060043D2 RID: 17362 RVA: 0x0064BDFE File Offset: 0x00649FFE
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

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060043D3 RID: 17363 RVA: 0x0064BE1C File Offset: 0x0064A01C
		// (set) Token: 0x060043D4 RID: 17364 RVA: 0x0064BE24 File Offset: 0x0064A024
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

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x060043D5 RID: 17365 RVA: 0x0064BE42 File Offset: 0x0064A042
		public Point Center
		{
			get
			{
				return new Point((this.Left + this.Right) / 2, (this.Top + this.Bottom) / 2);
			}
		}

		// Token: 0x060043D6 RID: 17366 RVA: 0x0064BE67 File Offset: 0x0064A067
		public Point RandomPointInBounds(UnifiedRandom genRand)
		{
			return new Point(genRand.Next(this.Left, this.Right + 1), genRand.Next(this.Top, this.Bottom + 1));
		}

		// Token: 0x060043D7 RID: 17367 RVA: 0x0064BE96 File Offset: 0x0064A096
		public void Inflate(int amount)
		{
			this.SetBounds(this.Left - amount, this.Top - amount, this.Right + amount, this.Bottom + amount);
		}

		// Token: 0x060043D8 RID: 17368 RVA: 0x0064BEBE File Offset: 0x0064A0BE
		public void Shrink(int amount)
		{
			this.SetBounds(this.Left + amount, this.Top + amount, this.Right - amount, this.Bottom - amount);
		}

		// Token: 0x060043D9 RID: 17369 RVA: 0x0064BEE6 File Offset: 0x0064A0E6
		public bool ContainsWithFluff(Vector2 point, int fluff)
		{
			if (fluff == 0)
			{
				return this.Contains((int)point.X, (int)point.Y);
			}
			return this.ContainsWithFluff((int)point.X, (int)point.Y, fluff);
		}

		// Token: 0x060043DA RID: 17370 RVA: 0x0064BF15 File Offset: 0x0064A115
		public bool ContainsWithFluff(Vector2D point, int fluff)
		{
			if (fluff == 0)
			{
				return this.Contains((int)point.X, (int)point.Y);
			}
			return this.ContainsWithFluff((int)point.X, (int)point.Y, fluff);
		}

		// Token: 0x060043DB RID: 17371 RVA: 0x0064BF44 File Offset: 0x0064A144
		public bool ContainsWithFluff(Point point, int fluff)
		{
			if (fluff == 0)
			{
				return this.Contains(point.X, point.Y);
			}
			return this.ContainsWithFluff(point.X, point.Y, fluff);
		}

		// Token: 0x060043DC RID: 17372 RVA: 0x0064BF70 File Offset: 0x0064A170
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

		// Token: 0x060043DD RID: 17373 RVA: 0x0064BFFA File Offset: 0x0064A1FA
		public bool Contains(Vector2D point)
		{
			return this.Contains((int)point.X, (int)point.Y);
		}

		// Token: 0x060043DE RID: 17374 RVA: 0x0064C010 File Offset: 0x0064A210
		public bool Contains(Point point)
		{
			return this.Contains(point.X, point.Y);
		}

		// Token: 0x060043DF RID: 17375 RVA: 0x0064C024 File Offset: 0x0064A224
		public bool Contains(int x, int y)
		{
			return this._hitbox != null && this._hitbox.Value.Contains(x, y);
		}

		// Token: 0x060043E0 RID: 17376 RVA: 0x0064C055 File Offset: 0x0064A255
		public bool Intersects(DungeonBounds bounds)
		{
			return bounds.HasHitbox() && this.Intersects(bounds.Hitbox);
		}

		// Token: 0x060043E1 RID: 17377 RVA: 0x0064C070 File Offset: 0x0064A270
		public bool Intersects(Rectangle hitbox)
		{
			return this._hitbox != null && this._hitbox.Value.Intersects(hitbox);
		}

		// Token: 0x060043E2 RID: 17378 RVA: 0x0064C0A0 File Offset: 0x0064A2A0
		public bool IntersectsWithLineThreePointCheck(Point startPoint, Point endPoint)
		{
			return this.IntersectsWithLineThreePointCheck(startPoint.ToVector2D(), endPoint.ToVector2D());
		}

		// Token: 0x060043E3 RID: 17379 RVA: 0x0064C0B4 File Offset: 0x0064A2B4
		public bool IntersectsWithLineThreePointCheck(int startPointX, int startPointY, int endPointX, int endPointY)
		{
			return this.IntersectsWithLineThreePointCheck(new Vector2D((double)startPointX, (double)startPointY), new Vector2D((double)endPointX, (double)endPointY));
		}

		// Token: 0x060043E4 RID: 17380 RVA: 0x0064C0D0 File Offset: 0x0064A2D0
		public bool IntersectsWithLineThreePointCheck(Vector2D startPoint, Vector2D endPoint)
		{
			return this._hitbox != null && (this.Contains(startPoint) || this.Contains(endPoint) || this.Contains((startPoint + endPoint) / 2.0));
		}

		// Token: 0x060043E5 RID: 17381 RVA: 0x0064C11E File Offset: 0x0064A31E
		public bool HasHitbox()
		{
			return this._hitbox != null;
		}

		// Token: 0x060043E6 RID: 17382 RVA: 0x0064C12B File Offset: 0x0064A32B
		public void SetBoundsLeft(int minX)
		{
			this.Left = minX;
		}

		// Token: 0x060043E7 RID: 17383 RVA: 0x0064C134 File Offset: 0x0064A334
		public void SetBoundsRight(int maxX)
		{
			this.Right = maxX;
		}

		// Token: 0x060043E8 RID: 17384 RVA: 0x0064C13D File Offset: 0x0064A33D
		public void SetBoundsTop(int minY)
		{
			this.Top = minY;
		}

		// Token: 0x060043E9 RID: 17385 RVA: 0x0064C146 File Offset: 0x0064A346
		public void SetBoundsBottom(int maxY)
		{
			this.Bottom = maxY;
		}

		// Token: 0x060043EA RID: 17386 RVA: 0x0064C14F File Offset: 0x0064A34F
		public void SetBounds(Rectangle rect)
		{
			this.SetBounds(rect.Left, rect.Top, rect.Right, rect.Bottom);
		}

		// Token: 0x060043EB RID: 17387 RVA: 0x0064C173 File Offset: 0x0064A373
		public void SetBounds(int minX, int minY, int maxX, int maxY)
		{
			this.Left = minX;
			this.Right = maxX;
			this.Top = minY;
			this.Bottom = maxY;
			this.CalculateHitbox();
		}

		// Token: 0x060043EC RID: 17388 RVA: 0x0064C19C File Offset: 0x0064A39C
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

		// Token: 0x060043ED RID: 17389 RVA: 0x0064C1EC File Offset: 0x0064A3EC
		public void UpdateBounds(DungeonBounds bounds)
		{
			if (this.Width == 0 || this.Height == 0)
			{
				this.SetBounds(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
				return;
			}
			this.UpdateBounds(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
		}

		// Token: 0x060043EE RID: 17390 RVA: 0x0064C248 File Offset: 0x0064A448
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

		// Token: 0x060043EF RID: 17391 RVA: 0x0064C298 File Offset: 0x0064A498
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

		// Token: 0x060043F0 RID: 17392 RVA: 0x0064C310 File Offset: 0x0064A510
		public void Reset()
		{
			this._hitbox = null;
			this.Left = 0;
			this.Right = 0;
			this.Top = 0;
			this.Bottom = 0;
		}

		// Token: 0x060043F1 RID: 17393 RVA: 0x0064C33C File Offset: 0x0064A53C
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

		// Token: 0x04006EE0 RID: 28384
		[JsonProperty]
		private Rectangle? _hitbox;

		// Token: 0x04006EE1 RID: 28385
		private int _boundsLeft;

		// Token: 0x04006EE2 RID: 28386
		private int _boundsRight;

		// Token: 0x04006EE3 RID: 28387
		private int _boundsTop;

		// Token: 0x04006EE4 RID: 28388
		private int _boundsBottom;
	}
}
