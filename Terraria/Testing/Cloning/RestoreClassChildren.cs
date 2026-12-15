using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002E6 RID: 742
	// (Invoke) Token: 0x060024C1 RID: 9409
	public delegate void RestoreClassChildren<T>(T clone, T current, DeepCloneContext ctx) where T : class;
}
