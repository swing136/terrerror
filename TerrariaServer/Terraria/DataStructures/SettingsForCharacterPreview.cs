using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000ACA RID: 2762
	public class SettingsForCharacterPreview
	{
		// Token: 0x06004FD1 RID: 20433 RVA: 0x006D50A0 File Offset: 0x006D32A0
		public void ApplyTo(Projectile proj, bool walking)
		{
			proj.position += this.Offset;
			proj.spriteDirection = this.SpriteDirection;
			proj.direction = this.SpriteDirection;
			if (walking)
			{
				this.Selected.ApplyTo(proj);
			}
			else
			{
				this.NotSelected.ApplyTo(proj);
			}
			if (this.CustomAnimation != null)
			{
				this.CustomAnimation(proj, walking);
			}
		}

		// Token: 0x06004FD2 RID: 20434 RVA: 0x006D510E File Offset: 0x006D330E
		public SettingsForCharacterPreview WhenSelected(int? startFrame = null, int? frameCount = null, int? delayPerFrame = null, bool? bounceLoop = null)
		{
			SettingsForCharacterPreview.Modify(ref this.Selected, startFrame, frameCount, delayPerFrame, bounceLoop);
			return this;
		}

		// Token: 0x06004FD3 RID: 20435 RVA: 0x006D5121 File Offset: 0x006D3321
		public SettingsForCharacterPreview WhenNotSelected(int? startFrame = null, int? frameCount = null, int? delayPerFrame = null, bool? bounceLoop = null)
		{
			SettingsForCharacterPreview.Modify(ref this.NotSelected, startFrame, frameCount, delayPerFrame, bounceLoop);
			return this;
		}

		// Token: 0x06004FD4 RID: 20436 RVA: 0x006D5134 File Offset: 0x006D3334
		private static void Modify(ref SettingsForCharacterPreview.SelectionBasedSettings target, int? startFrame, int? frameCount, int? delayPerFrame, bool? bounceLoop)
		{
			if (frameCount != null && frameCount.Value < 1)
			{
				frameCount = new int?(1);
			}
			target.StartFrame = ((startFrame != null) ? startFrame.Value : target.StartFrame);
			target.FrameCount = ((frameCount != null) ? frameCount.Value : target.FrameCount);
			target.DelayPerFrame = ((delayPerFrame != null) ? delayPerFrame.Value : target.DelayPerFrame);
			target.BounceLoop = ((bounceLoop != null) ? bounceLoop.Value : target.BounceLoop);
		}

		// Token: 0x06004FD5 RID: 20437 RVA: 0x006D51D4 File Offset: 0x006D33D4
		public SettingsForCharacterPreview WithOffset(Vector2 offset)
		{
			this.Offset = offset;
			return this;
		}

		// Token: 0x06004FD6 RID: 20438 RVA: 0x006D51DE File Offset: 0x006D33DE
		public SettingsForCharacterPreview WithOffset(float x, float y)
		{
			this.Offset = new Vector2(x, y);
			return this;
		}

		// Token: 0x06004FD7 RID: 20439 RVA: 0x006D51EE File Offset: 0x006D33EE
		public SettingsForCharacterPreview WithSpriteDirection(int spriteDirection)
		{
			this.SpriteDirection = spriteDirection;
			return this;
		}

		// Token: 0x06004FD8 RID: 20440 RVA: 0x006D51F8 File Offset: 0x006D33F8
		public SettingsForCharacterPreview WithCode(SettingsForCharacterPreview.CustomAnimationCode customAnimation)
		{
			this.CustomAnimation = customAnimation;
			return this;
		}

		// Token: 0x04007726 RID: 30502
		public Vector2 Offset;

		// Token: 0x04007727 RID: 30503
		public SettingsForCharacterPreview.SelectionBasedSettings Selected;

		// Token: 0x04007728 RID: 30504
		public SettingsForCharacterPreview.SelectionBasedSettings NotSelected;

		// Token: 0x04007729 RID: 30505
		public int SpriteDirection = 1;

		// Token: 0x0400772A RID: 30506
		public SettingsForCharacterPreview.CustomAnimationCode CustomAnimation;

		// Token: 0x02000ACB RID: 2763
		// (Invoke) Token: 0x06004FDB RID: 20443
		public delegate void CustomAnimationCode(Projectile proj, bool walking);

		// Token: 0x02000ACC RID: 2764
		public struct SelectionBasedSettings
		{
			// Token: 0x06004FDE RID: 20446 RVA: 0x006D5214 File Offset: 0x006D3414
			public void ApplyTo(Projectile proj)
			{
				if (this.FrameCount == 0)
				{
					return;
				}
				if (proj.frame < this.StartFrame)
				{
					proj.frame = this.StartFrame;
				}
				int num = proj.frame - this.StartFrame;
				int num2 = this.FrameCount * this.DelayPerFrame;
				int num3 = num2;
				if (this.BounceLoop)
				{
					num3 = num2 * 2 - this.DelayPerFrame * 2;
				}
				int num4 = proj.frameCounter + 1;
				proj.frameCounter = num4;
				if (num4 >= num3)
				{
					proj.frameCounter = 0;
				}
				num = proj.frameCounter / this.DelayPerFrame;
				if (this.BounceLoop && num >= this.FrameCount)
				{
					num = this.FrameCount * 2 - num - 2;
				}
				proj.frame = this.StartFrame + num;
			}

			// Token: 0x0400772B RID: 30507
			public int StartFrame;

			// Token: 0x0400772C RID: 30508
			public int FrameCount;

			// Token: 0x0400772D RID: 30509
			public int DelayPerFrame;

			// Token: 0x0400772E RID: 30510
			public bool BounceLoop;
		}
	}
}
