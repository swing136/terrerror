using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Open.Nat
{
	// Token: 0x02000017 RID: 23
	internal class PmpSearcher : Searcher
	{
		// Token: 0x06000093 RID: 147 RVA: 0x00003AB9 File Offset: 0x00001CB9
		internal PmpSearcher(IIPAddressesProvider ipprovider)
		{
			this._ipprovider = ipprovider;
			this._timeout = 250;
			this.CreateSocketsAndAddGateways();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00003ADC File Offset: 0x00001CDC
		private void CreateSocketsAndAddGateways()
		{
			this.UdpClients = new List<UdpClient>();
			this._gatewayLists = new Dictionary<UdpClient, IEnumerable<IPEndPoint>>();
			try
			{
				List<IPEndPoint> list = (from ip in this._ipprovider.GatewayAddresses()
				select new IPEndPoint(ip, 5351)).ToList<IPEndPoint>();
				if (!list.Any<IPEndPoint>())
				{
					list.AddRange(from ip in this._ipprovider.DnsAddresses()
					select new IPEndPoint(ip, 5351));
				}
				if (list.Any<IPEndPoint>())
				{
					foreach (IPAddress address in this._ipprovider.UnicastAddresses())
					{
						UdpClient udpClient;
						try
						{
							udpClient = new UdpClient(new IPEndPoint(address, 0));
						}
						catch (SocketException)
						{
							continue;
						}
						this._gatewayLists.Add(udpClient, list);
						this.UdpClients.Add(udpClient);
					}
				}
			}
			catch (Exception ex)
			{
				TraceSource traceSource = NatDiscoverer.TraceSource;
				string str = "There was a problem finding gateways: ";
				Exception ex2 = ex;
				traceSource.LogError(str + ((ex2 != null) ? ex2.ToString() : null), new object[0]);
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003C30 File Offset: 0x00001E30
		protected override void Discover(UdpClient client, CancellationToken cancelationToken)
		{
			this.NextSearch = DateTime.UtcNow.AddMilliseconds((double)this._timeout);
			this._timeout *= 2;
			if (this._timeout >= 3000)
			{
				this._timeout = 250;
				this.NextSearch = DateTime.UtcNow.AddSeconds(10.0);
				return;
			}
			byte[] array = new byte[2];
			foreach (IPEndPoint endPoint in this._gatewayLists[client])
			{
				if (cancelationToken.IsCancellationRequested)
				{
					break;
				}
				client.Send(array, array.Length, endPoint);
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00003CF8 File Offset: 0x00001EF8
		private bool IsSearchAddress(IPAddress address)
		{
			return this._gatewayLists.Values.SelectMany((IEnumerable<IPEndPoint> x) => x).Any((IPEndPoint x) => x.Address.Equals(address));
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00003D54 File Offset: 0x00001F54
		public override NatDevice AnalyseReceivedResponse(IPAddress localAddress, byte[] response, IPEndPoint endpoint)
		{
			if (!this.IsSearchAddress(endpoint.Address) || response.Length != 12 || response[0] != 0 || response[1] != 128)
			{
				return null;
			}
			int num = (int)IPAddress.NetworkToHostOrder(BitConverter.ToInt16(response, 2));
			if (num != 0)
			{
				NatDiscoverer.TraceSource.LogError("Non zero error: {0}", new object[]
				{
					num
				});
			}
			IPAddress publicAddress = new IPAddress(new byte[]
			{
				response[8],
				response[9],
				response[10],
				response[11]
			});
			this._timeout = 250;
			return new PmpNatDevice(localAddress, endpoint.Address, publicAddress);
		}

		// Token: 0x04000043 RID: 67
		private readonly IIPAddressesProvider _ipprovider;

		// Token: 0x04000044 RID: 68
		private Dictionary<UdpClient, IEnumerable<IPEndPoint>> _gatewayLists;

		// Token: 0x04000045 RID: 69
		private int _timeout;
	}
}
