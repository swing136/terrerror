using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.CameraModifiers
{
	// Token: 0x020004C9 RID: 1225
	public struct CameraInfo
	{
		// Token: 0x06002E39 RID: 11833 RVA: 0x005AF4C3 File Offset: 0x005AD6C3
		public CameraInfo(Vector2 position)
		{
			this.OriginalCameraPosition = position;
			this.OriginalCameraCenter = position + Main.ScreenSize.ToVector2() / 2f;
			this.CameraPosition = this.OriginalCameraPosition;
		}

		// Token: 0x04005EE7 RID: 24295
		public Vector2 CameraPosition;

		// Token: 0x04005EE8 RID: 24296
		public Vector2 OriginalCameraCenter;

		// Token: 0x04005EE9 RID: 24297
		public Vector2 OriginalCameraPosition;
	}
}
