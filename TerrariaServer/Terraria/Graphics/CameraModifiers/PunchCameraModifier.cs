using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.CameraModifiers
{
	// Token: 0x020004B7 RID: 1207
	public class PunchCameraModifier : ICameraModifier
	{
		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06002CC0 RID: 11456 RVA: 0x005A2A06 File Offset: 0x005A0C06
		// (set) Token: 0x06002CC1 RID: 11457 RVA: 0x005A2A0E File Offset: 0x005A0C0E
		public string UniqueIdentity { get; private set; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06002CC2 RID: 11458 RVA: 0x005A2A17 File Offset: 0x005A0C17
		// (set) Token: 0x06002CC3 RID: 11459 RVA: 0x005A2A1F File Offset: 0x005A0C1F
		public bool Finished { get; private set; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06002CC4 RID: 11460 RVA: 0x005A2A28 File Offset: 0x005A0C28
		// (set) Token: 0x06002CC5 RID: 11461 RVA: 0x005A2A30 File Offset: 0x005A0C30
		public bool IsAScreenShake { get; set; }

		// Token: 0x06002CC6 RID: 11462 RVA: 0x005A2A3C File Offset: 0x005A0C3C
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

		// Token: 0x06002CC7 RID: 11463 RVA: 0x005A2A8C File Offset: 0x005A0C8C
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

		// Token: 0x04005DE5 RID: 24037
		private int _framesToLast;

		// Token: 0x04005DE6 RID: 24038
		private Vector2 _startPosition;

		// Token: 0x04005DE7 RID: 24039
		private Vector2 _direction;

		// Token: 0x04005DE8 RID: 24040
		private float _distanceFalloff;

		// Token: 0x04005DE9 RID: 24041
		private float _strength;

		// Token: 0x04005DEA RID: 24042
		private float _vibrationCyclesPerSecond;

		// Token: 0x04005DEB RID: 24043
		private int _framesLasted;
	}
}
