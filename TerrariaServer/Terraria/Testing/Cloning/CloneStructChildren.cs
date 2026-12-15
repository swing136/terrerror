using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x02000292 RID: 658
	// (Invoke) Token: 0x06002109 RID: 8457
	public delegate void CloneStructChildren<T>(ref T clone, DeepCloneContext ctx) where T : struct;
}
