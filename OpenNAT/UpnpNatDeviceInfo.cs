using System;
using System.Net;

namespace Open.Nat
{
	// Token: 0x02000027 RID: 39
	internal class UpnpNatDeviceInfo
	{
		// Token: 0x060000CE RID: 206 RVA: 0x00004BEC File Offset: 0x00002DEC
		public UpnpNatDeviceInfo(IPAddress localAddress, Uri locationUri, string serviceControlUrl, string serviceType)
		{
			this.LocalAddress = localAddress;
			this.ServiceType = serviceType;
			this.HostEndPoint = new IPEndPoint(IPAddress.Parse(locationUri.Host), locationUri.Port);
			if (Uri.IsWellFormedUriString(serviceControlUrl, UriKind.Absolute))
			{
				Uri uri = new Uri(serviceControlUrl);
				IPEndPoint hostEndPoint = this.HostEndPoint;
				serviceControlUrl = uri.PathAndQuery;
				NatDiscoverer.TraceSource.LogInfo("{0}: Absolute URI detected. Host address is now: {1}", new object[]
				{
					hostEndPoint,
					this.HostEndPoint
				});
				NatDiscoverer.TraceSource.LogInfo("{0}: New control url: {1}", new object[]
				{
					this.HostEndPoint,
					serviceControlUrl
				});
			}
			UriBuilder uriBuilder = new UriBuilder("http", locationUri.Host, locationUri.Port);
			this.ServiceControlUri = new Uri(uriBuilder.Uri, serviceControlUrl);
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004CB4 File Offset: 0x00002EB4
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00004CBC File Offset: 0x00002EBC
		public IPEndPoint HostEndPoint { get; private set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00004CC5 File Offset: 0x00002EC5
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00004CCD File Offset: 0x00002ECD
		public IPAddress LocalAddress { get; private set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00004CD6 File Offset: 0x00002ED6
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00004CDE File Offset: 0x00002EDE
		public string ServiceType { get; private set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00004CE7 File Offset: 0x00002EE7
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00004CEF File Offset: 0x00002EEF
		public Uri ServiceControlUri { get; private set; }
	}
}
