using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002E7 RID: 743
	// (Invoke) Token: 0x060024C5 RID: 9413
	public delegate void RestoreStructChildren<T>(ref T clone, ref T current, DeepCloneContext ctx) where T : struct;
}
