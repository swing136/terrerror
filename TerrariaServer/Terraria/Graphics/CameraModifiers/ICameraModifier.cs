using System;

namespace Terraria.Graphics.CameraModifiers
{
	// Token: 0x020004B4 RID: 1204
	public interface ICameraModifier
	{
		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06002CB3 RID: 11443
		string UniqueIdentity { get; }

		// Token: 0x06002CB4 RID: 11444
		void Update(ref CameraInfo cameraPosition);

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06002CB5 RID: 11445
		bool IsAScreenShake { get; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06002CB6 RID: 11446
		bool Finished { get; }
	}
}
