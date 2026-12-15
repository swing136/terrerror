using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000E0 RID: 224
	public class Dxt5BitmapContent : DxtBitmapContent
	{
		// Token: 0x0600053F RID: 1343 RVA: 0x0001B1DC File Offset: 0x0001A5DC
		private Dxt5BitmapContent() : base(16)
		{
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001B1F4 File Offset: 0x0001A5F4
		public Dxt5BitmapContent(int width, int height) : base(16, width, height)
		{
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001B20C File Offset: 0x0001A60C
		public override bool TryGetFormat(out SurfaceFormat format)
		{
			format = SurfaceFormat.Dxt5;
			return true;
		}

		// Token: 0x040002B8 RID: 696
		private const int BlockSize = 16;

		// Token: 0x040002B9 RID: 697
		private const SurfaceFormat GpuFormat = SurfaceFormat.Dxt5;
	}
}
