using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Open.Nat
{
	// Token: 0x02000013 RID: 19
	public abstract class NatDevice
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600006C RID: 108
		public abstract IPEndPoint HostEndPoint { get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600006D RID: 109
		public abstract IPAddress LocalAddress { get; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000030FA File Offset: 0x000012FA
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00003102 File Offset: 0x00001302
		private protected DateTime LastSeen { protected get; private set; }

		// Token: 0x06000070 RID: 112 RVA: 0x0000310B File Offset: 0x0000130B
		internal void Touch()
		{
			this.LastSeen = DateTime.Now;
		}

		// Token: 0x06000071 RID: 113
		public abstract Task CreatePortMapAsync(Mapping mapping);

		// Token: 0x06000072 RID: 114
		public abstract Task DeletePortMapAsync(Mapping mapping);

		// Token: 0x06000073 RID: 115
		public abstract Task<IEnumerable<Mapping>> GetAllMappingsAsync();

		// Token: 0x06000074 RID: 116
		public abstract Task<IPAddress> GetExternalIPAsync();

		// Token: 0x06000075 RID: 117
		public abstract Task<Mapping> GetSpecificMappingAsync(Protocol protocol, int port);

		// Token: 0x06000076 RID: 118 RVA: 0x00003118 File Offset: 0x00001318
		protected void RegisterMapping(Mapping mapping)
		{
			this._openedMapping.Remove(mapping);
			this._openedMapping.Add(mapping);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003134 File Offset: 0x00001334
		protected void UnregisterMapping(Mapping mapping)
		{
			this._openedMapping.RemoveWhere((Mapping x) => x.Equals(mapping));
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003168 File Offset: 0x00001368
		internal void ReleaseMapping(IEnumerable<Mapping> mappings)
		{
			int num = mappings.ToArray<Mapping>().Length;
			NatDiscoverer.TraceSource.LogInfo("{0} ports to close", new object[]
			{
				num
			});
			for (int i = 0; i < num; i++)
			{
				Mapping mapping = this._openedMapping.ElementAt(i);
				try
				{
					this.DeletePortMapAsync(mapping);
					TraceSource traceSource = NatDiscoverer.TraceSource;
					Mapping mapping2 = mapping;
					traceSource.LogInfo(((mapping2 != null) ? mapping2.ToString() : null) + " port successfully closed", new object[0]);
				}
				catch (Exception)
				{
					TraceSource traceSource2 = NatDiscoverer.TraceSource;
					Mapping mapping3 = mapping;
					traceSource2.LogError(((mapping3 != null) ? mapping3.ToString() : null) + " port couldn't be close", new object[0]);
				}
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003220 File Offset: 0x00001420
		internal void ReleaseAll()
		{
			this.ReleaseMapping(this._openedMapping);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003230 File Offset: 0x00001430
		internal void ReleaseSessionMappings()
		{
			IEnumerable<Mapping> mappings = from m in this._openedMapping
			where m.LifetimeType == MappingLifetime.Session
			select m;
			this.ReleaseMapping(mappings);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003270 File Offset: 0x00001470
		internal Task RenewMappings()
		{
			Task task = null;
			Mapping[] array = (from x in this._openedMapping
			where x.ShoundRenew()
			select x).ToArray<Mapping>();
			for (int i = 0; i < array.Length; i++)
			{
				Mapping j = array[i];
				Mapping m = j;
				task = ((task == null) ? this.RenewMapping(m) : task.ContinueWith<Task>((Task t) => this.RenewMapping(m)).Unwrap());
			}
			return task;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003304 File Offset: 0x00001504
		private Task RenewMapping(Mapping mapping)
		{
			Mapping renewMapping = new Mapping(mapping);
			renewMapping.Expiration = DateTime.UtcNow.AddSeconds((double)mapping.Lifetime);
			NatDiscoverer.TraceSource.LogInfo("Renewing mapping {0}", new object[]
			{
				renewMapping
			});
			return this.CreatePortMapAsync(renewMapping).ContinueWith(delegate(Task task)
			{
				if (task.IsFaulted)
				{
					NatDiscoverer.TraceSource.LogWarn("Renew {0} failed", new object[]
					{
						mapping
					});
					return;
				}
				NatDiscoverer.TraceSource.LogInfo("Next renew scheduled at: {0}", new object[]
				{
					renewMapping.Expiration.ToLocalTime().TimeOfDay
				});
			});
		}

		// Token: 0x04000029 RID: 41
		private readonly HashSet<Mapping> _openedMapping = new HashSet<Mapping>();
	}
}
