using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000C4 RID: 196
	public class RasterizerState : GraphicsResource
	{
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x00032BD9 File Offset: 0x00030DD9
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x00032BE6 File Offset: 0x00030DE6
		public CullMode CullMode
		{
			get
			{
				return this.state.cullMode;
			}
			set
			{
				this.state.cullMode = value;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x00032BF4 File Offset: 0x00030DF4
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x00032C01 File Offset: 0x00030E01
		public float DepthBias
		{
			get
			{
				return this.state.depthBias;
			}
			set
			{
				this.state.depthBias = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x00032C0F File Offset: 0x00030E0F
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x00032C1C File Offset: 0x00030E1C
		public FillMode FillMode
		{
			get
			{
				return this.state.fillMode;
			}
			set
			{
				this.state.fillMode = value;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x00032C2A File Offset: 0x00030E2A
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x00032C3A File Offset: 0x00030E3A
		public bool MultiSampleAntiAlias
		{
			get
			{
				return this.state.multiSampleAntiAlias == 1;
			}
			set
			{
				this.state.multiSampleAntiAlias = ((value > false) ? 1 : 0);
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x00032C4C File Offset: 0x00030E4C
		// (set) Token: 0x060014D5 RID: 5333 RVA: 0x00032C5C File Offset: 0x00030E5C
		public bool ScissorTestEnable
		{
			get
			{
				return this.state.scissorTestEnable == 1;
			}
			set
			{
				this.state.scissorTestEnable = ((value > false) ? 1 : 0);
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x00032C6E File Offset: 0x00030E6E
		// (set) Token: 0x060014D7 RID: 5335 RVA: 0x00032C7B File Offset: 0x00030E7B
		public float SlopeScaleDepthBias
		{
			get
			{
				return this.state.slopeScaleDepthBias;
			}
			set
			{
				this.state.slopeScaleDepthBias = value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x00032C89 File Offset: 0x00030E89
		protected internal override bool IsHarmlessToLeakInstance
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x00032C8C File Offset: 0x00030E8C
		public RasterizerState()
		{
			this.CullMode = CullMode.CullCounterClockwiseFace;
			this.FillMode = FillMode.Solid;
			this.DepthBias = 0f;
			this.MultiSampleAntiAlias = true;
			this.ScissorTestEnable = false;
			this.SlopeScaleDepthBias = 0f;
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x00032CC6 File Offset: 0x00030EC6
		private RasterizerState(string name, CullMode cullMode) : this()
		{
			this.Name = name;
			this.CullMode = cullMode;
		}

		// Token: 0x040009FA RID: 2554
		public static readonly RasterizerState CullClockwise = new RasterizerState("RasterizerState.CullClockwise", CullMode.CullClockwiseFace);

		// Token: 0x040009FB RID: 2555
		public static readonly RasterizerState CullCounterClockwise = new RasterizerState("RasterizerState.CullCounterClockwise", CullMode.CullCounterClockwiseFace);

		// Token: 0x040009FC RID: 2556
		public static readonly RasterizerState CullNone = new RasterizerState("RasterizerState.CullNone", CullMode.None);

		// Token: 0x040009FD RID: 2557
		internal FNA3D.FNA3D_RasterizerState state;
	}
}
