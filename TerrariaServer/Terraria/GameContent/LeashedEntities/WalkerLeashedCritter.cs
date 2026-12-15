using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x020007A9 RID: 1961
	public class WalkerLeashedCritter : LeashedCritter
	{
		// Token: 0x06004039 RID: 16441 RVA: 0x00638FB8 File Offset: 0x006371B8
		public WalkerLeashedCritter()
		{
			this.walkingPace = 0.8f;
			this.strayingRangeInBlocksX = (this.strayingRangeInBlocksY = 3);
		}

		// Token: 0x0600403A RID: 16442 RVA: 0x00638FE8 File Offset: 0x006371E8
		protected bool AdvanceTargetPosition()
		{
			if (Math.Abs((int)(this.TargetPosition.X - base.AnchorPosition.X)) >= this.strayingRangeInBlocksX)
			{
				this.direction = Math.Sign((int)(base.AnchorPosition.X - this.TargetPosition.X));
			}
			if (!WorldGen.InWorld((int)this.TargetPosition.X + this.direction, (int)this.TargetPosition.Y, 0))
			{
				this.direction *= -1;
			}
			this.spriteDirection = this.direction;
			int num = (int)this.TargetPosition.X + this.direction;
			short y = this.TargetPosition.Y;
			bool flag = !WorldGen.SolidTileAllowTopSlope(num, (int)(y - 1));
			bool flag2 = !WorldGen.SolidTileNoPlatforms(num, (int)y);
			bool flag3 = !WorldGen.SolidTileAllowBottomSlope(num, (int)(y + 1));
			bool flag4 = WorldGen.AnyLiquidAt(num, (int)(y + 1), -1);
			bool flag5 = !WorldGen.SolidTileAllowBottomSlope(num, (int)(y + 2));
			bool flag6 = flag && !flag2;
			bool flag7 = flag2 && flag3 && !flag4 && !flag5;
			bool flag8 = flag2 && !flag3;
			if (flag6)
			{
				this.TargetPosition = new Point16(num, (int)(y - 1));
			}
			else if (flag7)
			{
				this.TargetPosition = new Point16(num, (int)(y + 1));
			}
			else
			{
				if (!flag8)
				{
					return false;
				}
				this.TargetPosition = new Point16(num, (int)y);
			}
			return true;
		}

		// Token: 0x0600403B RID: 16443 RVA: 0x00639144 File Offset: 0x00637344
		public override void Update()
		{
			base.Update();
			Point16 point = base.Center.ToTileCoordinates16();
			this.HandleFalling(point);
			this.WaitTime -= 1;
			if (this.WaitTime <= 0)
			{
				if (this.State == 4)
				{
					base.Recall();
				}
				this.WaitTime = (short)this.rand.Next(60, 61);
				this.State = (byte)this.rand.Next(2);
			}
			this.HandleWalking();
			int value = (int)(this.TargetPosition.X - point.X);
			int num = (int)(this.TargetPosition.Y - point.Y);
			if (Math.Abs(value) == 1 && Math.Abs(num) == 1)
			{
				this.velocity.Y = (float)(num * 2);
			}
			float maxAmountAllowedToMove = this.velocity.Length();
			Vector2 vector = this.TargetPosition.ToWorldCoordinates(8f, 8f);
			base.Center = base.Center.MoveTowards(vector, maxAmountAllowedToMove);
			if (base.Center == vector && this.State == 0)
			{
				this.velocity = Vector2.Zero;
			}
			if (Main.netMode != 2 && LeashedEntity.VisualCullingRect.Contains(base.Center.ToPoint()))
			{
				this.VisualEffects();
			}
			this.CopyToDummy();
			LeashedCritter._dummy.FindFrame();
			base.CopyFromDummy();
		}

		// Token: 0x0600403C RID: 16444 RVA: 0x006392A0 File Offset: 0x006374A0
		private void HandleFalling(Point16 tilePosition)
		{
			if (WorldGen.SolidTileAllowPlatformTopFrame((int)tilePosition.X, (int)(tilePosition.Y + 1)))
			{
				this.velocity.Y = 0f;
				if (this.State == 3 || this.State == 4)
				{
					base.Center = this.TargetPosition.ToWorldCoordinates(8f, 8f);
				}
				if (this.State != 3)
				{
					return;
				}
				this.State = 0;
				this.WaitTime = 0;
				return;
			}
			else
			{
				this.velocity.Y = this.velocity.Y + LeashedCritter.gravity;
				if (this.velocity.Y > LeashedCritter.maxFallSpeed)
				{
					this.velocity.Y = LeashedCritter.maxFallSpeed;
				}
				this.TargetPosition.X = tilePosition.X;
				this.TargetPosition.Y = (short)Math.Min((int)(tilePosition.Y + 1), Main.maxTilesY - 1);
				if (this.State == 4)
				{
					return;
				}
				if ((int)(this.TargetPosition.Y - base.AnchorPosition.Y) > this.strayingRangeInBlocksY)
				{
					this.State = 4;
					this.WaitTime = 20;
					return;
				}
				this.State = 3;
				return;
			}
		}

		// Token: 0x0600403D RID: 16445 RVA: 0x006393C0 File Offset: 0x006375C0
		private void HandleWalking()
		{
			if (this.State == 3 || this.State == 4)
			{
				return;
			}
			this.velocity.X = this.walkingPace * (float)this.direction;
			if (this.State == 0)
			{
				return;
			}
			if (base.Center.Distance(this.TargetPosition.ToWorldCoordinates(8f, 8f)) >= 1f)
			{
				return;
			}
			if (this.State == 1)
			{
				this.direction = this.rand.Next(2) * 2 - 1;
				this.State = 2;
			}
			if (this.AdvanceTargetPosition())
			{
				return;
			}
			this.WaitTime = 30;
			this.State = 0;
		}

		// Token: 0x0600403E RID: 16446 RVA: 0x00639468 File Offset: 0x00637668
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			if (this.State == 4)
			{
				LeashedCritter._dummy.Opacity = (float)this.WaitTime / 20f;
			}
		}

		// Token: 0x0600403F RID: 16447 RVA: 0x00639490 File Offset: 0x00637690
		public override Vector2 GetDrawOffset()
		{
			Point16 point = base.Center.ToTileCoordinates16();
			if (Framing.GetTileSafely((int)point.X, (int)(point.Y + 1)).halfBrick())
			{
				return new Vector2(0f, 8f);
			}
			return base.GetDrawOffset();
		}

		// Token: 0x04006D70 RID: 28016
		public static WalkerLeashedCritter Prototype = new WalkerLeashedCritter();

		// Token: 0x04006D71 RID: 28017
		private const int State_Standing = 0;

		// Token: 0x04006D72 RID: 28018
		private const int State_PickDirection = 1;

		// Token: 0x04006D73 RID: 28019
		private const int State_Walking = 2;

		// Token: 0x04006D74 RID: 28020
		private const int State_Falling = 3;

		// Token: 0x04006D75 RID: 28021
		private const int State_Recalling = 4;

		// Token: 0x04006D76 RID: 28022
		protected float walkingPace;
	}
}
