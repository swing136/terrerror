using System;
using System.Diagnostics;
using Terraria.Net.Sockets;
using Terraria.Testing;

namespace Terraria.Net
{
	// Token: 0x02000361 RID: 865
	public class Ping
	{
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x00540EE9 File Offset: 0x0053F0E9
		// (set) Token: 0x060026C6 RID: 9926 RVA: 0x00540EF0 File Offset: 0x0053F0F0
		public static int CurrentPing { get; private set; }

		// Token: 0x060026C7 RID: 9927 RVA: 0x00540EF8 File Offset: 0x0053F0F8
		public static void Reset()
		{
			Ping.CurrentPing = 0;
			Ping._stopwatch.Restart();
			Ping._waitingForResponse = false;
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x00540F10 File Offset: 0x0053F110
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

		// Token: 0x060026C9 RID: 9929 RVA: 0x00540F90 File Offset: 0x0053F190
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

		// Token: 0x04001EF7 RID: 7927
		private static Stopwatch _stopwatch = new Stopwatch();

		// Token: 0x04001EF8 RID: 7928
		private static bool _waitingForResponse;
	}
}
