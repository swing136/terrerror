using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000B5 RID: 181
	public sealed class ResourceCreatedEventArgs : EventArgs
	{
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x0003062F File Offset: 0x0002E82F
		// (set) Token: 0x06001459 RID: 5209 RVA: 0x00030637 File Offset: 0x0002E837
		public object Resource { get; private set; }

		// Token: 0x0600145A RID: 5210 RVA: 0x00030640 File Offset: 0x0002E840
		internal ResourceCreatedEventArgs(object resource)
		{
			this.Resource = resource;
		}
	}
}
