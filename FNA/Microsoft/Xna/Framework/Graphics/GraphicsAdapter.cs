using System;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000099 RID: 153
	public sealed class GraphicsAdapter
	{
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x0002C47D File Offset: 0x0002A67D
		public DisplayMode CurrentDisplayMode
		{
			get
			{
				return FNAPlatform.GetCurrentDisplayMode(GraphicsAdapter.Adapters.IndexOf(this));
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x0600130F RID: 4879 RVA: 0x0002C494 File Offset: 0x0002A694
		// (set) Token: 0x06001310 RID: 4880 RVA: 0x0002C49C File Offset: 0x0002A69C
		public DisplayModeCollection SupportedDisplayModes { get; private set; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06001311 RID: 4881 RVA: 0x0002C4A5 File Offset: 0x0002A6A5
		// (set) Token: 0x06001312 RID: 4882 RVA: 0x0002C4AD File Offset: 0x0002A6AD
		public string Description { get; private set; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06001313 RID: 4883 RVA: 0x0002C4B6 File Offset: 0x0002A6B6
		public int DeviceId
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x0002C4BD File Offset: 0x0002A6BD
		// (set) Token: 0x06001315 RID: 4885 RVA: 0x0002C4C5 File Offset: 0x0002A6C5
		public string DeviceName { get; private set; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x0002C4CE File Offset: 0x0002A6CE
		public bool IsDefaultAdapter
		{
			get
			{
				return this == GraphicsAdapter.DefaultAdapter;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06001317 RID: 4887 RVA: 0x0002C4D8 File Offset: 0x0002A6D8
		public bool IsWideScreen
		{
			get
			{
				return this.CurrentDisplayMode.AspectRatio > 1.3333334f;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x0002C4EC File Offset: 0x0002A6EC
		public IntPtr MonitorHandle
		{
			get
			{
				return FNAPlatform.GetMonitorHandle(GraphicsAdapter.Adapters.IndexOf(this));
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06001319 RID: 4889 RVA: 0x0002C503 File Offset: 0x0002A703
		public int Revision
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600131A RID: 4890 RVA: 0x0002C50A File Offset: 0x0002A70A
		public int SubSystemId
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x0002C511 File Offset: 0x0002A711
		// (set) Token: 0x0600131C RID: 4892 RVA: 0x0002C519 File Offset: 0x0002A719
		public bool UseNullDevice { get; set; }

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x0002C522 File Offset: 0x0002A722
		// (set) Token: 0x0600131E RID: 4894 RVA: 0x0002C52A File Offset: 0x0002A72A
		public bool UseReferenceDevice { get; set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x0002C533 File Offset: 0x0002A733
		public int VendorId
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x0002C53A File Offset: 0x0002A73A
		public static GraphicsAdapter DefaultAdapter
		{
			get
			{
				return GraphicsAdapter.Adapters[0];
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x0002C547 File Offset: 0x0002A747
		public static ReadOnlyCollection<GraphicsAdapter> Adapters
		{
			get
			{
				if (GraphicsAdapter.adapters == null)
				{
					GraphicsAdapter.AdaptersChanged();
				}
				return GraphicsAdapter.adapters;
			}
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0002C55A File Offset: 0x0002A75A
		internal GraphicsAdapter(DisplayModeCollection modes, string name, string description)
		{
			this.SupportedDisplayModes = modes;
			this.DeviceName = name;
			this.Description = description;
			this.UseNullDevice = false;
			this.UseReferenceDevice = false;
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x0002C585 File Offset: 0x0002A785
		public bool IsProfileSupported(GraphicsProfile graphicsProfile)
		{
			return true;
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0002C588 File Offset: 0x0002A788
		public bool QueryRenderTargetFormat(GraphicsProfile graphicsProfile, SurfaceFormat format, DepthFormat depthFormat, int multiSampleCount, out SurfaceFormat selectedFormat, out DepthFormat selectedDepthFormat, out int selectedMultiSampleCount)
		{
			if (format != SurfaceFormat.Color && format != SurfaceFormat.Rgba1010102 && format != SurfaceFormat.Rg32 && format != SurfaceFormat.Rgba64 && format != SurfaceFormat.Single && format != SurfaceFormat.Vector2 && format != SurfaceFormat.Vector4 && format != SurfaceFormat.HalfSingle && format != SurfaceFormat.HalfVector2 && format != SurfaceFormat.HalfVector4 && format != SurfaceFormat.HdrBlendable)
			{
				selectedFormat = SurfaceFormat.Color;
			}
			else
			{
				selectedFormat = format;
			}
			selectedDepthFormat = depthFormat;
			selectedMultiSampleCount = 0;
			return format == selectedFormat && depthFormat == selectedDepthFormat && multiSampleCount == selectedMultiSampleCount;
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x0002C5F1 File Offset: 0x0002A7F1
		public bool QueryBackBufferFormat(GraphicsProfile graphicsProfile, SurfaceFormat format, DepthFormat depthFormat, int multiSampleCount, out SurfaceFormat selectedFormat, out DepthFormat selectedDepthFormat, out int selectedMultiSampleCount)
		{
			selectedFormat = SurfaceFormat.Color;
			selectedDepthFormat = depthFormat;
			selectedMultiSampleCount = 0;
			return format == selectedFormat && depthFormat == selectedDepthFormat && multiSampleCount == selectedMultiSampleCount;
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x0002C614 File Offset: 0x0002A814
		internal static void AdaptersChanged()
		{
			GraphicsAdapter.adapters = new ReadOnlyCollection<GraphicsAdapter>(FNAPlatform.GetGraphicsAdapters());
		}

		// Token: 0x040008C0 RID: 2240
		private static ReadOnlyCollection<GraphicsAdapter> adapters;
	}
}
