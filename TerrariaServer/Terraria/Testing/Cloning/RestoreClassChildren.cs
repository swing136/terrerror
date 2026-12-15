using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x02000293 RID: 659
	// (Invoke) Token: 0x0600210D RID: 8461
	public delegate void RestoreClassChildren<T>(T clone, T current, DeepCloneContext ctx) where T : class;
}
