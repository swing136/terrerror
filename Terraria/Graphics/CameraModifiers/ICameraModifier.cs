using System;

namespace Terraria.Graphics.CameraModifiers
{
	// Token: 0x020004C8 RID: 1224
	public interface ICameraModifier
	{
		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06002E35 RID: 11829
		string UniqueIdentity { get; }

		// Token: 0x06002E36 RID: 11830
		void Update(ref CameraInfo cameraPosition);

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06002E37 RID: 11831
		bool IsAScreenShake { get; }

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06002E38 RID: 11832
		bool Finished { get; }
	}
}
