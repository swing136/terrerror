using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000C2 RID: 194
	public class DepthStencilState : GraphicsResource
	{
		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060014A8 RID: 5288 RVA: 0x0003292D File Offset: 0x00030B2D
		// (set) Token: 0x060014A9 RID: 5289 RVA: 0x0003293D File Offset: 0x00030B3D
		public bool DepthBufferEnable
		{
			get
			{
				return this.state.depthBufferEnable == 1;
			}
			set
			{
				this.state.depthBufferEnable = ((value > false) ? 1 : 0);
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060014AA RID: 5290 RVA: 0x0003294F File Offset: 0x00030B4F
		// (set) Token: 0x060014AB RID: 5291 RVA: 0x0003295F File Offset: 0x00030B5F
		public bool DepthBufferWriteEnable
		{
			get
			{
				return this.state.depthBufferWriteEnable == 1;
			}
			set
			{
				this.state.depthBufferWriteEnable = ((value > false) ? 1 : 0);
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060014AC RID: 5292 RVA: 0x00032971 File Offset: 0x00030B71
		// (set) Token: 0x060014AD RID: 5293 RVA: 0x0003297E File Offset: 0x00030B7E
		public StencilOperation CounterClockwiseStencilDepthBufferFail
		{
			get
			{
				return this.state.ccwStencilDepthBufferFail;
			}
			set
			{
				this.state.ccwStencilDepthBufferFail = value;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x0003298C File Offset: 0x00030B8C
		// (set) Token: 0x060014AF RID: 5295 RVA: 0x00032999 File Offset: 0x00030B99
		public StencilOperation CounterClockwiseStencilFail
		{
			get
			{
				return this.state.ccwStencilFail;
			}
			set
			{
				this.state.ccwStencilFail = value;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x000329A7 File Offset: 0x00030BA7
		// (set) Token: 0x060014B1 RID: 5297 RVA: 0x000329B4 File Offset: 0x00030BB4
		public CompareFunction CounterClockwiseStencilFunction
		{
			get
			{
				return this.state.ccwStencilFunction;
			}
			set
			{
				this.state.ccwStencilFunction = value;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x000329C2 File Offset: 0x00030BC2
		// (set) Token: 0x060014B3 RID: 5299 RVA: 0x000329CF File Offset: 0x00030BCF
		public StencilOperation CounterClockwiseStencilPass
		{
			get
			{
				return this.state.ccwStencilPass;
			}
			set
			{
				this.state.ccwStencilPass = value;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x000329DD File Offset: 0x00030BDD
		// (set) Token: 0x060014B5 RID: 5301 RVA: 0x000329EA File Offset: 0x00030BEA
		public CompareFunction DepthBufferFunction
		{
			get
			{
				return this.state.depthBufferFunction;
			}
			set
			{
				this.state.depthBufferFunction = value;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x000329F8 File Offset: 0x00030BF8
		// (set) Token: 0x060014B7 RID: 5303 RVA: 0x00032A05 File Offset: 0x00030C05
		public int ReferenceStencil
		{
			get
			{
				return this.state.referenceStencil;
			}
			set
			{
				this.state.referenceStencil = value;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x00032A13 File Offset: 0x00030C13
		// (set) Token: 0x060014B9 RID: 5305 RVA: 0x00032A20 File Offset: 0x00030C20
		public StencilOperation StencilDepthBufferFail
		{
			get
			{
				return this.state.stencilDepthBufferFail;
			}
			set
			{
				this.state.stencilDepthBufferFail = value;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x00032A2E File Offset: 0x00030C2E
		// (set) Token: 0x060014BB RID: 5307 RVA: 0x00032A3E File Offset: 0x00030C3E
		public bool StencilEnable
		{
			get
			{
				return this.state.stencilEnable == 1;
			}
			set
			{
				this.state.stencilEnable = ((value > false) ? 1 : 0);
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x00032A50 File Offset: 0x00030C50
		// (set) Token: 0x060014BD RID: 5309 RVA: 0x00032A5D File Offset: 0x00030C5D
		public StencilOperation StencilFail
		{
			get
			{
				return this.state.stencilFail;
			}
			set
			{
				this.state.stencilFail = value;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x00032A6B File Offset: 0x00030C6B
		// (set) Token: 0x060014BF RID: 5311 RVA: 0x00032A78 File Offset: 0x00030C78
		public CompareFunction StencilFunction
		{
			get
			{
				return this.state.stencilFunction;
			}
			set
			{
				this.state.stencilFunction = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x00032A86 File Offset: 0x00030C86
		// (set) Token: 0x060014C1 RID: 5313 RVA: 0x00032A93 File Offset: 0x00030C93
		public int StencilMask
		{
			get
			{
				return this.state.stencilMask;
			}
			set
			{
				this.state.stencilMask = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x00032AA1 File Offset: 0x00030CA1
		// (set) Token: 0x060014C3 RID: 5315 RVA: 0x00032AAE File Offset: 0x00030CAE
		public StencilOperation StencilPass
		{
			get
			{
				return this.state.stencilPass;
			}
			set
			{
				this.state.stencilPass = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x00032ABC File Offset: 0x00030CBC
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x00032AC9 File Offset: 0x00030CC9
		public int StencilWriteMask
		{
			get
			{
				return this.state.stencilWriteMask;
			}
			set
			{
				this.state.stencilWriteMask = value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x00032AD7 File Offset: 0x00030CD7
		// (set) Token: 0x060014C7 RID: 5319 RVA: 0x00032AE7 File Offset: 0x00030CE7
		public bool TwoSidedStencilMode
		{
			get
			{
				return this.state.twoSidedStencilMode == 1;
			}
			set
			{
				this.state.twoSidedStencilMode = ((value > false) ? 1 : 0);
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x00032AF9 File Offset: 0x00030CF9
		protected internal override bool IsHarmlessToLeakInstance
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x00032AFC File Offset: 0x00030CFC
		public DepthStencilState()
		{
			this.DepthBufferEnable = true;
			this.DepthBufferWriteEnable = true;
			this.DepthBufferFunction = CompareFunction.LessEqual;
			this.StencilEnable = false;
			this.StencilFunction = CompareFunction.Always;
			this.StencilPass = StencilOperation.Keep;
			this.StencilFail = StencilOperation.Keep;
			this.StencilDepthBufferFail = StencilOperation.Keep;
			this.TwoSidedStencilMode = false;
			this.CounterClockwiseStencilFunction = CompareFunction.Always;
			this.CounterClockwiseStencilFail = StencilOperation.Keep;
			this.CounterClockwiseStencilPass = StencilOperation.Keep;
			this.CounterClockwiseStencilDepthBufferFail = StencilOperation.Keep;
			this.StencilMask = int.MaxValue;
			this.StencilWriteMask = int.MaxValue;
			this.ReferenceStencil = 0;
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x00032B87 File Offset: 0x00030D87
		private DepthStencilState(string name, bool depthBufferEnable, bool depthBufferWriteEnable) : this()
		{
			this.Name = name;
			this.DepthBufferEnable = depthBufferEnable;
			this.DepthBufferWriteEnable = depthBufferWriteEnable;
		}

		// Token: 0x040009F3 RID: 2547
		public static readonly DepthStencilState Default = new DepthStencilState("DepthStencilState.Default", true, true);

		// Token: 0x040009F4 RID: 2548
		public static readonly DepthStencilState DepthRead = new DepthStencilState("DepthStencilState.DepthRead", true, false);

		// Token: 0x040009F5 RID: 2549
		public static readonly DepthStencilState None = new DepthStencilState("DepthStencilState.None", false, false);

		// Token: 0x040009F6 RID: 2550
		internal FNA3D.FNA3D_DepthStencilState state;
	}
}
