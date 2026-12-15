using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000A80 RID: 2688
	public class DroneCameraTracker
	{
		// Token: 0x06004F4C RID: 20300 RVA: 0x006D59E4 File Offset: 0x006D3BE4
		public void Track(Projectile proj)
		{
			this._trackedProjectile = proj;
			this._lastTrackedType = proj.type;
		}

		// Token: 0x06004F4D RID: 20301 RVA: 0x006D59F9 File Offset: 0x006D3BF9
		public void WorldClear()
		{
			this._lastTrackedType = 0;
			this._trackedProjectile = null;
		}

		// Token: 0x06004F4E RID: 20302 RVA: 0x006D5A0C File Offset: 0x006D3C0C
		public bool TryTracking(out Vector2 cameraPosition)
		{
			cameraPosition = default(Vector2);
			if (this._trackedProjectile == null || !this._trackedProjectile.active || this._trackedProjectile.type != this._lastTrackedType || this._trackedProjectile.owner != Main.myPlayer || !Main.LocalPlayer.remoteVisionForDrone)
			{
				this._trackedProjectile = null;
				return false;
			}
			cameraPosition = this._trackedProjectile.Center;
			return true;
		}

		// Token: 0x04007694 RID: 30356
		private Projectile _trackedProjectile;

		// Token: 0x04007695 RID: 30357
		private int _lastTrackedType;
	}
}
