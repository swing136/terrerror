using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.CameraModifiers
{
	// Token: 0x020004CA RID: 1226
	public class PunchCameraModifier : ICameraModifier
	{
		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06002E3A RID: 11834 RVA: 0x005AF4F8 File Offset: 0x005AD6F8
		// (set) Token: 0x06002E3B RID: 11835 RVA: 0x005AF500 File Offset: 0x005AD700
		public string UniqueIdentity { get; private set; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06002E3C RID: 11836 RVA: 0x005AF509 File Offset: 0x005AD709
		// (set) Token: 0x06002E3D RID: 11837 RVA: 0x005AF511 File Offset: 0x005AD711
		public bool Finished { get; private set; }

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06002E3E RID: 11838 RVA: 0x005AF51A File Offset: 0x005AD71A
		// (set) Token: 0x06002E3F RID: 11839 RVA: 0x005AF522 File Offset: 0x005AD722
		public bool IsAScreenShake { get; set; }

		// Token: 0x06002E40 RID: 11840 RVA: 0x005AF52C File Offset: 0x005AD72C
		public PunchCameraModifier(Vector2 startPosition, Vector2 direction, float strength, float vibrationCyclesPerSecond, int frames, float distanceFalloff = -1f, string uniqueIdentity = null)
		{
			this._startPosition = startPosition;
			this._direction = direction;
			this._strength = strength;
			this._vibrationCyclesPerSecond = vibrationCyclesPerSecond;
			this._framesToLast = frames;
			this._distanceFalloff = distanceFalloff;
			this.UniqueIdentity = uniqueIdentity;
			this.IsAScreenShake = true;
		}

		// Token: 0x06002E41 RID: 11841 RVA: 0x005AF57C File Offset: 0x005AD77C
		public void Update(ref CameraInfo cameraInfo)
		{
			float scaleFactor = (float)Math.Cos((double)((float)this._framesLasted / 60f * this._vibrationCyclesPerSecond * 6.2831855f));
			float scaleFactor2 = Utils.Remap((float)this._framesLasted, 0f, (float)this._framesToLast, 1f, 0f, true);
			float scaleFactor3 = Utils.Remap(Vector2.Distance(this._startPosition, cameraInfo.OriginalCameraCenter), 0f, this._distanceFalloff, 1f, 0f, true);
			if (this._distanceFalloff == -1f)
			{
				scaleFactor3 = 1f;
			}
			cameraInfo.CameraPosition += this._direction * scaleFactor * this._strength * scaleFactor2 * scaleFactor3;
			this._framesLasted++;
			if (this._framesLasted >= this._framesToLast)
			{
				this.Finished = true;
			}
		}

		// Token: 0x04005EEA RID: 24298
		private int _framesToLast;

		// Token: 0x04005EEB RID: 24299
		private Vector2 _startPosition;

		// Token: 0x04005EEC RID: 24300
		private Vector2 _direction;

		// Token: 0x04005EED RID: 24301
		private float _distanceFalloff;

		// Token: 0x04005EEE RID: 24302
		private float _strength;

		// Token: 0x04005EEF RID: 24303
		private float _vibrationCyclesPerSecond;

		// Token: 0x04005EF0 RID: 24304
		private int _framesLasted;
	}
}
