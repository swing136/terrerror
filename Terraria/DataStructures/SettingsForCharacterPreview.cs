using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA1 RID: 2721
	public class SettingsForCharacterPreview
	{
		// Token: 0x06004FAE RID: 20398 RVA: 0x006D6A68 File Offset: 0x006D4C68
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

		// Token: 0x06004FAF RID: 20399 RVA: 0x006D6AD6 File Offset: 0x006D4CD6
		public SettingsForCharacterPreview WhenSelected(int? startFrame = null, int? frameCount = null, int? delayPerFrame = null, bool? bounceLoop = null)
		{
			SettingsForCharacterPreview.Modify(ref this.Selected, startFrame, frameCount, delayPerFrame, bounceLoop);
			return this;
		}

		// Token: 0x06004FB0 RID: 20400 RVA: 0x006D6AE9 File Offset: 0x006D4CE9
		public SettingsForCharacterPreview WhenNotSelected(int? startFrame = null, int? frameCount = null, int? delayPerFrame = null, bool? bounceLoop = null)
		{
			SettingsForCharacterPreview.Modify(ref this.NotSelected, startFrame, frameCount, delayPerFrame, bounceLoop);
			return this;
		}

		// Token: 0x06004FB1 RID: 20401 RVA: 0x006D6AFC File Offset: 0x006D4CFC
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

		// Token: 0x06004FB2 RID: 20402 RVA: 0x006D6B9C File Offset: 0x006D4D9C
		public SettingsForCharacterPreview WithOffset(Vector2 offset)
		{
			this.Offset = offset;
			return this;
		}

		// Token: 0x06004FB3 RID: 20403 RVA: 0x006D6BA6 File Offset: 0x006D4DA6
		public SettingsForCharacterPreview WithOffset(float x, float y)
		{
			this.Offset = new Vector2(x, y);
			return this;
		}

		// Token: 0x06004FB4 RID: 20404 RVA: 0x006D6BB6 File Offset: 0x006D4DB6
		public SettingsForCharacterPreview WithSpriteDirection(int spriteDirection)
		{
			this.SpriteDirection = spriteDirection;
			return this;
		}

		// Token: 0x06004FB5 RID: 20405 RVA: 0x006D6BC0 File Offset: 0x006D4DC0
		public SettingsForCharacterPreview WithCode(SettingsForCharacterPreview.CustomAnimationCode customAnimation)
		{
			this.CustomAnimation = customAnimation;
			return this;
		}

		// Token: 0x040076DC RID: 30428
		public Vector2 Offset;

		// Token: 0x040076DD RID: 30429
		public SettingsForCharacterPreview.SelectionBasedSettings Selected;

		// Token: 0x040076DE RID: 30430
		public SettingsForCharacterPreview.SelectionBasedSettings NotSelected;

		// Token: 0x040076DF RID: 30431
		public int SpriteDirection = 1;

		// Token: 0x040076E0 RID: 30432
		public SettingsForCharacterPreview.CustomAnimationCode CustomAnimation;

		// Token: 0x02000AA2 RID: 2722
		// (Invoke) Token: 0x06004FB8 RID: 20408
		public delegate void CustomAnimationCode(Projectile proj, bool walking);

		// Token: 0x02000AA3 RID: 2723
		public struct SelectionBasedSettings
		{
			// Token: 0x06004FBB RID: 20411 RVA: 0x006D6BDC File Offset: 0x006D4DDC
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

			// Token: 0x040076E1 RID: 30433
			public int StartFrame;

			// Token: 0x040076E2 RID: 30434
			public int FrameCount;

			// Token: 0x040076E3 RID: 30435
			public int DelayPerFrame;

			// Token: 0x040076E4 RID: 30436
			public bool BounceLoop;
		}
	}
}
