using System;

namespace Open.Nat
{
	// Token: 0x02000010 RID: 16
	internal sealed class Finalizer
	{
		// Token: 0x0600004D RID: 77 RVA: 0x00002CE4 File Offset: 0x00000EE4
		~Finalizer()
		{
			NatDiscoverer.TraceSource.LogInfo("Closing ports opened in this session", new object[0]);
			NatDiscoverer.RenewTimer.Dispose();
			NatDiscoverer.ReleaseSessionMappings();
		}
	}
}
