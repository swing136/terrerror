using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x02000294 RID: 660
	// (Invoke) Token: 0x06002111 RID: 8465
	public delegate void RestoreStructChildren<T>(ref T clone, ref T current, DeepCloneContext ctx) where T : struct;
}
