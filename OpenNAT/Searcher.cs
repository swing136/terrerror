using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Open.Nat
{
	// Token: 0x0200000B RID: 11
	internal abstract class Searcher
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002914 File Offset: 0x00000B14
		public Task<IEnumerable<NatDevice>> Search(CancellationToken cancelationToken)
		{
			return Task.Factory.StartNew(delegate(object _)
			{
				while (!cancelationToken.IsCancellationRequested && this._devices.Count == 0)
				{
					this.Discover(cancelationToken);
					this.Receive(cancelationToken);
				}
				this.CloseUdpClients();
			}, cancelationToken).ContinueWith<IEnumerable<NatDevice>>((Task task) => this._devices);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002968 File Offset: 0x00000B68
		private void Discover(CancellationToken cancelationToken)
		{
			if (DateTime.UtcNow < this.NextSearch)
			{
				return;
			}
			foreach (UdpClient client in this.UdpClients)
			{
				try
				{
					this.Discover(client, cancelationToken);
				}
				catch (Exception ex)
				{
					NatDiscoverer.TraceSource.LogError("Error searching {0} - Details:", new object[]
					{
						base.GetType().Name
					});
					NatDiscoverer.TraceSource.LogError(ex.ToString(), new object[0]);
				}
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002A1C File Offset: 0x00000C1C
		private void Receive(CancellationToken cancelationToken)
		{
			foreach (UdpClient udpClient in from x in this.UdpClients
			where x.Available > 0
			select x)
			{
				if (cancelationToken.IsCancellationRequested)
				{
					break;
				}
				try
				{
					IPEndPoint ipendPoint = udpClient.Client.LocalEndPoint as IPEndPoint;
					IPAddress ipaddress = (ipendPoint != null) ? ipendPoint.Address : null;
					if (ipaddress != null)
					{
						IPEndPoint endpoint = new IPEndPoint(IPAddress.None, 0);
						byte[] response = udpClient.Receive(ref endpoint);
						NatDevice natDevice = this.AnalyseReceivedResponse(ipaddress, response, endpoint);
						if (natDevice != null)
						{
							this.RaiseDeviceFound(natDevice);
						}
					}
				}
				catch (Exception ex)
				{
					NatDiscoverer.TraceSource.LogError("Error searching {0} - Details:", new object[]
					{
						base.GetType().Name
					});
					NatDiscoverer.TraceSource.LogError(ex.ToString(), new object[0]);
				}
			}
		}

		// Token: 0x06000037 RID: 55
		protected abstract void Discover(UdpClient client, CancellationToken cancelationToken);

		// Token: 0x06000038 RID: 56
		public abstract NatDevice AnalyseReceivedResponse(IPAddress localAddress, byte[] response, IPEndPoint endpoint);

		// Token: 0x06000039 RID: 57 RVA: 0x00002B38 File Offset: 0x00000D38
		public void CloseUdpClients()
		{
			foreach (UdpClient udpClient in this.UdpClients)
			{
				udpClient.Close();
			}
			this.UdpClients.Clear();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002B94 File Offset: 0x00000D94
		private void RaiseDeviceFound(NatDevice device)
		{
			NatDiscoverer.TraceSource.LogInfo("Device Found", new object[0]);
			this._devices.Add(device);
			EventHandler<DeviceEventArgs> deviceFound = this.DeviceFound;
			if (deviceFound != null)
			{
				deviceFound(this, new DeviceEventArgs(device));
			}
		}

		// Token: 0x04000011 RID: 17
		private readonly List<NatDevice> _devices = new List<NatDevice>();

		// Token: 0x04000012 RID: 18
		protected List<UdpClient> UdpClients;

		// Token: 0x04000013 RID: 19
		public EventHandler<DeviceEventArgs> DeviceFound;

		// Token: 0x04000014 RID: 20
		internal DateTime NextSearch = DateTime.UtcNow;
	}
}
