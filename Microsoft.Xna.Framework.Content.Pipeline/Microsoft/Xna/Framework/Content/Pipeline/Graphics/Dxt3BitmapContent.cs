using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000DF RID: 223
	public class Dxt3BitmapContent : DxtBitmapContent
	{
		// Token: 0x0600053C RID: 1340 RVA: 0x0001B198 File Offset: 0x0001A598
		private Dxt3BitmapContent() : base(16)
		{
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001B1B0 File Offset: 0x0001A5B0
		public Dxt3BitmapContent(int width, int height) : base(16, width, height)
		{
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001B1C8 File Offset: 0x0001A5C8
		public override bool TryGetFormat(out SurfaceFormat format)
		{
			format = SurfaceFormat.Dxt3;
			return true;
		}

		// Token: 0x040002B6 RID: 694
		private const int BlockSize = 16;

		// Token: 0x040002B7 RID: 695
		private const SurfaceFormat GpuFormat = SurfaceFormat.Dxt3;
	}
}
