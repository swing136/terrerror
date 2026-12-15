using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Open.Nat
{
	// Token: 0x02000016 RID: 22
	internal sealed class PmpNatDevice : NatDevice
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00003705 File Offset: 0x00001905
		public override IPEndPoint HostEndPoint
		{
			get
			{
				return this._hostEndPoint;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000370D File Offset: 0x0000190D
		public override IPAddress LocalAddress
		{
			get
			{
				return this._localAddress;
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003715 File Offset: 0x00001915
		internal PmpNatDevice(IPAddress hostEndPointAddress, IPAddress localAddress, IPAddress publicAddress)
		{
			this._hostEndPoint = new IPEndPoint(hostEndPointAddress, 5351);
			this._localAddress = localAddress;
			this._publicAddress = publicAddress;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000373C File Offset: 0x0000193C
		public override Task CreatePortMapAsync(Mapping mapping)
		{
			return this.InternalCreatePortMapAsync(mapping, true).TimeoutAfter(TimeSpan.FromSeconds(4.0)).ContinueWith(delegate(Task<Mapping> t)
			{
				this.RegisterMapping(mapping);
			});
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003790 File Offset: 0x00001990
		public override Task DeletePortMapAsync(Mapping mapping)
		{
			return this.InternalCreatePortMapAsync(mapping, false).TimeoutAfter(TimeSpan.FromSeconds(4.0)).ContinueWith(delegate(Task<Mapping> t)
			{
				this.UnregisterMapping(mapping);
			});
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000037E2 File Offset: 0x000019E2
		public override Task<IEnumerable<Mapping>> GetAllMappingsAsync()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000037E9 File Offset: 0x000019E9
		public override Task<IPAddress> GetExternalIPAsync()
		{
			return Task.Factory.StartNew<IPAddress>(() => this._publicAddress).TimeoutAfter(TimeSpan.FromSeconds(4.0));
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003814 File Offset: 0x00001A14
		public override Task<Mapping> GetSpecificMappingAsync(Protocol protocol, int port)
		{
			throw new NotSupportedException("NAT-PMP does not specify a way to get a specific port map");
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003820 File Offset: 0x00001A20
		private Task<Mapping> InternalCreatePortMapAsync(Mapping mapping, bool create)
		{
			List<byte> list = new List<byte>();
			list.Add(0);
			list.Add((mapping.Protocol == Protocol.Tcp) ? 2 : 1);
			list.Add(0);
			list.Add(0);
			list.AddRange(BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)mapping.PrivatePort)));
			list.AddRange(BitConverter.GetBytes(create ? IPAddress.HostToNetworkOrder((short)mapping.PublicPort) : 0));
			list.AddRange(BitConverter.GetBytes(IPAddress.HostToNetworkOrder(mapping.Lifetime)));
			byte[] buffer = list.ToArray();
			int i = 0;
			int num = 250;
			UdpClient udpClient = new UdpClient();
			this.CreatePortMapListen(udpClient, mapping);
			Task task = Task.Factory.FromAsync<byte[], int, IPEndPoint, int>(new Func<byte[], int, IPEndPoint, AsyncCallback, object, IAsyncResult>(udpClient.BeginSend), new Func<IAsyncResult, int>(udpClient.EndSend), buffer, buffer.Length, this.HostEndPoint, null);
			while (i < 8)
			{
				task = task.ContinueWith<Task<int>>(delegate(Task t)
				{
					if (t.IsFaulted)
					{
						string arg = create ? "create" : "delete";
						string text = string.Format("Failed to {0} portmap (protocol={1}, private port={2})", arg, mapping.Protocol, mapping.PrivatePort);
						NatDiscoverer.TraceSource.LogError(text, new object[0]);
						throw new MappingException(text, t.Exception);
					}
					return Task.Factory.FromAsync<byte[], int, IPEndPoint, int>(new Func<byte[], int, IPEndPoint, AsyncCallback, object, IAsyncResult>(udpClient.BeginSend), new Func<IAsyncResult, int>(udpClient.EndSend), buffer, buffer.Length, this.HostEndPoint, null);
				}).Unwrap<int>();
				i++;
				num *= 2;
				Thread.Sleep(num);
			}
			return task.ContinueWith<Mapping>(delegate(Task t)
			{
				udpClient.Close();
				return mapping;
			});
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003990 File Offset: 0x00001B90
		private void CreatePortMapListen(UdpClient udpClient, Mapping mapping)
		{
			IPEndPoint hostEndPoint = this.HostEndPoint;
			byte[] array;
			do
			{
				array = udpClient.Receive(ref hostEndPoint);
			}
			while (array.Length < 16 || array[0] != 0);
			int num = (int)(array[1] & 127);
			Protocol protocol = Protocol.Tcp;
			if (num == 1)
			{
				protocol = Protocol.Udp;
			}
			short num2 = IPAddress.NetworkToHostOrder(BitConverter.ToInt16(array, 2));
			IPAddress.NetworkToHostOrder(BitConverter.ToInt32(array, 4));
			short num3 = IPAddress.NetworkToHostOrder(BitConverter.ToInt16(array, 8));
			short num4 = IPAddress.NetworkToHostOrder(BitConverter.ToInt16(array, 10));
			uint num5 = (uint)IPAddress.NetworkToHostOrder(BitConverter.ToInt32(array, 12));
			if (num3 < 0 || num4 < 0 || num2 != 0)
			{
				string[] array2 = new string[]
				{
					"Success",
					"Unsupported Version",
					"Not Authorized/Refused (e.g. box supports mapping, but user has turned feature off)",
					"Network Failure (e.g. NAT box itself has not obtained a DHCP lease)",
					"Out of resources (NAT box cannot create any more mappings at this time)",
					"Unsupported opcode"
				};
				throw new MappingException((int)num2, array2[(int)num2]);
			}
			if (num5 == 0U)
			{
				return;
			}
			mapping.PublicPort = (int)num4;
			mapping.Protocol = protocol;
			mapping.Expiration = DateTime.Now.AddSeconds(num5);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00003A89 File Offset: 0x00001C89
		public override string ToString()
		{
			return string.Format("Local Address: {0}\nPublic IP: {1}\nLast Seen: {2}", this.HostEndPoint.Address, this._publicAddress, base.LastSeen);
		}

		// Token: 0x04000040 RID: 64
		private readonly IPEndPoint _hostEndPoint;

		// Token: 0x04000041 RID: 65
		private readonly IPAddress _localAddress;

		// Token: 0x04000042 RID: 66
		private readonly IPAddress _publicAddress;
	}
}
