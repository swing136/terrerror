using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000DE RID: 222
	public class Dxt1BitmapContent : DxtBitmapContent
	{
		// Token: 0x06000539 RID: 1337 RVA: 0x0001B158 File Offset: 0x0001A558
		private Dxt1BitmapContent() : base(8)
		{
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001B16C File Offset: 0x0001A56C
		public Dxt1BitmapContent(int width, int height) : base(8, width, height)
		{
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001B184 File Offset: 0x0001A584
		public override bool TryGetFormat(out SurfaceFormat format)
		{
			format = SurfaceFormat.Dxt1;
			return true;
		}

		// Token: 0x040002B4 RID: 692
		private const int BlockSize = 8;

		// Token: 0x040002B5 RID: 693
		private const SurfaceFormat GpuFormat = SurfaceFormat.Dxt1;
	}
}
