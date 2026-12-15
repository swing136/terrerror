using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Open.Nat
{
	// Token: 0x02000014 RID: 20
	public class NatDiscoverer
	{
		// Token: 0x0600007E RID: 126 RVA: 0x000033A4 File Offset: 0x000015A4
		public Task<NatDevice> DiscoverDeviceAsync()
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			cancellationTokenSource.CancelAfter(3000);
			return this.DiscoverDeviceAsync(PortMapper.Pmp | PortMapper.Upnp, cancellationTokenSource);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000033CC File Offset: 0x000015CC
		public Task<NatDevice> DiscoverDeviceAsync(PortMapper portMapper, CancellationTokenSource cancellationTokenSource)
		{
			Guard.IsTrue(portMapper.HasFlag(PortMapper.Upnp) || portMapper.HasFlag(PortMapper.Pmp), "portMapper");
			Guard.IsNotNull(cancellationTokenSource, "cancellationTokenSource");
			return this.DiscoverAsync(portMapper, true, cancellationTokenSource).ContinueWith<NatDevice>(delegate(Task<IEnumerable<NatDevice>> task)
			{
				IEnumerable<NatDevice> result = task.Result;
				NatDevice natDevice = null;
				if (result.Any<NatDevice>())
				{
					foreach (NatDevice natDevice2 in result)
					{
						if (natDevice2.LocalAddress.AddressFamily == AddressFamily.InterNetwork)
						{
							natDevice = natDevice2;
							break;
						}
					}
					if (natDevice == null)
					{
						natDevice = result.FirstOrDefault<NatDevice>();
					}
				}
				if (natDevice == null)
				{
					NatDiscoverer.TraceSource.LogInfo("Device not found. Common reasons:", new object[0]);
					NatDiscoverer.TraceSource.LogInfo("\t* No device is present or,", new object[0]);
					NatDiscoverer.TraceSource.LogInfo("\t* Upnp is disabled in the router or", new object[0]);
					NatDiscoverer.TraceSource.LogInfo("\t* Antivirus software is filtering SSDP (discovery protocol).", new object[0]);
					throw new NatDeviceNotFoundException();
				}
				return natDevice;
			});
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003444 File Offset: 0x00001644
		public Task<IEnumerable<NatDevice>> DiscoverDevicesAsync(PortMapper portMapper, CancellationTokenSource cancellationTokenSource)
		{
			Guard.IsTrue(portMapper.HasFlag(PortMapper.Upnp) || portMapper.HasFlag(PortMapper.Pmp), "portMapper");
			Guard.IsNotNull(cancellationTokenSource, "cancellationTokenSource");
			return this.DiscoverAsync(portMapper, false, cancellationTokenSource).ContinueWith<IEnumerable<NatDevice>>((Task<IEnumerable<NatDevice>> t) => t.Result.ToArray<NatDevice>());
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000034BC File Offset: 0x000016BC
		private Task<IEnumerable<NatDevice>> DiscoverAsync(PortMapper portMapper, bool onlyOne, CancellationTokenSource cts)
		{
			NatDiscoverer.TraceSource.LogInfo("Start Discovery", new object[0]);
			List<Task<IEnumerable<NatDevice>>> searcherTasks = new List<Task<IEnumerable<NatDevice>>>();
			if (portMapper.HasFlag(PortMapper.Upnp))
			{
				UpnpSearcher upnpSearcher = new UpnpSearcher(new IPAddressesProvider());
				UpnpSearcher upnpSearcher2 = upnpSearcher;
				upnpSearcher2.DeviceFound = (EventHandler<DeviceEventArgs>)Delegate.Combine(upnpSearcher2.DeviceFound, new EventHandler<DeviceEventArgs>(delegate(object sender, DeviceEventArgs args)
				{
					if (onlyOne)
					{
						cts.Cancel();
					}
				}));
				searcherTasks.Add(upnpSearcher.Search(cts.Token));
			}
			if (portMapper.HasFlag(PortMapper.Pmp))
			{
				PmpSearcher pmpSearcher = new PmpSearcher(new IPAddressesProvider());
				PmpSearcher pmpSearcher2 = pmpSearcher;
				pmpSearcher2.DeviceFound = (EventHandler<DeviceEventArgs>)Delegate.Combine(pmpSearcher2.DeviceFound, new EventHandler<DeviceEventArgs>(delegate(object sender, DeviceEventArgs args)
				{
					if (onlyOne)
					{
						cts.Cancel();
					}
				}));
				searcherTasks.Add(pmpSearcher.Search(cts.Token));
			}
			Task[] tasks = searcherTasks.ToArray();
			return TaskExtension.WhenAll(tasks).ContinueWith<IEnumerable<NatDevice>>(delegate(Task t)
			{
				NatDiscoverer.TraceSource.LogInfo("Stop Discovery", new object[0]);
				IEnumerable<NatDevice> enumerable = searcherTasks.SelectMany((Task<IEnumerable<NatDevice>> x) => x.Result);
				foreach (NatDevice natDevice in enumerable)
				{
					string key = natDevice.ToString();
					NatDevice natDevice2;
					if (NatDiscoverer.Devices.TryGetValue(key, out natDevice2))
					{
						natDevice2.Touch();
					}
					else
					{
						NatDiscoverer.Devices.Add(key, natDevice);
					}
				}
				return enumerable;
			});
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000035D8 File Offset: 0x000017D8
		public static void ReleaseAll()
		{
			foreach (NatDevice natDevice in NatDiscoverer.Devices.Values)
			{
				natDevice.ReleaseAll();
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000362C File Offset: 0x0000182C
		internal static void ReleaseSessionMappings()
		{
			foreach (NatDevice natDevice in NatDiscoverer.Devices.Values)
			{
				natDevice.ReleaseSessionMappings();
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003680 File Offset: 0x00001880
		private static void RenewMappings(object state)
		{
			Task.Factory.StartNew(delegate()
			{
				Task task = null;
				foreach (NatDevice natDevice in NatDiscoverer.Devices.Values)
				{
					NatDevice d = natDevice;
					task = ((task == null) ? natDevice.RenewMappings() : task.ContinueWith<Task>((Task t) => d.RenewMappings()));
				}
			});
		}

		// Token: 0x0400002B RID: 43
		public static readonly TraceSource TraceSource = new TraceSource("Open.NAT");

		// Token: 0x0400002C RID: 44
		private static readonly Dictionary<string, NatDevice> Devices = new Dictionary<string, NatDevice>();

		// Token: 0x0400002D RID: 45
		private static readonly Finalizer Finalizer = new Finalizer();

		// Token: 0x0400002E RID: 46
		internal static readonly Timer RenewTimer = new Timer(new TimerCallback(NatDiscoverer.RenewMappings), null, 5000, 2000);
	}
}
