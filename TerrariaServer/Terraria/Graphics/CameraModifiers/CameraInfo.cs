using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.CameraModifiers
{
	// Token: 0x020004B5 RID: 1205
	public struct CameraInfo
	{
		// Token: 0x06002CB7 RID: 11447 RVA: 0x005A2843 File Offset: 0x005A0A43
		public CameraInfo(Vector2 position)
		{
			this.OriginalCameraPosition = position;
			this.OriginalCameraCenter = position + Main.ScreenSize.ToVector2() / 2f;
			this.CameraPosition = this.OriginalCameraPosition;
		}

		// Token: 0x04005DDB RID: 24027
		public Vector2 CameraPosition;

		// Token: 0x04005DDC RID: 24028
		public Vector2 OriginalCameraCenter;

		// Token: 0x04005DDD RID: 24029
		public Vector2 OriginalCameraPosition;
	}
}
