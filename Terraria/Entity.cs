using System;
using Microsoft.Xna.Framework;

namespace Terraria
{
	// Token: 0x02000034 RID: 52
	public abstract class Entity : IEntitySourceTarget
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00013330 File Offset: 0x00011530
		public bool AnyWet
		{
			get
			{
				return this.wet || this.lavaWet || this.honeyWet || this.shimmerWet;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00013352 File Offset: 0x00011552
		public virtual Vector2 VisualPosition
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0001335A File Offset: 0x0001155A
		public float AngleTo(Vector2 Destination)
		{
			return (float)Math.Atan2((double)(Destination.Y - this.Center.Y), (double)(Destination.X - this.Center.X));
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00013388 File Offset: 0x00011588
		public float AngleFrom(Vector2 Source)
		{
			return (float)Math.Atan2((double)(this.Center.Y - Source.Y), (double)(this.Center.X - Source.X));
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x000133B6 File Offset: 0x000115B6
		public float Distance(Vector2 Other)
		{
			return Vector2.Distance(this.Center, Other);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000133C4 File Offset: 0x000115C4
		public float DistanceSQ(Vector2 Other)
		{
			return Vector2.DistanceSquared(this.Center, Other);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000133D2 File Offset: 0x000115D2
		public Vector2 DirectionTo(Vector2 Destination)
		{
			return Vector2.Normalize(Destination - this.Center);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000133E5 File Offset: 0x000115E5
		public Vector2 DirectionFrom(Vector2 Source)
		{
			return Vector2.Normalize(this.Center - Source);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000133F8 File Offset: 0x000115F8
		public bool WithinRange(Vector2 Target, float MaxRange)
		{
			return Vector2.DistanceSquared(this.Center, Target) <= MaxRange * MaxRange;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0001340E File Offset: 0x0001160E
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00013447 File Offset: 0x00011647
		public Vector2 Center
		{
			get
			{
				return new Vector2(this.position.X + (float)this.width / 2f, this.position.Y + (float)this.height / 2f);
			}
			set
			{
				this.position = new Vector2(value.X - (float)this.width / 2f, value.Y - (float)this.height / 2f);
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0001347C File Offset: 0x0001167C
		// (set) Token: 0x060001CB RID: 459 RVA: 0x000134A7 File Offset: 0x000116A7
		public Vector2 Left
		{
			get
			{
				return new Vector2(this.position.X, this.position.Y + (float)this.height / 2f);
			}
			set
			{
				this.position = new Vector2(value.X, value.Y - (float)this.height / 2f);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001CC RID: 460 RVA: 0x000134CE File Offset: 0x000116CE
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00013501 File Offset: 0x00011701
		public Vector2 Right
		{
			get
			{
				return new Vector2(this.position.X + (float)this.width, this.position.Y + (float)this.height / 2f);
			}
			set
			{
				this.position = new Vector2(value.X - (float)this.width, value.Y - (float)this.height / 2f);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00013530 File Offset: 0x00011730
		// (set) Token: 0x060001CF RID: 463 RVA: 0x0001355B File Offset: 0x0001175B
		public Vector2 Top
		{
			get
			{
				return new Vector2(this.position.X + (float)this.width / 2f, this.position.Y);
			}
			set
			{
				this.position = new Vector2(value.X - (float)this.width / 2f, value.Y);
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00013352 File Offset: 0x00011552
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00013582 File Offset: 0x00011782
		public Vector2 TopLeft
		{
			get
			{
				return this.position;
			}
			set
			{
				this.position = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0001358B File Offset: 0x0001178B
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x000135B0 File Offset: 0x000117B0
		public Vector2 TopRight
		{
			get
			{
				return new Vector2(this.position.X + (float)this.width, this.position.Y);
			}
			set
			{
				this.position = new Vector2(value.X - (float)this.width, value.Y);
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x000135D1 File Offset: 0x000117D1
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00013604 File Offset: 0x00011804
		public Vector2 Bottom
		{
			get
			{
				return new Vector2(this.position.X + (float)this.width / 2f, this.position.Y + (float)this.height);
			}
			set
			{
				this.position = new Vector2(value.X - (float)this.width / 2f, value.Y - (float)this.height);
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00013633 File Offset: 0x00011833
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00013658 File Offset: 0x00011858
		public Vector2 BottomLeft
		{
			get
			{
				return new Vector2(this.position.X, this.position.Y + (float)this.height);
			}
			set
			{
				this.position = new Vector2(value.X, value.Y - (float)this.height);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00013679 File Offset: 0x00011879
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x000136A6 File Offset: 0x000118A6
		public Vector2 BottomRight
		{
			get
			{
				return new Vector2(this.position.X + (float)this.width, this.position.Y + (float)this.height);
			}
			set
			{
				this.position = new Vector2(value.X - (float)this.width, value.Y - (float)this.height);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001DA RID: 474 RVA: 0x000136CF File Offset: 0x000118CF
		// (set) Token: 0x060001DB RID: 475 RVA: 0x000136E4 File Offset: 0x000118E4
		public Vector2 Size
		{
			get
			{
				return new Vector2((float)this.width, (float)this.height);
			}
			set
			{
				this.width = (int)value.X;
				this.height = (int)value.Y;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00013700 File Offset: 0x00011900
		// (set) Token: 0x060001DD RID: 477 RVA: 0x0001372B File Offset: 0x0001192B
		public Rectangle Hitbox
		{
			get
			{
				return new Rectangle((int)this.position.X, (int)this.position.Y, this.width, this.height);
			}
			set
			{
				this.position = new Vector2((float)value.X, (float)value.Y);
				this.width = value.Width;
				this.height = value.Height;
			}
		}

		// Token: 0x04000186 RID: 390
		public int whoAmI;

		// Token: 0x04000187 RID: 391
		public Vector2 position;

		// Token: 0x04000188 RID: 392
		public Vector2 velocity;

		// Token: 0x04000189 RID: 393
		public Vector2 oldPosition;

		// Token: 0x0400018A RID: 394
		public Vector2 oldVelocity;

		// Token: 0x0400018B RID: 395
		public int oldDirection;

		// Token: 0x0400018C RID: 396
		public int direction = 1;

		// Token: 0x0400018D RID: 397
		public int width;

		// Token: 0x0400018E RID: 398
		public int height;

		// Token: 0x0400018F RID: 399
		public bool wet;

		// Token: 0x04000190 RID: 400
		public bool shimmerWet;

		// Token: 0x04000191 RID: 401
		public bool honeyWet;

		// Token: 0x04000192 RID: 402
		public byte wetCount;

		// Token: 0x04000193 RID: 403
		public bool lavaWet;
	}
}
