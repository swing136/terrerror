using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.CameraModifiers
{
	// Token: 0x020004B6 RID: 1206
	public class FixedMovePerFrameCameraModifier : ICameraModifier
	{
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06002CB8 RID: 11448 RVA: 0x005A2878 File Offset: 0x005A0A78
		// (set) Token: 0x06002CB9 RID: 11449 RVA: 0x005A2880 File Offset: 0x005A0A80
		public string UniqueIdentity { get; private set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06002CBA RID: 11450 RVA: 0x005A2889 File Offset: 0x005A0A89
		// (set) Token: 0x06002CBB RID: 11451 RVA: 0x005A2891 File Offset: 0x005A0A91
		public bool Finished { get; private set; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06002CBC RID: 11452 RVA: 0x005A289A File Offset: 0x005A0A9A
		// (set) Token: 0x06002CBD RID: 11453 RVA: 0x005A28A2 File Offset: 0x005A0AA2
		public bool IsAScreenShake { get; set; }

		// Token: 0x06002CBE RID: 11454 RVA: 0x005A28AB File Offset: 0x005A0AAB
		public FixedMovePerFrameCameraModifier(Vector2 startPosition, Vector2 offset, float movePerFrameX, float movePerFrameY, string uniqueIdentity = null)
		{
			this._startPosition = startPosition;
			this._offset = offset;
			this._movePerFrameX = movePerFrameX;
			this._movePerFrameY = movePerFrameY;
			this.UniqueIdentity = uniqueIdentity;
			this.IsAScreenShake = true;
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x005A28E0 File Offset: 0x005A0AE0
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

		// Token: 0x04005DDE RID: 24030
		private Vector2 _startPosition;

		// Token: 0x04005DDF RID: 24031
		private Vector2 _offset;

		// Token: 0x04005DE0 RID: 24032
		private float _movePerFrameX;

		// Token: 0x04005DE1 RID: 24033
		private float _movePerFrameY;
	}
}
