using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Xml;

namespace Open.Nat
{
	// Token: 0x02000028 RID: 40
	internal class UpnpSearcher : Searcher
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00004CF8 File Offset: 0x00002EF8
		internal UpnpSearcher(IIPAddressesProvider ipprovider)
		{
			this._ipprovider = ipprovider;
			this.UdpClients = this.CreateUdpClients();
			this._devices = new Dictionary<Uri, NatDevice>();
			this._lastFetched = new Dictionary<IPAddress, DateTime>();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004D2C File Offset: 0x00002F2C
		private List<UdpClient> CreateUdpClients()
		{
			List<UdpClient> list = new List<UdpClient>();
			try
			{
				foreach (IPAddress ipaddress in this._ipprovider.UnicastAddresses())
				{
					try
					{
						if (!(ipaddress.ToString() == "::1") && !(ipaddress.ToString() == "127.0.0.1"))
						{
							list.Add(new UdpClient(new IPEndPoint(ipaddress, 0)));
						}
					}
					catch (Exception)
					{
					}
				}
			}
			catch (Exception)
			{
				list.Add(new UdpClient(0));
			}
			return list;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004DE4 File Offset: 0x00002FE4
		protected override void Discover(UdpClient client, CancellationToken cancelationToken)
		{
			this.Discover(client, WellKnownConstants.IPv4MulticastAddress, cancelationToken);
			if (Socket.OSSupportsIPv6)
			{
				this.Discover(client, WellKnownConstants.IPv6LinkLocalMulticastAddress, cancelationToken);
				this.Discover(client, WellKnownConstants.IPv6LinkSiteMulticastAddress, cancelationToken);
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00004E14 File Offset: 0x00003014
		private void Discover(UdpClient client, IPAddress address, CancellationToken cancelationToken)
		{
			if (!this.IsValidClient(client.Client, address))
			{
				return;
			}
			this.NextSearch = DateTime.UtcNow.AddSeconds(1.0);
			IPEndPoint endPoint = new IPEndPoint(address, 1900);
			string[] serviceTypes = UpnpSearcher.ServiceTypes;
			for (int i = 0; i < serviceTypes.Length; i++)
			{
				string s = DiscoverDeviceMessage.Encode(serviceTypes[i], address);
				byte[] bytes = Encoding.ASCII.GetBytes(s);
				NatDiscoverer.TraceSource.LogInfo("Searching for {0}: {1} bytes", new object[]
				{
					((IPEndPoint)client.Client.LocalEndPoint).Address.ToString(),
					bytes.Length
				});
				for (int j = 0; j < 3; j++)
				{
					if (cancelationToken.IsCancellationRequested)
					{
						return;
					}
					try
					{
						client.Send(bytes, bytes.Length, endPoint);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00004F08 File Offset: 0x00003108
		private bool IsValidClient(Socket socket, IPAddress address)
		{
			IPEndPoint ipendPoint = (IPEndPoint)socket.LocalEndPoint;
			if (socket.AddressFamily != address.AddressFamily)
			{
				return false;
			}
			AddressFamily addressFamily = socket.AddressFamily;
			if (addressFamily == AddressFamily.InterNetwork)
			{
				socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.MulticastInterface, ipendPoint.Address.GetAddressBytes());
				return true;
			}
			if (addressFamily != AddressFamily.InterNetworkV6)
			{
				return false;
			}
			if (ipendPoint.Address.IsIPv6LinkLocal && !object.Equals(address, WellKnownConstants.IPv6LinkLocalMulticastAddress))
			{
				return false;
			}
			if (!ipendPoint.Address.IsIPv6LinkLocal && !object.Equals(address, WellKnownConstants.IPv6LinkSiteMulticastAddress))
			{
				return false;
			}
			socket.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.MulticastInterface, BitConverter.GetBytes((int)ipendPoint.Address.ScopeId));
			return true;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004FB0 File Offset: 0x000031B0
		public override NatDevice AnalyseReceivedResponse(IPAddress localAddress, byte[] response, IPEndPoint endpoint)
		{
			string text = null;
			try
			{
				text = Encoding.UTF8.GetString(response);
				DiscoveryResponseMessage discoveryResponseMessage = new DiscoveryResponseMessage(text);
				string text2 = discoveryResponseMessage["ST"];
				if (!UpnpSearcher.IsValidControllerService(text2))
				{
					NatDiscoverer.TraceSource.LogWarn("Invalid controller service. Ignoring.", new object[0]);
					return null;
				}
				NatDiscoverer.TraceSource.LogInfo("UPnP Response: Router advertised a '{0}' service!!!", new object[]
				{
					text2
				});
				Uri uri = new Uri(discoveryResponseMessage["Location"] ?? discoveryResponseMessage["AL"]);
				NatDiscoverer.TraceSource.LogInfo("Found device at: {0}", new object[]
				{
					uri.ToString()
				});
				if (this._devices.ContainsKey(uri))
				{
					NatDiscoverer.TraceSource.LogInfo("Already found - Ignored", new object[0]);
					this._devices[uri].Touch();
					return null;
				}
				if (this._lastFetched.ContainsKey(endpoint.Address))
				{
					DateTime d = this._lastFetched[endpoint.Address];
					if (DateTime.Now - d < TimeSpan.FromSeconds(20.0))
					{
						return null;
					}
				}
				this._lastFetched[endpoint.Address] = DateTime.Now;
				NatDiscoverer.TraceSource.LogInfo("{0}:{1}: Fetching service list", new object[]
				{
					uri.Host,
					uri.Port
				});
				UpnpNatDeviceInfo deviceInfo = this.BuildUpnpNatDeviceInfo(localAddress, uri);
				IDictionary<Uri, NatDevice> devices = this._devices;
				UpnpNatDevice upnpNatDevice;
				lock (devices)
				{
					upnpNatDevice = new UpnpNatDevice(deviceInfo);
					if (!this._devices.ContainsKey(uri))
					{
						this._devices.Add(uri, upnpNatDevice);
					}
				}
				return upnpNatDevice;
			}
			catch (Exception ex)
			{
				NatDiscoverer.TraceSource.LogError("Unhandled exception when trying to decode a device's response. ", new object[0]);
				NatDiscoverer.TraceSource.LogError("Report the issue in https://github.com/lontivero/Open.Nat/issues", new object[0]);
				NatDiscoverer.TraceSource.LogError("Also copy and paste the following info:", new object[0]);
				NatDiscoverer.TraceSource.LogError("-- beging ---------------------------------", new object[0]);
				NatDiscoverer.TraceSource.LogError(ex.Message, new object[0]);
				NatDiscoverer.TraceSource.LogError("Data string:", new object[0]);
				NatDiscoverer.TraceSource.LogError(text ?? "No data available", new object[0]);
				NatDiscoverer.TraceSource.LogError("-- end ------------------------------------", new object[0]);
			}
			return null;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000526C File Offset: 0x0000346C
		private static bool IsValidControllerService(string serviceType)
		{
			return (from serviceName in UpnpSearcher.ServiceTypes
			let serviceUrn = string.Format("urn:schemas-upnp-org:service:{0}", serviceName)
			where serviceType.ContainsIgnoreCase(serviceUrn)
			select new
			{
				ServiceName = serviceName,
				ServiceUrn = serviceUrn
			}).Any();
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000052EC File Offset: 0x000034EC
		private UpnpNatDeviceInfo BuildUpnpNatDeviceInfo(IPAddress localAddress, Uri location)
		{
			NatDiscoverer.TraceSource.LogInfo("Found device at: {0}", new object[]
			{
				location.ToString()
			});
			IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Parse(location.Host), location.Port);
			WebResponse webResponse = null;
			try
			{
				WebRequest webRequest = WebRequest.Create(location);
				webRequest.Headers.Add("ACCEPT-LANGUAGE", "en");
				webRequest.Method = "GET";
				webRequest.ToString();
				webResponse = webRequest.GetResponse();
				HttpWebResponse httpWebResponse = webResponse as HttpWebResponse;
				if (httpWebResponse != null && httpWebResponse.StatusCode != HttpStatusCode.OK)
				{
					throw new Exception(string.Format("Couldn't get services list: {0} {1}", httpWebResponse.StatusCode, httpWebResponse.StatusDescription));
				}
				XmlDocument xmlDocument = UpnpSearcher.ReadXmlResponse(webResponse);
				NatDiscoverer.TraceSource.LogInfo("{0}: Parsed services list", new object[]
				{
					ipendPoint
				});
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("ns", "urn:schemas-upnp-org:device-1-0");
				foreach (object obj in xmlDocument.SelectNodes("//ns:service", xmlNamespaceManager))
				{
					XmlNode node = (XmlNode)obj;
					string xmlElementText = node.GetXmlElementText("serviceType");
					if (UpnpSearcher.IsValidControllerService(xmlElementText))
					{
						NatDiscoverer.TraceSource.LogInfo("{0}: Found service: {1}", new object[]
						{
							ipendPoint,
							xmlElementText
						});
						string xmlElementText2 = node.GetXmlElementText("controlURL");
						NatDiscoverer.TraceSource.LogInfo("{0}: Found upnp service at: {1}", new object[]
						{
							ipendPoint,
							xmlElementText2
						});
						NatDiscoverer.TraceSource.LogInfo("{0}: Handshake Complete", new object[]
						{
							ipendPoint
						});
						return new UpnpNatDeviceInfo(localAddress, location, xmlElementText2, xmlElementText);
					}
				}
				throw new Exception("No valid control service was found in the service descriptor document");
			}
			catch (WebException ex)
			{
				NatDiscoverer.TraceSource.LogError("{0}: Device denied the connection attempt: {1}", new object[]
				{
					ipendPoint,
					ex
				});
				SocketException ex2 = ex.InnerException as SocketException;
				if (ex2 != null)
				{
					NatDiscoverer.TraceSource.LogError("{0}: ErrorCode:{1}", new object[]
					{
						ipendPoint,
						ex2.ErrorCode
					});
					NatDiscoverer.TraceSource.LogError("Go to http://msdn.microsoft.com/en-us/library/system.net.sockets.socketerror.aspx", new object[0]);
					NatDiscoverer.TraceSource.LogError("Usually this happens. Try resetting the device and try again. If you are in a VPN, disconnect and try again.", new object[0]);
				}
				throw;
			}
			finally
			{
				if (webResponse != null)
				{
					webResponse.Close();
				}
			}
			UpnpNatDeviceInfo result;
			return result;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005598 File Offset: 0x00003798
		private static XmlDocument ReadXmlResponse(WebResponse response)
		{
			XmlDocument result;
			using (StreamReader streamReader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
			{
				string xml = streamReader.ReadToEnd();
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				result = xmlDocument;
			}
			return result;
		}

		// Token: 0x04000073 RID: 115
		private readonly IIPAddressesProvider _ipprovider;

		// Token: 0x04000074 RID: 116
		private readonly IDictionary<Uri, NatDevice> _devices;

		// Token: 0x04000075 RID: 117
		private readonly Dictionary<IPAddress, DateTime> _lastFetched;

		// Token: 0x04000076 RID: 118
		private static readonly string[] ServiceTypes = new string[]
		{
			"WANIPConnection:2",
			"WANPPPConnection:2",
			"WANIPConnection:1",
			"WANPPPConnection:1"
		};
	}
}
