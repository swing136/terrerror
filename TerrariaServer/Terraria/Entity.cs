using System;
using Microsoft.Xna.Framework;

namespace Terraria
{
	// Token: 0x02000033 RID: 51
	public abstract class Entity : IEntitySourceTarget
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00021ECF File Offset: 0x000200CF
		public bool AnyWet
		{
			get
			{
				return this.wet || this.lavaWet || this.honeyWet || this.shimmerWet;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00021EF1 File Offset: 0x000200F1
		public virtual Vector2 VisualPosition
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00021EF9 File Offset: 0x000200F9
		public float AngleTo(Vector2 Destination)
		{
			return (float)Math.Atan2((double)(Destination.Y - this.Center.Y), (double)(Destination.X - this.Center.X));
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00021F27 File Offset: 0x00020127
		public float AngleFrom(Vector2 Source)
		{
			return (float)Math.Atan2((double)(this.Center.Y - Source.Y), (double)(this.Center.X - Source.X));
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00021F55 File Offset: 0x00020155
		public float Distance(Vector2 Other)
		{
			return Vector2.Distance(this.Center, Other);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00021F63 File Offset: 0x00020163
		public float DistanceSQ(Vector2 Other)
		{
			return Vector2.DistanceSquared(this.Center, Other);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00021F71 File Offset: 0x00020171
		public Vector2 DirectionTo(Vector2 Destination)
		{
			return Vector2.Normalize(Destination - this.Center);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00021F84 File Offset: 0x00020184
		public Vector2 DirectionFrom(Vector2 Source)
		{
			return Vector2.Normalize(this.Center - Source);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00021F97 File Offset: 0x00020197
		public bool WithinRange(Vector2 Target, float MaxRange)
		{
			return Vector2.DistanceSquared(this.Center, Target) <= MaxRange * MaxRange;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00021FAD File Offset: 0x000201AD
		// (set) Token: 0x060001BF RID: 447 RVA: 0x00021FE6 File Offset: 0x000201E6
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0002201B File Offset: 0x0002021B
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x00022046 File Offset: 0x00020246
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0002206D File Offset: 0x0002026D
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x000220A0 File Offset: 0x000202A0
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x000220CF File Offset: 0x000202CF
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x000220FA File Offset: 0x000202FA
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00021EF1 File Offset: 0x000200F1
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00022121 File Offset: 0x00020321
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0002212A File Offset: 0x0002032A
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x0002214F File Offset: 0x0002034F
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00022170 File Offset: 0x00020370
		// (set) Token: 0x060001CB RID: 459 RVA: 0x000221A3 File Offset: 0x000203A3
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060001CC RID: 460 RVA: 0x000221D2 File Offset: 0x000203D2
		// (set) Token: 0x060001CD RID: 461 RVA: 0x000221F7 File Offset: 0x000203F7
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00022218 File Offset: 0x00020418
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00022245 File Offset: 0x00020445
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0002226E File Offset: 0x0002046E
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00022283 File Offset: 0x00020483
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0002229F File Offset: 0x0002049F
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x000222CA File Offset: 0x000204CA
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

		// Token: 0x04000124 RID: 292
		public int whoAmI;

		// Token: 0x04000125 RID: 293
		public Vector2 position;

		// Token: 0x04000126 RID: 294
		public Vector2 velocity;

		// Token: 0x04000127 RID: 295
		public Vector2 oldPosition;

		// Token: 0x04000128 RID: 296
		public Vector2 oldVelocity;

		// Token: 0x04000129 RID: 297
		public int oldDirection;

		// Token: 0x0400012A RID: 298
		public int direction = 1;

		// Token: 0x0400012B RID: 299
		public int width;

		// Token: 0x0400012C RID: 300
		public int height;

		// Token: 0x0400012D RID: 301
		public bool wet;

		// Token: 0x0400012E RID: 302
		public bool shimmerWet;

		// Token: 0x0400012F RID: 303
		public bool honeyWet;

		// Token: 0x04000130 RID: 304
		public byte wetCount;

		// Token: 0x04000131 RID: 305
		public bool lavaWet;
	}
}
