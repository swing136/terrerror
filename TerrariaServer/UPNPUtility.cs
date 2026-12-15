using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Open.Nat;
using Terraria;
using Terraria.Chat;
using Terraria.Localization;

// Token: 0x02000016 RID: 22
public static class UPNPUtility
{
	// Token: 0x0600006F RID: 111 RVA: 0x00003D30 File Offset: 0x00001F30
	public static void Init()
	{
		UPNPUtility.AnnoucePortPending = false;
		UPNPUtility.HasAnnoucedPort = false;
		UPNPUtility.CachedAddresses.Clear();
		UPNPUtility.CurrentState = UPNPUtility.State.RefreshingDevice;
		UPNPUtility.TCPMappingInUse = null;
		UPNPUtility.Device = null;
		UPNPUtility.PortMapped = false;
		UPNPUtility.PortMappedFailed = false;
		new Thread(new ThreadStart(UPNPUtility.DetectDevice))
		{
			IsBackground = true
		}.Start();
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00003D90 File Offset: 0x00001F90
	private static void DetectDevice()
	{
		UPNPUtility.CurrentState = UPNPUtility.State.RefreshingDevice;
		try
		{
			UPNPUtility.NetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			UPNPUtility.CachedAddresses.AddRange(UPNPUtility.LocalAdresses());
		}
		catch (Exception)
		{
			UPNPUtility.Device = null;
			UPNPUtility.CurrentState = UPNPUtility.State.Unavailable;
			UPNPUtility.DeviceCheckTime = DateTime.Now + TimeSpan.FromSeconds(2.0);
			return;
		}
		NatDiscoverer natDiscoverer = new NatDiscoverer();
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		try
		{
			Task<NatDevice> task = natDiscoverer.DiscoverDeviceAsync(PortMapper.Upnp, cancellationTokenSource);
			cancellationTokenSource.CancelAfter((int)TimeSpan.FromSeconds(10.0).TotalMilliseconds);
			task.Wait();
			UPNPUtility.Device = task.Result;
		}
		catch (Exception)
		{
			UPNPUtility.Device = null;
		}
		if (UPNPUtility.CurrentState != UPNPUtility.State.None)
		{
			if (UPNPUtility.Device != null)
			{
				UPNPUtility.CurrentState = UPNPUtility.State.Available;
			}
			else
			{
				UPNPUtility.CurrentState = UPNPUtility.State.Unavailable;
			}
			UPNPUtility.DeviceCheckTime = DateTime.Now + TimeSpan.FromSeconds(2.0);
		}
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00003E98 File Offset: 0x00002098
	public static void AnnouncePort()
	{
		if (!UPNPUtility.HasAnnoucedPort)
		{
			UPNPUtility.HasAnnoucedPort = true;
			UPNPUtility.AnnoucePortPending = true;
			if (UPNPUtility.PortMapped || UPNPUtility.PortMappedFailed)
			{
				UPNPUtility.DisplayPortMessage();
			}
		}
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00003EC0 File Offset: 0x000020C0
	public static void DisplayPortMessage()
	{
		if (UPNPUtility.AnnoucePortPending)
		{
			for (int i = 0; i < 255; i++)
			{
				if (Netplay.DoesPlayerSlotCountAsAHost(i) && UPNPUtility.PortMapped)
				{
					ChatHelper.SendChatMessageToClient(NetworkText.FromKey("Crossplay.UPNPMessage", new object[]
					{
						UPNPUtility.ExternalAddress.ToString(),
						UPNPUtility.ExternalPort.ToString()
					}), new Color(255, 240, 20), i);
				}
				if (UPNPUtility.PortMappedFailed)
				{
					ChatHelper.SendChatMessageToClient(NetworkText.FromKey("Crossplay.UPNPFailedMessage", new object[0]), new Color(255, 240, 20), i);
				}
			}
			if (UPNPUtility.PortMapped)
			{
				NetMessage.SendData(163, -1, -1, null, -1, -1f, -1f, -1f, 0, 0, 0);
			}
			UPNPUtility.AnnoucePortPending = false;
		}
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00003F98 File Offset: 0x00002198
	public static void OpenPort(int port)
	{
		new Thread(new ParameterizedThreadStart(UPNPUtility.OpenPortThread))
		{
			IsBackground = true
		}.Start(port);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00003FBD File Offset: 0x000021BD
	private static void OpenPortThread(object port)
	{
		UPNPUtility.OpenPortInternal((int)port);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00003FCC File Offset: 0x000021CC
	public static bool IsPrivate(this IPAddress ip)
	{
		if (IPAddress.IsLoopback(ip))
		{
			return true;
		}
		if (ip.ToString() == "::1")
		{
			return true;
		}
		byte[] addressBytes = ip.GetAddressBytes();
		if (addressBytes.Length != 4)
		{
			return ip.IsIPv6LinkLocal;
		}
		byte b = addressBytes[0];
		if (b == 10)
		{
			return true;
		}
		if (b != 172)
		{
			return b == 192 && addressBytes[1] == 168;
		}
		return addressBytes[1] < 32 && addressBytes[1] >= 16;
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00004048 File Offset: 0x00002248
	public static void OpenPortInternal(int port)
	{
		if (UPNPUtility.CurrentState == UPNPUtility.State.None)
		{
			UPNPUtility.Init();
		}
		while (UPNPUtility.CurrentState == UPNPUtility.State.RefreshingDevice)
		{
			Thread.Sleep(100);
		}
		Main.QueueMainThreadAction(new Action(UPNPUtility.AnnouncePort));
		if (UPNPUtility.CurrentState == UPNPUtility.State.Available)
		{
			UPNPUtility.Device.GetExternalIPAsync().ContinueWith(delegate(Task<IPAddress> t)
			{
				IPAddress ip = t.Result;
				if (!ip.IsPrivate())
				{
					UPNPUtility.Device.GetAllMappingsAsync().ContinueWith(delegate(Task<IEnumerable<Mapping>> mt)
					{
						IEnumerable<Mapping> result = mt.Result;
						if (result != null)
						{
							foreach (Mapping mapping in result)
							{
								if (mapping.PrivateIP.ToString() == UPNPUtility.Device.LocalAddress.ToString() && port == mapping.PrivatePort && mapping.Protocol == Protocol.Tcp)
								{
									UPNPUtility.TCPMappingInUse = mapping;
									break;
								}
							}
							foreach (Mapping mapping2 in result)
							{
								if (mapping2.PrivateIP.ToString() == UPNPUtility.Device.LocalAddress.ToString() && port == mapping2.PrivatePort && mapping2.Protocol == Protocol.Udp)
								{
									UPNPUtility.UDPMappingInUse = mapping2;
									break;
								}
							}
							if (UPNPUtility.TCPMappingInUse != null && UPNPUtility.UDPMappingInUse != null)
							{
								UPNPUtility.PortMapped = true;
								UPNPUtility.ExternalAddress = ip;
								UPNPUtility.ExternalPort = UPNPUtility.TCPMappingInUse.PublicPort;
								Console.WriteLine(Language.GetTextValue("Crossplay.UPNPMessage", UPNPUtility.ExternalAddress.ToString(), UPNPUtility.ExternalPort.ToString()));
								Main.QueueMainThreadAction(new Action(UPNPUtility.DisplayPortMessage));
							}
							else
							{
								if (UPNPUtility.TCPMappingInUse != null)
								{
									UPNPUtility.Device.DeletePortMapAsync(UPNPUtility.TCPMappingInUse).Wait();
								}
								if (UPNPUtility.UDPMappingInUse != null)
								{
									UPNPUtility.Device.DeletePortMapAsync(UPNPUtility.UDPMappingInUse).Wait();
								}
								UPNPUtility.TCPMappingInUse = null;
								UPNPUtility.UDPMappingInUse = null;
							}
						}
						if (!UPNPUtility.PortMapped)
						{
							UPNPUtility.ExternalPort = port;
							bool flag = true;
							while (flag)
							{
								flag = false;
								if (result != null)
								{
									foreach (Mapping mapping3 in result)
									{
										if (UPNPUtility.ExternalPort == mapping3.PublicPort && mapping3.Protocol == Protocol.Tcp)
										{
											flag = true;
											UPNPUtility.ExternalPort++;
											break;
										}
										if (UPNPUtility.ExternalPort == mapping3.PublicPort && mapping3.Protocol == Protocol.Udp)
										{
											flag = true;
											UPNPUtility.ExternalPort++;
											break;
										}
									}
								}
							}
							try
							{
								UPNPUtility.TCPMappingInUse = new Mapping(Protocol.Tcp, port, UPNPUtility.ExternalPort, "Terraria");
								UPNPUtility.Device.CreatePortMapAsync(UPNPUtility.TCPMappingInUse).Wait();
							}
							catch
							{
								UPNPUtility.TCPMappingInUse = null;
							}
							try
							{
								UPNPUtility.UDPMappingInUse = new Mapping(Protocol.Udp, port, UPNPUtility.ExternalPort, "Terraria");
								UPNPUtility.Device.CreatePortMapAsync(UPNPUtility.UDPMappingInUse).Wait();
							}
							catch
							{
								UPNPUtility.UDPMappingInUse = null;
							}
							if (UPNPUtility.TCPMappingInUse != null && UPNPUtility.UDPMappingInUse != null)
							{
								UPNPUtility.PortMapped = true;
								UPNPUtility.ExternalAddress = ip;
								UPNPUtility.ExternalPort = UPNPUtility.TCPMappingInUse.PublicPort;
								Console.WriteLine(Language.GetTextValue("Crossplay.UPNPMessage", UPNPUtility.ExternalAddress.ToString(), UPNPUtility.ExternalPort.ToString()));
								Main.QueueMainThreadAction(new Action(UPNPUtility.DisplayPortMessage));
							}
						}
						if (!UPNPUtility.PortMapped)
						{
							UPNPUtility.PortMappedFailed = true;
							Console.WriteLine(Language.GetTextValue("Crossplay.UPNPFailedMessage"));
							Main.QueueMainThreadAction(new Action(UPNPUtility.DisplayPortMessage));
						}
					});
				}
			});
			return;
		}
		if (!UPNPUtility.PortMapped)
		{
			UPNPUtility.PortMappedFailed = true;
			Console.WriteLine(Language.GetTextValue("Crossplay.UPNPFailedMessage"));
			Main.QueueMainThreadAction(new Action(UPNPUtility.DisplayPortMessage));
		}
	}

	// Token: 0x06000077 RID: 119 RVA: 0x000040E8 File Offset: 0x000022E8
	public static void ClosePort()
	{
		UPNPUtility.ClosePortInternal();
	}

	// Token: 0x06000078 RID: 120 RVA: 0x000040E8 File Offset: 0x000022E8
	public static void ClosePortThread()
	{
		UPNPUtility.ClosePortInternal();
	}

	// Token: 0x06000079 RID: 121 RVA: 0x000040F0 File Offset: 0x000022F0
	public static void ClosePortInternal()
	{
		UPNPUtility.AnnoucePortPending = false;
		if (UPNPUtility.PortMapped && UPNPUtility.Device != null)
		{
			UPNPUtility.PortMapped = false;
			if (UPNPUtility.TCPMappingInUse != null)
			{
				UPNPUtility.Device.DeletePortMapAsync(UPNPUtility.TCPMappingInUse).Wait();
				UPNPUtility.TCPMappingInUse = null;
			}
			if (UPNPUtility.UDPMappingInUse != null)
			{
				UPNPUtility.Device.DeletePortMapAsync(UPNPUtility.UDPMappingInUse).Wait();
				UPNPUtility.UDPMappingInUse = null;
			}
		}
		UPNPUtility.PortMappedFailed = false;
		UPNPUtility.CurrentState = UPNPUtility.State.None;
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00004168 File Offset: 0x00002368
	public static List<IPAddress> LocalAdresses()
	{
		UPNPUtility.RefreshAddresses.Clear();
		if (UPNPUtility.NetworkInterfaces != null)
		{
			foreach (NetworkInterface networkInterface in UPNPUtility.NetworkInterfaces)
			{
				IPInterfaceProperties ipproperties = networkInterface.GetIPProperties();
				if ((networkInterface.NetworkInterfaceType == NetworkInterfaceType.Ethernet || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) && (networkInterface.OperationalStatus == OperationalStatus.Up || networkInterface.OperationalStatus == OperationalStatus.Unknown) && !networkInterface.Description.ToLower().Contains("virtual") && !networkInterface.Description.ToLower().Contains("pseudo"))
				{
					foreach (IPAddressInformation ipaddressInformation in ipproperties.UnicastAddresses)
					{
						if ((ipaddressInformation.Address.AddressFamily == AddressFamily.InterNetwork || ipaddressInformation.Address.AddressFamily == AddressFamily.InterNetworkV6) && !IPAddress.IsLoopback(ipaddressInformation.Address))
						{
							UPNPUtility.RefreshAddresses.Add(ipaddressInformation.Address);
						}
					}
				}
			}
		}
		return UPNPUtility.RefreshAddresses;
	}

	// Token: 0x0600007B RID: 123 RVA: 0x0000428C File Offset: 0x0000248C
	public static void Reset()
	{
		UPNPUtility.CurrentState = UPNPUtility.State.None;
	}

	// Token: 0x04000053 RID: 83
	public static volatile UPNPUtility.State CurrentState = UPNPUtility.State.None;

	// Token: 0x04000054 RID: 84
	private static NatDevice Device;

	// Token: 0x04000055 RID: 85
	private static IPAddress DeviceLocalIP;

	// Token: 0x04000056 RID: 86
	public static bool PortMapped;

	// Token: 0x04000057 RID: 87
	public static bool PortMappedFailed;

	// Token: 0x04000058 RID: 88
	private static DateTime DeviceCheckTime;

	// Token: 0x04000059 RID: 89
	public static IPAddress ExternalAddress;

	// Token: 0x0400005A RID: 90
	public static int ExternalPort;

	// Token: 0x0400005B RID: 91
	private static Mapping TCPMappingInUse = null;

	// Token: 0x0400005C RID: 92
	private static Mapping UDPMappingInUse = null;

	// Token: 0x0400005D RID: 93
	private static int RequestedPort = -1;

	// Token: 0x0400005E RID: 94
	private static List<IPAddress> RefreshAddresses = new List<IPAddress>();

	// Token: 0x0400005F RID: 95
	private static List<IPAddress> CachedAddresses = new List<IPAddress>();

	// Token: 0x04000060 RID: 96
	public static NetworkInterface[] NetworkInterfaces = null;

	// Token: 0x04000061 RID: 97
	public static bool AnnoucePortPending;

	// Token: 0x04000062 RID: 98
	public static bool HasAnnoucedPort;

	// Token: 0x02000017 RID: 23
	public enum State
	{
		// Token: 0x04000064 RID: 100
		None,
		// Token: 0x04000065 RID: 101
		RefreshingDevice,
		// Token: 0x04000066 RID: 102
		Available,
		// Token: 0x04000067 RID: 103
		Unavailable
	}
}
