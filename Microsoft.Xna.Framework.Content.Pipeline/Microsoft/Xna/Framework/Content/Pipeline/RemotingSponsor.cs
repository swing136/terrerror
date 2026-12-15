using System;
using System.Runtime.Remoting.Lifetime;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001B7 RID: 439
	internal class RemotingSponsor : IDisposable
	{
		// Token: 0x06000977 RID: 2423 RVA: 0x0002E1A4 File Offset: 0x0002D5A4
		public RemotingSponsor(MarshalByRefObject remotedInstance)
		{
			this.lease = (ILease)remotedInstance.GetLifetimeService();
			if (this.lease != null)
			{
				this.sponsor = new ClientSponsor();
				this.lease.Register(this.sponsor);
			}
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0002E1EC File Offset: 0x0002D5EC
		public void Dispose()
		{
			if (this.lease != null)
			{
				this.lease.Unregister(this.sponsor);
			}
		}

		// Token: 0x040003DE RID: 990
		private ILease lease;

		// Token: 0x040003DF RID: 991
		private ISponsor sponsor;
	}
}
