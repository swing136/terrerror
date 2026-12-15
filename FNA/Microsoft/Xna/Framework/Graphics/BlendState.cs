using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000BF RID: 191
	public class BlendState : GraphicsResource
	{
		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600148C RID: 5260 RVA: 0x000326F1 File Offset: 0x000308F1
		// (set) Token: 0x0600148D RID: 5261 RVA: 0x000326FE File Offset: 0x000308FE
		public BlendFunction AlphaBlendFunction
		{
			get
			{
				return this.state.alphaBlendFunction;
			}
			set
			{
				this.state.alphaBlendFunction = value;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x0600148E RID: 5262 RVA: 0x0003270C File Offset: 0x0003090C
		// (set) Token: 0x0600148F RID: 5263 RVA: 0x00032719 File Offset: 0x00030919
		public Blend AlphaDestinationBlend
		{
			get
			{
				return this.state.alphaDestinationBlend;
			}
			set
			{
				this.state.alphaDestinationBlend = value;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06001490 RID: 5264 RVA: 0x00032727 File Offset: 0x00030927
		// (set) Token: 0x06001491 RID: 5265 RVA: 0x00032734 File Offset: 0x00030934
		public Blend AlphaSourceBlend
		{
			get
			{
				return this.state.alphaSourceBlend;
			}
			set
			{
				this.state.alphaSourceBlend = value;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x00032742 File Offset: 0x00030942
		// (set) Token: 0x06001493 RID: 5267 RVA: 0x0003274F File Offset: 0x0003094F
		public BlendFunction ColorBlendFunction
		{
			get
			{
				return this.state.colorBlendFunction;
			}
			set
			{
				this.state.colorBlendFunction = value;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x0003275D File Offset: 0x0003095D
		// (set) Token: 0x06001495 RID: 5269 RVA: 0x0003276A File Offset: 0x0003096A
		public Blend ColorDestinationBlend
		{
			get
			{
				return this.state.colorDestinationBlend;
			}
			set
			{
				this.state.colorDestinationBlend = value;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06001496 RID: 5270 RVA: 0x00032778 File Offset: 0x00030978
		// (set) Token: 0x06001497 RID: 5271 RVA: 0x00032785 File Offset: 0x00030985
		public Blend ColorSourceBlend
		{
			get
			{
				return this.state.colorSourceBlend;
			}
			set
			{
				this.state.colorSourceBlend = value;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x00032793 File Offset: 0x00030993
		// (set) Token: 0x06001499 RID: 5273 RVA: 0x000327A0 File Offset: 0x000309A0
		public ColorWriteChannels ColorWriteChannels
		{
			get
			{
				return this.state.colorWriteEnable;
			}
			set
			{
				this.state.colorWriteEnable = value;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x000327AE File Offset: 0x000309AE
		// (set) Token: 0x0600149B RID: 5275 RVA: 0x000327BB File Offset: 0x000309BB
		public ColorWriteChannels ColorWriteChannels1
		{
			get
			{
				return this.state.colorWriteEnable1;
			}
			set
			{
				this.state.colorWriteEnable1 = value;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x000327C9 File Offset: 0x000309C9
		// (set) Token: 0x0600149D RID: 5277 RVA: 0x000327D6 File Offset: 0x000309D6
		public ColorWriteChannels ColorWriteChannels2
		{
			get
			{
				return this.state.colorWriteEnable2;
			}
			set
			{
				this.state.colorWriteEnable2 = value;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600149E RID: 5278 RVA: 0x000327E4 File Offset: 0x000309E4
		// (set) Token: 0x0600149F RID: 5279 RVA: 0x000327F1 File Offset: 0x000309F1
		public ColorWriteChannels ColorWriteChannels3
		{
			get
			{
				return this.state.colorWriteEnable3;
			}
			set
			{
				this.state.colorWriteEnable3 = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x000327FF File Offset: 0x000309FF
		// (set) Token: 0x060014A1 RID: 5281 RVA: 0x0003280C File Offset: 0x00030A0C
		public Color BlendFactor
		{
			get
			{
				return this.state.blendFactor;
			}
			set
			{
				this.state.blendFactor = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060014A2 RID: 5282 RVA: 0x0003281A File Offset: 0x00030A1A
		// (set) Token: 0x060014A3 RID: 5283 RVA: 0x00032827 File Offset: 0x00030A27
		public int MultiSampleMask
		{
			get
			{
				return this.state.multiSampleMask;
			}
			set
			{
				this.state.multiSampleMask = value;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060014A4 RID: 5284 RVA: 0x00032835 File Offset: 0x00030A35
		protected internal override bool IsHarmlessToLeakInstance
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x00032838 File Offset: 0x00030A38
		public BlendState()
		{
			this.AlphaBlendFunction = BlendFunction.Add;
			this.AlphaDestinationBlend = Blend.Zero;
			this.AlphaSourceBlend = Blend.One;
			this.ColorBlendFunction = BlendFunction.Add;
			this.ColorDestinationBlend = Blend.Zero;
			this.ColorSourceBlend = Blend.One;
			this.ColorWriteChannels = ColorWriteChannels.All;
			this.ColorWriteChannels1 = ColorWriteChannels.All;
			this.ColorWriteChannels2 = ColorWriteChannels.All;
			this.ColorWriteChannels3 = ColorWriteChannels.All;
			this.BlendFactor = Color.White;
			this.MultiSampleMask = -1;
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x000328A7 File Offset: 0x00030AA7
		private BlendState(string name, Blend colorSourceBlend, Blend alphaSourceBlend, Blend colorDestBlend, Blend alphaDestBlend) : this()
		{
			this.Name = name;
			this.ColorSourceBlend = colorSourceBlend;
			this.AlphaSourceBlend = alphaSourceBlend;
			this.ColorDestinationBlend = colorDestBlend;
			this.AlphaDestinationBlend = alphaDestBlend;
		}

		// Token: 0x040009E1 RID: 2529
		public static readonly BlendState Additive = new BlendState("BlendState.Additive", Blend.SourceAlpha, Blend.SourceAlpha, Blend.One, Blend.One);

		// Token: 0x040009E2 RID: 2530
		public static readonly BlendState AlphaBlend = new BlendState("BlendState.AlphaBlend", Blend.One, Blend.One, Blend.InverseSourceAlpha, Blend.InverseSourceAlpha);

		// Token: 0x040009E3 RID: 2531
		public static readonly BlendState NonPremultiplied = new BlendState("BlendState.NonPremultiplied", Blend.SourceAlpha, Blend.SourceAlpha, Blend.InverseSourceAlpha, Blend.InverseSourceAlpha);

		// Token: 0x040009E4 RID: 2532
		public static readonly BlendState Opaque = new BlendState("BlendState.Opaque", Blend.One, Blend.One, Blend.Zero, Blend.Zero);

		// Token: 0x040009E5 RID: 2533
		internal FNA3D.FNA3D_BlendState state;
	}
}
