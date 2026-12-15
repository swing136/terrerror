using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Xml;

namespace Open.Nat
{
	// Token: 0x02000026 RID: 38
	internal sealed class UpnpNatDevice : NatDevice
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x000047B6 File Offset: 0x000029B6
		public override IPEndPoint HostEndPoint
		{
			get
			{
				return this.DeviceInfo.HostEndPoint;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x000047C3 File Offset: 0x000029C3
		public override IPAddress LocalAddress
		{
			get
			{
				return this.DeviceInfo.LocalAddress;
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000047D0 File Offset: 0x000029D0
		internal UpnpNatDevice(UpnpNatDeviceInfo deviceInfo)
		{
			base.Touch();
			this.DeviceInfo = deviceInfo;
			this._soapClient = new SoapClient(this.DeviceInfo.ServiceControlUri, this.DeviceInfo.ServiceType);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004808 File Offset: 0x00002A08
		public override Task<IPAddress> GetExternalIPAsync()
		{
			NatDiscoverer.TraceSource.LogInfo("GetExternalIPAsync - Getting external IP address", new object[0]);
			GetExternalIPAddressRequestMessage getExternalIPAddressRequestMessage = new GetExternalIPAddressRequestMessage();
			return this._soapClient.InvokeAsync("GetExternalIPAddress", getExternalIPAddressRequestMessage.ToXml()).TimeoutAfter(TimeSpan.FromSeconds(4.0)).ContinueWith<IPAddress>((Task<XmlDocument> task) => new GetExternalIPAddressResponseMessage(task.Result, this.DeviceInfo.ServiceType).ExternalIPAddress);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000486C File Offset: 0x00002A6C
		public override Task CreatePortMapAsync(Mapping mapping)
		{
			Guard.IsNotNull(mapping, "mapping");
			if (mapping.PrivateIP.Equals(IPAddress.None))
			{
				mapping.PrivateIP = this.DeviceInfo.LocalAddress;
			}
			NatDiscoverer.TraceSource.LogInfo("CreatePortMapAsync - Creating port mapping {0}", new object[]
			{
				mapping
			});
			CreatePortMappingRequestMessage createPortMappingRequestMessage = new CreatePortMappingRequestMessage(mapping);
			return this._soapClient.InvokeAsync("AddPortMapping", createPortMappingRequestMessage.ToXml()).TimeoutAfter(TimeSpan.FromSeconds(4.0)).ContinueWith(delegate(Task<XmlDocument> task)
			{
				if (!task.IsFaulted)
				{
					this.RegisterMapping(mapping);
					return;
				}
				MappingException ex = task.Exception.InnerException as MappingException;
				if (ex == null)
				{
					throw task.Exception.InnerException;
				}
				int errorCode = ex.ErrorCode;
				if (errorCode == 718)
				{
					NatDiscoverer.TraceSource.LogWarn("Conflict with an already existing mapping", new object[0]);
					throw ex;
				}
				switch (errorCode)
				{
				case 724:
					NatDiscoverer.TraceSource.LogWarn("Same Port Values Required - Using internal port {0}", new object[]
					{
						mapping.PrivatePort
					});
					mapping.PublicPort = mapping.PrivatePort;
					this.CreatePortMapAsync(mapping);
					return;
				case 725:
					NatDiscoverer.TraceSource.LogWarn("Only Permanent Leases Supported - There is no warranty it will be closed", new object[0]);
					mapping.Lifetime = 0;
					mapping.LifetimeType = MappingLifetime.ForcedSession;
					this.CreatePortMapAsync(mapping);
					return;
				case 726:
					NatDiscoverer.TraceSource.LogWarn("Remote Host Only Supports Wildcard", new object[0]);
					mapping.PublicIP = IPAddress.None;
					this.CreatePortMapAsync(mapping);
					return;
				case 727:
					NatDiscoverer.TraceSource.LogWarn("External Port Only Supports Wildcard", new object[0]);
					throw ex;
				default:
					throw ex;
				}
			});
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004930 File Offset: 0x00002B30
		public override Task DeletePortMapAsync(Mapping mapping)
		{
			Guard.IsNotNull(mapping, "mapping");
			if (mapping.PrivateIP.Equals(IPAddress.None))
			{
				mapping.PrivateIP = this.DeviceInfo.LocalAddress;
			}
			NatDiscoverer.TraceSource.LogInfo("DeletePortMapAsync - Deleteing port mapping {0}", new object[]
			{
				mapping
			});
			DeletePortMappingRequestMessage deletePortMappingRequestMessage = new DeletePortMappingRequestMessage(mapping);
			return this._soapClient.InvokeAsync("DeletePortMapping", deletePortMappingRequestMessage.ToXml()).TimeoutAfter(TimeSpan.FromSeconds(4.0)).ContinueWith(delegate(Task<XmlDocument> task)
			{
				if (!task.IsFaulted)
				{
					this.UnregisterMapping(mapping);
					return;
				}
				MappingException ex = task.Exception.InnerException as MappingException;
				if (ex != null && ex.ErrorCode != 714)
				{
					throw ex;
				}
			});
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000049F4 File Offset: 0x00002BF4
		public void GetGenericMappingAsync(int index, List<Mapping> mappings, TaskCompletionSource<IEnumerable<Mapping>> taskCompletionSource)
		{
			GetGenericPortMappingEntry getGenericPortMappingEntry = new GetGenericPortMappingEntry(index);
			this._soapClient.InvokeAsync("GetGenericPortMappingEntry", getGenericPortMappingEntry.ToXml()).TimeoutAfter(TimeSpan.FromSeconds(4.0)).ContinueWith(delegate(Task<XmlDocument> task)
			{
				if (!task.IsFaulted)
				{
					GetPortMappingEntryResponseMessage getPortMappingEntryResponseMessage = new GetPortMappingEntryResponseMessage(task.Result, this.DeviceInfo.ServiceType, true);
					IPAddress privateIP;
					if (!IPAddress.TryParse(getPortMappingEntryResponseMessage.InternalClient, out privateIP))
					{
						NatDiscoverer.TraceSource.LogWarn("InternalClient is not an IP address. Mapping ignored!", new object[0]);
					}
					else
					{
						Mapping item = new Mapping(getPortMappingEntryResponseMessage.Protocol, privateIP, getPortMappingEntryResponseMessage.InternalPort, getPortMappingEntryResponseMessage.ExternalPort, getPortMappingEntryResponseMessage.LeaseDuration, getPortMappingEntryResponseMessage.PortMappingDescription);
						mappings.Add(item);
					}
					this.GetGenericMappingAsync(index + 1, mappings, taskCompletionSource);
					return;
				}
				MappingException ex = task.Exception.InnerException as MappingException;
				if (ex == null)
				{
					throw task.Exception.InnerException;
				}
				if (ex.ErrorCode == 713 || ex.ErrorCode == 714)
				{
					taskCompletionSource.SetResult(mappings);
					return;
				}
				if (ex.ErrorCode == 402)
				{
					NatDiscoverer.TraceSource.LogWarn("Router failed with 402-InvalidArgument. No more mappings is assumed.", new object[0]);
					taskCompletionSource.SetResult(mappings);
					return;
				}
				throw task.Exception.InnerException;
			});
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004A6C File Offset: 0x00002C6C
		public override Task<IEnumerable<Mapping>> GetAllMappingsAsync()
		{
			TaskCompletionSource<IEnumerable<Mapping>> taskCompletionSource = new TaskCompletionSource<IEnumerable<Mapping>>();
			NatDiscoverer.TraceSource.LogInfo("GetAllMappingsAsync - Getting all mappings", new object[0]);
			this.GetGenericMappingAsync(0, new List<Mapping>(), taskCompletionSource);
			return taskCompletionSource.Task;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004AA8 File Offset: 0x00002CA8
		public override Task<Mapping> GetSpecificMappingAsync(Protocol protocol, int publicPort)
		{
			Guard.IsTrue(protocol == Protocol.Tcp || protocol == Protocol.Udp, "protocol");
			Guard.IsInRange(publicPort, 0, 65535, "port");
			NatDiscoverer.TraceSource.LogInfo("GetSpecificMappingAsync - Getting mapping for protocol: {0} port: {1}", new object[]
			{
				Enum.GetName(typeof(Protocol), protocol),
				publicPort
			});
			GetSpecificPortMappingEntryRequestMessage getSpecificPortMappingEntryRequestMessage = new GetSpecificPortMappingEntryRequestMessage(protocol, publicPort);
			return this._soapClient.InvokeAsync("GetSpecificPortMappingEntry", getSpecificPortMappingEntryRequestMessage.ToXml()).TimeoutAfter(TimeSpan.FromSeconds(4.0)).ContinueWith<Mapping>(delegate(Task<XmlDocument> task)
			{
				if (!task.IsFaulted)
				{
					GetPortMappingEntryResponseMessage getPortMappingEntryResponseMessage = new GetPortMappingEntryResponseMessage(task.Result, this.DeviceInfo.ServiceType, false);
					return new Mapping(getPortMappingEntryResponseMessage.Protocol, IPAddress.Parse(getPortMappingEntryResponseMessage.InternalClient), getPortMappingEntryResponseMessage.InternalPort, publicPort, getPortMappingEntryResponseMessage.LeaseDuration, getPortMappingEntryResponseMessage.PortMappingDescription);
				}
				MappingException ex = task.Exception.InnerException as MappingException;
				if (ex != null && ex.ErrorCode == 714)
				{
					return null;
				}
				if (ex != null && ex.ErrorCode == 402)
				{
					NatDiscoverer.TraceSource.LogWarn("Router failed with 402-InvalidArgument. Mapping not found is assumed.", new object[0]);
					return null;
				}
				throw task.Exception.InnerException;
			});
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004B78 File Offset: 0x00002D78
		public override string ToString()
		{
			return string.Format("EndPoint: {0}\nControl Url: {1}\nService Type: {2}\nLast Seen: {3}", new object[]
			{
				this.DeviceInfo.HostEndPoint,
				this.DeviceInfo.ServiceControlUri,
				this.DeviceInfo.ServiceType,
				base.LastSeen
			});
		}

		// Token: 0x0400006D RID: 109
		internal readonly UpnpNatDeviceInfo DeviceInfo;

		// Token: 0x0400006E RID: 110
		private readonly SoapClient _soapClient;
	}
}
