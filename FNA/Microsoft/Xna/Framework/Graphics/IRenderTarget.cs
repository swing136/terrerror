using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200009F RID: 159
	internal interface IRenderTarget
	{
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060013A0 RID: 5024
		int Width { get; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060013A1 RID: 5025
		int Height { get; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060013A2 RID: 5026
		int LevelCount { get; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060013A3 RID: 5027
		RenderTargetUsage RenderTargetUsage { get; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060013A4 RID: 5028
		DepthFormat DepthStencilFormat { get; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060013A5 RID: 5029
		IntPtr DepthStencilBuffer { get; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060013A6 RID: 5030
		IntPtr ColorBuffer { get; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060013A7 RID: 5031
		int MultiSampleCount { get; }
	}
}
