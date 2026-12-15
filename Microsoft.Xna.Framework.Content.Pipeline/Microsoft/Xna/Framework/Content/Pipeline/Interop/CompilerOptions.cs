using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000016 RID: 22
	[Flags]
	internal enum CompilerOptions
	{
		// Token: 0x0400007D RID: 125
		SkipValidation = 2,
		// Token: 0x0400007E RID: 126
		SkipOptimization = 4,
		// Token: 0x0400007F RID: 127
		PreferFlowControl = 1024,
		// Token: 0x04000080 RID: 128
		PartialPrecision = 32,
		// Token: 0x04000081 RID: 129
		PackMatrixRowMajor = 8,
		// Token: 0x04000082 RID: 130
		PackMatrixColumnMajor = 16,
		// Token: 0x04000083 RID: 131
		NotCloneable = 2048,
		// Token: 0x04000084 RID: 132
		NoPreShader = 256,
		// Token: 0x04000085 RID: 133
		ForceVertexShaderSoftwareNoOptimizations = 64,
		// Token: 0x04000086 RID: 134
		ForcePixelShaderSoftwareNoOptimizations = 128,
		// Token: 0x04000087 RID: 135
		AvoidFlowControl = 512,
		// Token: 0x04000088 RID: 136
		None = 0,
		// Token: 0x04000089 RID: 137
		Debug = 1
	}
}
