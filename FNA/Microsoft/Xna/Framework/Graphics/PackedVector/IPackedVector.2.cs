using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000EC RID: 236
	public interface IPackedVector<TPacked> : IPackedVector
	{
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06001637 RID: 5687
		// (set) Token: 0x06001638 RID: 5688
		TPacked PackedValue { get; set; }
	}
}
