using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000A72 RID: 2674
	public class DroneCameraTracker
	{
		// Token: 0x06004EEB RID: 20203 RVA: 0x006D2A53 File Offset: 0x006D0C53
		public void Track(Projectile proj)
		{
			this._trackedProjectile = proj;
			this._lastTrackedType = proj.type;
		}

		// Token: 0x06004EEC RID: 20204 RVA: 0x006D2A68 File Offset: 0x006D0C68
		public void WorldClear()
		{
			this._lastTrackedType = 0;
			this._trackedProjectile = null;
		}

		// Token: 0x06004EED RID: 20205 RVA: 0x006D2A78 File Offset: 0x006D0C78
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

		// Token: 0x0400765E RID: 30302
		private Projectile _trackedProjectile;

		// Token: 0x0400765F RID: 30303
		private int _lastTrackedType;
	}
}
