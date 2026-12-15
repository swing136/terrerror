using System;
using System.Threading;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000A9 RID: 169
	public class OcclusionQuery : GraphicsResource
	{
		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x0002EBB3 File Offset: 0x0002CDB3
		public bool IsComplete
		{
			get
			{
				return FNA3D.FNA3D_QueryComplete(base.GraphicsDevice.GLDevice, this.query) == 1;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x0002EBCE File Offset: 0x0002CDCE
		public int PixelCount
		{
			get
			{
				return FNA3D.FNA3D_QueryPixelCount(base.GraphicsDevice.GLDevice, this.query);
			}
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x0002EBE6 File Offset: 0x0002CDE6
		public OcclusionQuery(GraphicsDevice graphicsDevice)
		{
			base.GraphicsDevice = graphicsDevice;
			this.query = FNA3D.FNA3D_CreateQuery(base.GraphicsDevice.GLDevice);
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x0002EC0C File Offset: 0x0002CE0C
		protected override void Dispose(bool disposing)
		{
			if (!base.IsDisposed)
			{
				IntPtr value = Interlocked.Exchange(ref this.query, IntPtr.Zero);
				if (value != IntPtr.Zero)
				{
					FNA3D.FNA3D_AddDisposeQuery(base.GraphicsDevice.GLDevice, value);
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x0002EC57 File Offset: 0x0002CE57
		public void Begin()
		{
			FNA3D.FNA3D_QueryBegin(base.GraphicsDevice.GLDevice, this.query);
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0002EC6F File Offset: 0x0002CE6F
		public void End()
		{
			FNA3D.FNA3D_QueryEnd(base.GraphicsDevice.GLDevice, this.query);
		}

		// Token: 0x04000919 RID: 2329
		private IntPtr query;
	}
}
