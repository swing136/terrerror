using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.CameraModifiers
{
	// Token: 0x020004C6 RID: 1222
	public class FixedMovePerFrameCameraModifier : ICameraModifier
	{
		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06002E28 RID: 11816 RVA: 0x005AF208 File Offset: 0x005AD408
		// (set) Token: 0x06002E29 RID: 11817 RVA: 0x005AF210 File Offset: 0x005AD410
		public string UniqueIdentity { get; private set; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06002E2A RID: 11818 RVA: 0x005AF219 File Offset: 0x005AD419
		// (set) Token: 0x06002E2B RID: 11819 RVA: 0x005AF221 File Offset: 0x005AD421
		public bool Finished { get; private set; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x005AF22A File Offset: 0x005AD42A
		// (set) Token: 0x06002E2D RID: 11821 RVA: 0x005AF232 File Offset: 0x005AD432
		public bool IsAScreenShake { get; set; }

		// Token: 0x06002E2E RID: 11822 RVA: 0x005AF23B File Offset: 0x005AD43B
		public FixedMovePerFrameCameraModifier(Vector2 startPosition, Vector2 offset, float movePerFrameX, float movePerFrameY, string uniqueIdentity = null)
		{
			this._startPosition = startPosition;
			this._offset = offset;
			this._movePerFrameX = movePerFrameX;
			this._movePerFrameY = movePerFrameY;
			this.UniqueIdentity = uniqueIdentity;
			this.IsAScreenShake = true;
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x005AF270 File Offset: 0x005AD470
		public void Update(ref CameraInfo cameraInfo)
		{
			cameraInfo.CameraPosition += this._offset;
			if (this._offset.X > 0f)
			{
				this._offset.X = Math.Max(0f, this._offset.X - this._movePerFrameX);
			}
			if (this._offset.X < 0f)
			{
				this._offset.X = Math.Min(0f, this._offset.X + this._movePerFrameX);
			}
			if (this._offset.Y > 0f)
			{
				this._offset.Y = Math.Max(0f, this._offset.Y - this._movePerFrameY);
			}
			if (this._offset.Y < 0f)
			{
				this._offset.Y = Math.Min(0f, this._offset.Y + this._movePerFrameY);
			}
			if (this._offset == Vector2.Zero)
			{
				this.Finished = true;
			}
		}

		// Token: 0x04005EDF RID: 24287
		private Vector2 _startPosition;

		// Token: 0x04005EE0 RID: 24288
		private Vector2 _offset;

		// Token: 0x04005EE1 RID: 24289
		private float _movePerFrameX;

		// Token: 0x04005EE2 RID: 24290
		private float _movePerFrameY;
	}
}
