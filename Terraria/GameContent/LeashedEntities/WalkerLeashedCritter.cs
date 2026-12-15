using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x0200092A RID: 2346
	public class WalkerLeashedCritter : LeashedCritter
	{
		// Token: 0x0600488C RID: 18572 RVA: 0x00692340 File Offset: 0x00690540
		public WalkerLeashedCritter()
		{
			this.walkingPace = 0.8f;
			this.strayingRangeInBlocksX = (this.strayingRangeInBlocksY = 3);
		}

		// Token: 0x0600488D RID: 18573 RVA: 0x00692370 File Offset: 0x00690570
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

		// Token: 0x0600488E RID: 18574 RVA: 0x006924CC File Offset: 0x006906CC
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

		// Token: 0x0600488F RID: 18575 RVA: 0x00692628 File Offset: 0x00690828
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

		// Token: 0x06004890 RID: 18576 RVA: 0x00692748 File Offset: 0x00690948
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

		// Token: 0x06004891 RID: 18577 RVA: 0x006927F0 File Offset: 0x006909F0
		protected override void CopyToDummy()
		{
			base.CopyToDummy();
			if (this.State == 4)
			{
				LeashedCritter._dummy.Opacity = (float)this.WaitTime / 20f;
			}
		}

		// Token: 0x06004892 RID: 18578 RVA: 0x00692818 File Offset: 0x00690A18
		public override Vector2 GetDrawOffset()
		{
			Point16 point = base.Center.ToTileCoordinates16();
			if (Framing.GetTileSafely((int)point.X, (int)(point.Y + 1)).halfBrick())
			{
				return new Vector2(0f, 8f);
			}
			return base.GetDrawOffset();
		}

		// Token: 0x04007204 RID: 29188
		public static WalkerLeashedCritter Prototype = new WalkerLeashedCritter();

		// Token: 0x04007205 RID: 29189
		private const int State_Standing = 0;

		// Token: 0x04007206 RID: 29190
		private const int State_PickDirection = 1;

		// Token: 0x04007207 RID: 29191
		private const int State_Walking = 2;

		// Token: 0x04007208 RID: 29192
		private const int State_Falling = 3;

		// Token: 0x04007209 RID: 29193
		private const int State_Recalling = 4;

		// Token: 0x0400720A RID: 29194
		protected float walkingPace;
	}
}
