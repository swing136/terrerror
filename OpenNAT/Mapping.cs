using System;
using System.Net;

namespace Open.Nat
{
	// Token: 0x02000012 RID: 18
	public class Mapping
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002D38 File Offset: 0x00000F38
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002D40 File Offset: 0x00000F40
		internal MappingLifetime LifetimeType { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002D49 File Offset: 0x00000F49
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002D51 File Offset: 0x00000F51
		public string Description { get; internal set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002D5A File Offset: 0x00000F5A
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002D62 File Offset: 0x00000F62
		public IPAddress PrivateIP { get; internal set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002D6B File Offset: 0x00000F6B
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00002D73 File Offset: 0x00000F73
		public Protocol Protocol { get; internal set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002D7C File Offset: 0x00000F7C
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002D84 File Offset: 0x00000F84
		public int PrivatePort { get; internal set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002D8D File Offset: 0x00000F8D
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002D95 File Offset: 0x00000F95
		public IPAddress PublicIP { get; internal set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002D9E File Offset: 0x00000F9E
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002DA6 File Offset: 0x00000FA6
		public int PublicPort { get; internal set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002DAF File Offset: 0x00000FAF
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002DB8 File Offset: 0x00000FB8
		public int Lifetime
		{
			get
			{
				return this._lifetime;
			}
			internal set
			{
				if (value == 0)
				{
					this.LifetimeType = MappingLifetime.Permanent;
					this._lifetime = 0;
					this._expiration = DateTime.UtcNow;
					return;
				}
				if (value == 2147483647)
				{
					this.LifetimeType = MappingLifetime.Session;
					this._lifetime = 600;
					this._expiration = DateTime.UtcNow.AddSeconds((double)this._lifetime);
					return;
				}
				this.LifetimeType = MappingLifetime.Manual;
				this._lifetime = value;
				this._expiration = DateTime.UtcNow.AddSeconds((double)this._lifetime);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002E3F File Offset: 0x0000103F
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002E48 File Offset: 0x00001048
		public DateTime Expiration
		{
			get
			{
				return this._expiration;
			}
			internal set
			{
				this._expiration = value;
				this._lifetime = (int)(this._expiration - DateTime.UtcNow).TotalSeconds;
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002E7B File Offset: 0x0000107B
		internal Mapping(Protocol protocol, IPAddress privateIP, int privatePort, int publicPort) : this(protocol, privateIP, privatePort, publicPort, 0, "Open.Nat")
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002E90 File Offset: 0x00001090
		public Mapping(Protocol protocol, IPAddress privateIP, int privatePort, int publicPort, int lifetime, string description)
		{
			Guard.IsInRange(privatePort, 0, 65535, "privatePort");
			Guard.IsInRange(publicPort, 0, 65535, "publicPort");
			Guard.IsInRange(lifetime, 0, int.MaxValue, "lifetime");
			Guard.IsTrue(protocol == Protocol.Tcp || protocol == Protocol.Udp, "protocol");
			Guard.IsNotNull(privateIP, "privateIP");
			this.Protocol = protocol;
			this.PrivateIP = privateIP;
			this.PrivatePort = privatePort;
			this.PublicIP = IPAddress.None;
			this.PublicPort = publicPort;
			this.Lifetime = lifetime;
			this.Description = description;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002F2F File Offset: 0x0000112F
		public Mapping(Protocol protocol, int privatePort, int publicPort) : this(protocol, IPAddress.None, privatePort, publicPort, 0, "Open.NAT")
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002F45 File Offset: 0x00001145
		public Mapping(Protocol protocol, int privatePort, int publicPort, string description) : this(protocol, IPAddress.None, privatePort, publicPort, 0, description)
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002F58 File Offset: 0x00001158
		public Mapping(Protocol protocol, int privatePort, int publicPort, int lifetime, string description) : this(protocol, IPAddress.None, privatePort, publicPort, lifetime, description)
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002F6C File Offset: 0x0000116C
		internal Mapping(Mapping mapping)
		{
			this.PrivateIP = mapping.PrivateIP;
			this.PrivatePort = mapping.PrivatePort;
			this.Protocol = mapping.Protocol;
			this.PublicIP = mapping.PublicIP;
			this.PublicPort = mapping.PublicPort;
			this.LifetimeType = mapping.LifetimeType;
			this.Description = mapping.Description;
			this._lifetime = mapping._lifetime;
			this._expiration = mapping._expiration;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002FEB File Offset: 0x000011EB
		public bool IsExpired()
		{
			return this.LifetimeType != MappingLifetime.Permanent && this.LifetimeType != MappingLifetime.ForcedSession && this.Expiration < DateTime.UtcNow;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003010 File Offset: 0x00001210
		internal bool ShoundRenew()
		{
			return this.LifetimeType == MappingLifetime.Session && this.IsExpired();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003024 File Offset: 0x00001224
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			Mapping mapping = obj as Mapping;
			return mapping != null && this.PublicPort == mapping.PublicPort && this.PrivatePort == mapping.PrivatePort;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003066 File Offset: 0x00001266
		public override int GetHashCode()
		{
			return (this.PublicPort * 397 ^ ((this.PrivateIP != null) ? this.PrivateIP.GetHashCode() : 0)) * 397 ^ this.PrivatePort;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003098 File Offset: 0x00001298
		public override string ToString()
		{
			return string.Format("{0} {1} --> {2}:{3} ({4})", new object[]
			{
				(this.Protocol == Protocol.Tcp) ? "Tcp" : "Udp",
				this.PublicPort,
				this.PrivateIP,
				this.PrivatePort,
				this.Description
			});
		}

		// Token: 0x04000020 RID: 32
		private DateTime _expiration;

		// Token: 0x04000021 RID: 33
		private int _lifetime;
	}
}
