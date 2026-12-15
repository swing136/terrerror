using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200008E RID: 142
	public interface IEffectMatrices
	{
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060011D3 RID: 4563
		// (set) Token: 0x060011D4 RID: 4564
		Matrix Projection { get; set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060011D5 RID: 4565
		// (set) Token: 0x060011D6 RID: 4566
		Matrix View { get; set; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060011D7 RID: 4567
		// (set) Token: 0x060011D8 RID: 4568
		Matrix World { get; set; }
	}
}
