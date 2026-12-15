using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000078 RID: 120
	[Flags]
	internal enum EffectStateFlags : uint
	{
		// Token: 0x04000134 RID: 308
		None = 0U,
		// Token: 0x04000135 RID: 309
		Blend = 1U,
		// Token: 0x04000136 RID: 310
		DepthStencil = 2U,
		// Token: 0x04000137 RID: 311
		Rasterizer = 4U,
		// Token: 0x04000138 RID: 312
		Sampler0 = 8U,
		// Token: 0x04000139 RID: 313
		Sampler1 = 16U,
		// Token: 0x0400013A RID: 314
		Sampler2 = 32U,
		// Token: 0x0400013B RID: 315
		Sampler3 = 64U,
		// Token: 0x0400013C RID: 316
		Sampler4 = 128U,
		// Token: 0x0400013D RID: 317
		Sampler5 = 256U,
		// Token: 0x0400013E RID: 318
		Sampler6 = 512U,
		// Token: 0x0400013F RID: 319
		Sampler7 = 1024U,
		// Token: 0x04000140 RID: 320
		Sampler8 = 2048U,
		// Token: 0x04000141 RID: 321
		Sampler9 = 4096U,
		// Token: 0x04000142 RID: 322
		Sampler10 = 8192U,
		// Token: 0x04000143 RID: 323
		Sampler11 = 16384U,
		// Token: 0x04000144 RID: 324
		Sampler12 = 32768U,
		// Token: 0x04000145 RID: 325
		Sampler13 = 65536U,
		// Token: 0x04000146 RID: 326
		Sampler14 = 131072U,
		// Token: 0x04000147 RID: 327
		Sampler15 = 262144U,
		// Token: 0x04000148 RID: 328
		VertexSampler0 = 524288U,
		// Token: 0x04000149 RID: 329
		VertexSampler1 = 1048576U,
		// Token: 0x0400014A RID: 330
		VertexSampler2 = 2097152U,
		// Token: 0x0400014B RID: 331
		VertexSampler3 = 4194304U,
		// Token: 0x0400014C RID: 332
		AllSamplers = 524280U,
		// Token: 0x0400014D RID: 333
		AllVertexSamplers = 7864320U
	}
}
