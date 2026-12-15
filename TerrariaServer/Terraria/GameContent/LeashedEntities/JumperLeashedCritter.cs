using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x020007A5 RID: 1957
	public class JumperLeashedCritter : LeashedCritter
	{
		// Token: 0x06004009 RID: 16393 RVA: 0x006372D0 File Offset: 0x006354D0
		public JumperLeashedCritter()
		{
			this.strayingRangeInBlocksX = (this.strayingRangeInBlocksY = 12);
			this.minWaitTime = 180;
			this.maxWaitTime = 300;
			this.maxJumpWidth = 112f;
			this.minJumpWidth = 48f;
			this.maxJumpHeight = 64f;
			this.maxJumpDuration = 30f;
			this.jumpCooldown = 60;
			this.canStandOnWater = false;
		}

		// Token: 0x0600400A RID: 16394 RVA: 0x00637345 File Offset: 0x00635545
		public override void Spawn(bool newlyAdded)
		{
			base.Spawn(newlyAdded);
			this.PickNewTarget();
			this.SetJumpCooldown();
		}

		// Token: 0x0600400B RID: 16395 RVA: 0x0063735C File Offset: 0x0063555C
		public override void Update()
		{
			base.Update();
			this.WaitTime -= 1;
			if (this.WaitTime <= 0)
			{
				byte state = this.State;
				if (state != 0)
				{
					if (state == 1)
					{
						base.Recall();
						this.PickNewTarget();
						this.SetJumpCooldown();
						this.State = 0;
					}
				}
				else if (!this.TryStartJump())
				{
					this.PickNewTarget();
					this.SetJumpCooldown();
				}
			}
			bool flag;
			this.Move(out flag);
			if (flag && this.State != 1)
			{
				this.PickNewTarget();
				this.SetJumpCooldown();
			}
			if ((this.TargetPosition.ToWorldCoordinates(8f, 8f) - base.Center).Length() < 8f && this.CanStandOnTile(this.TargetPosition))
			{
				base.Center = this.TargetPosition.ToWorldCoordinates(8f, 8f);
				this.velocity = Vector2.Zero;
				this.PickNewTarget();
				this.SetJumpCooldown();
			}
			this.spriteDirection = this.direction;
			if (Main.netMode != 2 && LeashedEntity.VisualCullingRect.Contains(base.Center.ToPoint()))
			{
				this.VisualEffects();
			}
			this.CopyToDummy();
			LeashedCritter._dummy.FindFrame();
			base.CopyFromDummy();
		}

		// Token: 0x0600400C RID: 16396 RVA: 0x006374A4 File Offset: 0x006356A4
		private void SetJumpCooldown()
		{
			this.WaitTime = (short)this.rand.Next(this.minWaitTime, this.maxWaitTime + 1);
		}

		// Token: 0x0600400D RID: 16397 RVA: 0x006374C8 File Offset: 0x006356C8
		private bool TryStartJump()
		{
			Vector2 vector = this.TargetPosition.ToWorldCoordinates(8f, 8f) - base.Center;
			if (vector.Y * -1f > this.maxJumpHeight)
			{
				return false;
			}
			float num = Math.Min(Math.Abs(vector.X), this.maxJumpWidth);
			if (num <= this.minJumpWidth)
			{
				return false;
			}
			float num2 = num / this.maxJumpWidth;
			float num3 = this.maxJumpDuration * num2;
			float num4 = vector.Y * num2 / num3 - 0.5f * LeashedCritter.gravity * num3;
			if (num4 >= LeashedCritter.gravity * -1f)
			{
				return false;
			}
			this.direction = Math.Sign(vector.X);
			this.velocity.X = num / num3 * (float)this.direction;
			this.velocity.Y = num4;
			this.WaitTime = (short)(num3 + (float)this.jumpCooldown);
			return true;
		}

		// Token: 0x0600400E RID: 16398 RVA: 0x006375B4 File Offset: 0x006357B4
		private void Move(out bool hitSomething)
		{
			hitSomething = false;
			Point point = base.Center.ToTileCoordinates();
			int num = Math.Sign((int)this.velocity.X);
			if (num != 0)
			{
				this.direction = num;
			}
			int num2 = Math.Sign((int)this.velocity.Y);
			Vector2 value = new Vector2((float)num, (float)num2) * base.Size * 0.5f;
			Vector2 vector = base.Center + value + this.velocity;
			Point point2 = vector.ToTileCoordinates();
			if (WorldGen.AnyLiquidAt(point, 0))
			{
				this.velocity.Y = this.velocity.Y - JumperLeashedCritter.buoyancy;
				if (this.State != 1)
				{
					this.WaitTime = (short)this.minWaitTime;
				}
			}
			if (!WorldGen.SolidTileAllowPlatformTopFrame(point2.X, point2.Y))
			{
				this.Move_NoObstruction(point, vector.Y);
				return;
			}
			hitSomething = true;
			bool flag = false;
			if (num2 != 0)
			{
				Point point3 = point;
				point3.Y += num2;
				flag = WorldGen.SolidTileAllowPlatformTopFrame(point3.X, point3.Y);
			}
			bool flag2 = false;
			if (num != 0)
			{
				Point point4 = point;
				point4.X += num;
				flag2 = WorldGen.SolidTileNoPlatforms(point4.X, point4.Y);
			}
			if (flag)
			{
				this.velocity.Y = 0f;
			}
			if (flag2)
			{
				this.velocity.X = 0f;
			}
			if (!flag && !flag2)
			{
				this.velocity = Vector2.Zero;
			}
		}

		// Token: 0x0600400F RID: 16399 RVA: 0x00637728 File Offset: 0x00635928
		private void Move_NoObstruction(Point currentTile, float nextY)
		{
			if (this.velocity.Y >= 0f && nextY % 16f >= 8f)
			{
				Point tile = currentTile;
				tile.Y++;
				if (this.CanStandOnTile(tile))
				{
					base.Center = currentTile.ToWorldCoordinates(8f, 8f);
					this.velocity = Vector2.Zero;
					return;
				}
			}
			base.Center += this.velocity;
			this.velocity.Y = MathHelper.Clamp(this.velocity.Y + LeashedCritter.gravity, -LeashedCritter.maxFallSpeed, LeashedCritter.maxFallSpeed);
			if (this.State != 1 && Math.Abs(currentTile.Y - (int)base.AnchorPosition.Y) > this.strayingRangeInBlocksY)
			{
				this.State = 1;
				this.WaitTime = 20;
			}
		}

		// Token: 0x06004010 RID: 16400 RVA: 0x00637808 File Offset: 0x00635A08
		private void PickNewTarget()
		{
			int num = (int)(this.maxJumpWidth / 16f);
			int num2 = (int)(this.minJumpWidth / 16f);
			int num3 = (int)this.TargetPosition.X - ((int)base.AnchorPosition.X - this.strayingRangeInBlocksX);
			int num4 = (int)base.AnchorPosition.X + this.strayingRangeInBlocksX - (int)this.TargetPosition.X;
			bool flag = num3 >= num2;
			bool flag2 = num4 >= num2;
			if (!flag && !flag2)
			{
				return;
			}
			int num5;
			if (flag && flag2)
			{
				num5 = this.rand.Next(2) * 2 - 1;
			}
			else
			{
				num5 = (flag ? -1 : 1);
			}
			int num6 = (num5 < 1) ? num3 : num4;
			int num7 = this.rand.Next(1, num6 / num + 1);
			int num8 = num6 % num;
			if (num8 < num2)
			{
				num8 = 0;
			}
			int startX = (int)this.TargetPosition.X + (num7 * num + num8) * num5;
			Point16 targetPosition;
			if (!this.TryGetReachableTile(startX, out targetPosition))
			{
				return;
			}
			this.TargetPosition = targetPosition;
		}

		// Token: 0x06004011 RID: 16401 RVA: 0x0063790C File Offset: 0x00635B0C
		private bool TryGetReachableTile(int startX, out Point16 tile)
		{
			tile = Point16.Zero;
			int num = Math.Sign((int)base.AnchorPosition.X - startX);
			if (num == 0)
			{
				return false;
			}
			short num2 = (short)Math.Min((int)base.AnchorPosition.Y, (int)(base.Center.Y / 16f));
			for (int num3 = startX; num3 != (int)base.AnchorPosition.X; num3 += num)
			{
				tile = new Point16(num3, (int)num2);
				if (WorldGen.SolidTileAllowPlatformTopFrame((int)tile.X, (int)tile.Y) || WorldGen.AnyLiquidAt(tile, 0))
				{
					float num4 = this.maxJumpHeight / 16f;
					int num5 = 0;
					while ((float)num5 < num4)
					{
						tile.Y -= 1;
						if (!WorldGen.SolidTileAllowPlatformTopFrame((int)tile.X, (int)tile.Y) && !WorldGen.AnyLiquidAt(tile, 0))
						{
							return true;
						}
						num5++;
					}
				}
				else
				{
					int num6 = (int)base.AnchorPosition.Y + this.strayingRangeInBlocksY;
					tile.Y = num2 + 1;
					while ((int)tile.Y < num6)
					{
						if (this.CanStandOnTile(tile))
						{
							tile.Y -= 1;
							return true;
						}
						tile.Y += 1;
					}
				}
			}
			return false;
		}

		// Token: 0x06004012 RID: 16402 RVA: 0x00637A5C File Offset: 0x00635C5C
		private bool CanStandOnTile(Point tile)
		{
			return WorldGen.SolidTileAllowPlatformTopFrame(tile.X, tile.Y) || (this.canStandOnWater && WorldGen.AnyLiquidAt(tile, 0) && !WorldGen.AnyLiquidAt(tile.X, tile.Y - 1, 0));
		}

		// Token: 0x06004013 RID: 16403 RVA: 0x00637AA8 File Offset: 0x00635CA8
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			if (this.State == 1)
			{
				LeashedCritter._dummy.Opacity = (float)this.WaitTime / 20f;
			}
		}

		// Token: 0x06004014 RID: 16404 RVA: 0x00637AD0 File Offset: 0x00635CD0
		public override Vector2 GetDrawOffset()
		{
			Point16 point = base.Center.ToTileCoordinates16();
			if (Framing.GetTileSafely((int)point.X, (int)(point.Y + 1)).halfBrick())
			{
				return new Vector2(0f, base.Center.Y % 16f);
			}
			return base.GetDrawOffset();
		}

		// Token: 0x04006D3D RID: 27965
		public static JumperLeashedCritter Prototype = new JumperLeashedCritter();

		// Token: 0x04006D3E RID: 27966
		private const int State_Normal = 0;

		// Token: 0x04006D3F RID: 27967
		private const int State_Recalling = 1;

		// Token: 0x04006D40 RID: 27968
		protected int minWaitTime;

		// Token: 0x04006D41 RID: 27969
		protected int maxWaitTime;

		// Token: 0x04006D42 RID: 27970
		protected float maxJumpWidth;

		// Token: 0x04006D43 RID: 27971
		protected float minJumpWidth;

		// Token: 0x04006D44 RID: 27972
		protected float maxJumpHeight;

		// Token: 0x04006D45 RID: 27973
		protected float maxJumpDuration;

		// Token: 0x04006D46 RID: 27974
		protected int jumpCooldown;

		// Token: 0x04006D47 RID: 27975
		protected bool canStandOnWater;

		// Token: 0x04006D48 RID: 27976
		protected static readonly float buoyancy = 0.4f;
	}
}
