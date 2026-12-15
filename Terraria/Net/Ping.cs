using System;
using System.Diagnostics;
using Terraria.Net.Sockets;
using Terraria.Testing;

namespace Terraria.Net
{
	// Token: 0x02000374 RID: 884
	public class Ping
	{
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x0600287F RID: 10367 RVA: 0x0055C6D0 File Offset: 0x0055A8D0
		// (set) Token: 0x06002880 RID: 10368 RVA: 0x0055C6D7 File Offset: 0x0055A8D7
		public static int CurrentPing { get; private set; }

		// Token: 0x06002881 RID: 10369 RVA: 0x0055C6DF File Offset: 0x0055A8DF
		public static void Reset()
		{
			Ping.CurrentPing = 0;
			Ping._stopwatch.Restart();
			Ping._waitingForResponse = false;
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x0055C6F8 File Offset: 0x0055A8F8
		public static void Update()
		{
			if (Ping._waitingForResponse)
			{
				Ping.CurrentPing = Math.Max(Ping.CurrentPing, (int)Ping._stopwatch.ElapsedMilliseconds);
				return;
			}
			if (Ping._stopwatch.ElapsedMilliseconds >= 250L && (Main.showFrameRate || DebugOptions.Shared_ServerPing > 0))
			{
				NetMessage.SendData(154, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				Ping._waitingForResponse = true;
				Ping._stopwatch.Restart();
			}
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x0055C778 File Offset: 0x0055A978
		internal static void PingRecieved()
		{
			Ping.CurrentPing = (int)Ping._stopwatch.ElapsedMilliseconds;
			Ping._waitingForResponse = false;
			if (DebugOptions.Shared_ServerPing > 0)
			{
				int num = (DebugOptions.Shared_ServerPing - Ping.CurrentPing) / 2;
				num /= 5;
				DebugNetworkStream.Latency = (uint)Utils.Clamp<long>((long)((ulong)DebugNetworkStream.Latency + (ulong)((long)num)), 0L, 5000L);
			}
		}

		// Token: 0x04002031 RID: 8241
		private static Stopwatch _stopwatch = new Stopwatch();

		// Token: 0x04002032 RID: 8242
		private static bool _waitingForResponse;
	}
}
