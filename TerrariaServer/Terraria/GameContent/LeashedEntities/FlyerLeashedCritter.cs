using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000798 RID: 1944
	public class FlyerLeashedCritter : LeashedCritter
	{
		// Token: 0x06003FD1 RID: 16337 RVA: 0x00636184 File Offset: 0x00634384
		public FlyerLeashedCritter()
		{
			this.anchorStyle = 4;
			this.strayingRangeInBlocksX = (this.strayingRangeInBlocksY = 7);
			this.minWaitTime = 60;
			this.maxWaitTime = 300;
			this.maxFlySpeed = 1f;
			this.acceleration = 0.2f;
			this.brakeDuration = 10;
		}

		// Token: 0x06003FD2 RID: 16338 RVA: 0x006361DF File Offset: 0x006343DF
		public override void Spawn(bool newlyAdded)
		{
			base.Spawn(newlyAdded);
			if (!WorldGen.SolidTileAllowPlatformTopFrame((int)base.AnchorPosition.X, (int)(base.AnchorPosition.Y + 1)))
			{
				this.velocity.Y = 0.0001f;
			}
			this.PickNewTarget();
		}

		// Token: 0x06003FD3 RID: 16339 RVA: 0x00636220 File Offset: 0x00634420
		protected void PickNewTarget()
		{
			bool flag = this.hasGroundBias && base.AnchorPosition.Y == this.TargetPosition.Y && this.rand.Next(4) != 0;
			this.TargetPosition = new Point16((int)base.AnchorPosition.X + this.rand.Next(-this.strayingRangeInBlocksX, this.strayingRangeInBlocksX + 1), (int)base.AnchorPosition.Y + this.rand.Next(-this.strayingRangeInBlocksY, 1));
			if (flag)
			{
				this.TargetPosition.Y = base.AnchorPosition.Y;
			}
		}

		// Token: 0x06003FD4 RID: 16340 RVA: 0x006362C7 File Offset: 0x006344C7
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			if (this.velocity.Y != 0f)
			{
				LeashedCritter._dummy.rotation = this.velocity.X * this.rotationScalar;
			}
		}

		// Token: 0x06003FD5 RID: 16341 RVA: 0x00636300 File Offset: 0x00634500
		public override void Update()
		{
			base.Update();
			this.WaitTime -= 1;
			if (this.WaitTime <= 0)
			{
				this.WaitTime = (short)this.rand.Next(this.minWaitTime, this.maxWaitTime + 1);
				this.PickNewTarget();
			}
			Point point = base.Center.ToTileCoordinates();
			Vector2 vector = this.TargetPosition.ToWorldCoordinates(8f, 8f);
			Vector2 value = vector - base.Center;
			float num = value.Length();
			Vector2 vector2 = value / num;
			if (vector2.HasNaNs())
			{
				vector2 = Vector2.Zero;
			}
			this.velocity += vector2 * this.acceleration;
			float num2 = this.velocity.Length();
			float val = Math.Min(1f, num / ((float)this.brakeDuration * this.maxFlySpeed));
			float num3 = this.maxFlySpeed * Math.Max(val, 0.25f);
			if (num2 > num3)
			{
				this.velocity *= num3 / num2;
			}
			bool flag = num < this.maxFlySpeed;
			bool flag2 = flag;
			if (!flag2)
			{
				Point point2 = (base.Center + base.Size * 0.5f * vector2 + this.velocity).ToTileCoordinates();
				flag2 = (WorldGen.SolidTileAllowPlatformTopFrame(point2.X, point2.Y) || this.IsBlockedByMedium(point, point2));
			}
			if (flag2)
			{
				bool flag3 = false;
				if (flag)
				{
					base.Center = vector;
					flag3 = true;
				}
				this.velocity.X = 0f;
				this.velocity.Y = ((flag3 && WorldGen.SolidTileAllowPlatformTopFrame(point.X, point.Y + 1)) ? 0f : 0.0001f);
			}
			else
			{
				base.Center += this.velocity;
				if (this.velocity.Y == 0f && !WorldGen.SolidTileAllowPlatformTopFrame(point.X, point.Y + 1))
				{
					this.velocity.Y = 0.0001f;
				}
			}
			int num4 = Math.Sign(this.velocity.X);
			if (num4 != 0 && num4 != this.direction)
			{
				this.direction = num4;
				this.spriteDirection = -this.direction;
			}
			if (Main.netMode != 2 && LeashedEntity.VisualCullingRect.Contains(base.Center.ToPoint()))
			{
				this.VisualEffects();
			}
			this.CopyToDummy();
			LeashedCritter._dummy.FindFrame();
			base.CopyFromDummy();
		}

		// Token: 0x06003FD6 RID: 16342 RVA: 0x006365A0 File Offset: 0x006347A0
		private bool IsBlockedByMedium(Point origin, Point destination)
		{
			if (origin == destination)
			{
				return false;
			}
			int num = this.isAquatic ? 255 : 0;
			int num2;
			int num3;
			bool flag = this.IsLiquidBoundary(origin, out num2, out num3);
			bool flag2 = num3 > 0;
			bool flag3 = num2 == num;
			if (flag || flag2 || !flag3)
			{
				return false;
			}
			int num4;
			int num5;
			bool flag4 = this.IsLiquidBoundary(destination, out num4, out num5);
			bool flag5 = num5 > 0;
			bool flag6 = num4 == num;
			return flag4 || flag5 || !flag6;
		}

		// Token: 0x06003FD7 RID: 16343 RVA: 0x00636618 File Offset: 0x00634818
		private bool IsLiquidBoundary(Point coordinates, out int liquidAmount, out int liquidType)
		{
			Tile tileSafely = Framing.GetTileSafely(coordinates);
			liquidAmount = (int)tileSafely.liquid;
			liquidType = ((tileSafely.liquid > 0) ? ((int)tileSafely.liquidType()) : -1);
			if (tileSafely.nactive() && Main.tileSolid[(int)tileSafely.type] && !Main.tileSolidTop[(int)tileSafely.type])
			{
				return false;
			}
			if (liquidAmount > 0 && liquidAmount < 255)
			{
				return true;
			}
			if (liquidAmount == 0)
			{
				coordinates.Y++;
				Tile tileSafely2 = Framing.GetTileSafely(coordinates);
				return tileSafely2.liquid == byte.MaxValue && (!tileSafely2.nactive() || !Main.tileSolid[(int)tileSafely2.type] || Main.tileSolidTop[(int)tileSafely2.type]);
			}
			coordinates.Y--;
			Tile tileSafely3 = Framing.GetTileSafely(coordinates);
			return tileSafely3.liquid == 0 && (!tileSafely3.nactive() || !Main.tileSolid[(int)tileSafely3.type] || Main.tileSolidTop[(int)tileSafely3.type]);
		}

		// Token: 0x06003FD8 RID: 16344 RVA: 0x0063670C File Offset: 0x0063490C
		public override Vector2 GetDrawOffset()
		{
			if (this.velocity.Y == 0f)
			{
				Point16 point = base.Center.ToTileCoordinates16();
				if (Framing.GetTileSafely((int)point.X, (int)(point.Y + 1)).halfBrick())
				{
					return new Vector2(0f, 8f);
				}
				return Vector2.Zero;
			}
			else
			{
				if (this.hoverPeriod == 0f || this.hoverAmplitude == 0f)
				{
					return Vector2.Zero;
				}
				return this.GetBobbingOffset();
			}
		}

		// Token: 0x06003FD9 RID: 16345 RVA: 0x00636790 File Offset: 0x00634990
		protected Vector2 GetBobbingOffset()
		{
			double num = Main.timeForVisualEffects + (double)(this.whoAmI * this.npcType);
			num *= (double)(this.hoverPeriod * 6.2831855f);
			return new Vector2(0f, (float)Math.Sin(num) * this.hoverAmplitude);
		}

		// Token: 0x04006D20 RID: 27936
		public static FlyerLeashedCritter Prototype = new FlyerLeashedCritter();

		// Token: 0x04006D21 RID: 27937
		protected int minWaitTime;

		// Token: 0x04006D22 RID: 27938
		protected int maxWaitTime;

		// Token: 0x04006D23 RID: 27939
		protected float maxFlySpeed;

		// Token: 0x04006D24 RID: 27940
		protected float acceleration;

		// Token: 0x04006D25 RID: 27941
		protected int brakeDuration;

		// Token: 0x04006D26 RID: 27942
		protected float rotationScalar;

		// Token: 0x04006D27 RID: 27943
		protected float hoverAmplitude;

		// Token: 0x04006D28 RID: 27944
		protected float hoverPeriod;

		// Token: 0x04006D29 RID: 27945
		protected bool hasGroundBias;

		// Token: 0x04006D2A RID: 27946
		private const float HoverYVelocity = 0.0001f;
	}
}
