using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000B6 RID: 182
	public sealed class ResourceDestroyedEventArgs : EventArgs
	{
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x0003064F File Offset: 0x0002E84F
		// (set) Token: 0x0600145C RID: 5212 RVA: 0x00030657 File Offset: 0x0002E857
		public string Name { get; private set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x00030660 File Offset: 0x0002E860
		// (set) Token: 0x0600145E RID: 5214 RVA: 0x00030668 File Offset: 0x0002E868
		public object Tag { get; private set; }

		// Token: 0x0600145F RID: 5215 RVA: 0x00030671 File Offset: 0x0002E871
		internal ResourceDestroyedEventArgs(string name, object tag)
		{
			this.Name = name;
			this.Tag = tag;
		}
	}
}
