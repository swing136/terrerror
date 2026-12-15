using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000093 RID: 147
	[Flags]
	internal enum EffectDirtyFlags
	{
		// Token: 0x04000868 RID: 2152
		WorldViewProj = 1,
		// Token: 0x04000869 RID: 2153
		World = 2,
		// Token: 0x0400086A RID: 2154
		EyePosition = 4,
		// Token: 0x0400086B RID: 2155
		MaterialColor = 8,
		// Token: 0x0400086C RID: 2156
		Fog = 16,
		// Token: 0x0400086D RID: 2157
		FogEnable = 32,
		// Token: 0x0400086E RID: 2158
		AlphaTest = 64,
		// Token: 0x0400086F RID: 2159
		ShaderIndex = 128,
		// Token: 0x04000870 RID: 2160
		All = -1
	}
}
