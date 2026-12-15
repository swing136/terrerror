using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002E5 RID: 741
	// (Invoke) Token: 0x060024BD RID: 9405
	public delegate void CloneStructChildren<T>(ref T clone, DeepCloneContext ctx) where T : struct;
}
