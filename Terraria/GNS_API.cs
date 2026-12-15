using System;
using System.Runtime.InteropServices;

// Token: 0x02000015 RID: 21
public static class GNS_API
{
	// Token: 0x0600005A RID: 90
	[DllImport("GNS_Wrapper", CallingConvention = CallingConvention.Cdecl)]
	private static extern void GNS_Startup();

	// Token: 0x0600005B RID: 91
	[DllImport("GNS_Wrapper", CallingConvention = CallingConvention.Cdecl)]
	private static extern void GNS_Shutdown();

	// Token: 0x0600005C RID: 92
	[DllImport("GNS_Wrapper", CallingConvention = CallingConvention.Cdecl)]
	private unsafe static extern uint GNS_Recieve(byte* transportBuffer, ref int resultSize, int maxTransportSize);

	// Token: 0x0600005D RID: 93
	[DllImport("GNS_Wrapper", CallingConvention = CallingConvention.Cdecl)]
	private unsafe static extern int GNS_ConnectionEvents(uint* eventBuffer, int maxEventSize);

	// Token: 0x0600005E RID: 94
	[DllImport("GNS_Wrapper", CallingConvention = CallingConvention.Cdecl)]
	private static extern uint GNS_Listen(int port);

	// Token: 0x0600005F RID: 95
	[DllImport("GNS_Wrapper", CallingConvention = CallingConvention.Cdecl)]
	private static extern void GNS_CloseListen(uint socket);

	// Token: 0x06000060 RID: 96
	[DllImport("GNS_Wrapper", CallingConvention = CallingConvention.Cdecl)]
	private static extern uint GNS_ConnectString(string addr);

	// Token: 0x06000061 RID: 97
	[DllImport("GNS_Wrapper", CallingConvention = CallingConvention.Cdecl)]
	private static extern void GNS_CloseSocket(uint socket);

	// Token: 0x06000062 RID: 98
	[DllImport("GNS_Wrapper", CallingConvention = CallingConvention.Cdecl)]
	private unsafe static extern void GNS_SocketSend(uint socket, byte* sendBuffer, int sendAmount);

	// Token: 0x06000063 RID: 99
	[DllImport("GNS_Wrapper", CallingConvention = CallingConvention.Cdecl)]
	private static extern bool GNS_GetSocketAddress(uint socket, IntPtr addressBuffer, int addressBufferSize);

	// Token: 0x06000064 RID: 100 RVA: 0x00003B98 File Offset: 0x00001D98
	public static void Startup()
	{
		object updateLock = GNS_API.UpdateLock;
		lock (updateLock)
		{
			if (!GNS_API.Started)
			{
				GNS_API.Started = true;
				GNS_API.GNS_Startup();
			}
		}
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00003BE4 File Offset: 0x00001DE4
	public static void Shutdown()
	{
		object updateLock = GNS_API.UpdateLock;
		lock (updateLock)
		{
			if (GNS_API.Started)
			{
				GNS_API.Started = false;
				GNS_API.GNS_Shutdown();
			}
		}
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00003C30 File Offset: 0x00001E30
	public unsafe static uint Recieve(byte* transportBuffer, ref int resultSize, int maxTransportSize)
	{
		if (GNS_API.Started)
		{
			return GNS_API.GNS_Recieve(transportBuffer, ref resultSize, maxTransportSize);
		}
		resultSize = 0;
		return 0U;
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00003C46 File Offset: 0x00001E46
	public unsafe static int ConnectionEvents(uint* eventBuffer, int maxEventSize)
	{
		if (GNS_API.Started)
		{
			return GNS_API.GNS_ConnectionEvents(eventBuffer, maxEventSize);
		}
		return 0;
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00003C58 File Offset: 0x00001E58
	public static uint Listen(int port)
	{
		if (GNS_API.Started)
		{
			return GNS_API.GNS_Listen(port);
		}
		return 0U;
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00003C69 File Offset: 0x00001E69
	public static void CloseListen(uint socket)
	{
		if (GNS_API.Started)
		{
			GNS_API.GNS_CloseListen(socket);
		}
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00003C78 File Offset: 0x00001E78
	public static uint ConnectString(string addr)
	{
		if (GNS_API.Started)
		{
			return GNS_API.GNS_ConnectString(addr);
		}
		return 0U;
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00003C89 File Offset: 0x00001E89
	public static void CloseSocket(uint socket)
	{
		if (GNS_API.Started)
		{
			GNS_API.GNS_CloseSocket(socket);
		}
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00003C98 File Offset: 0x00001E98
	public unsafe static void SocketSend(uint socket, byte* sendBuffer, int sendAmount)
	{
		if (GNS_API.Started)
		{
			GNS_API.GNS_SocketSend(socket, sendBuffer, sendAmount);
		}
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00003CAC File Offset: 0x00001EAC
	public unsafe static string GetSocketAddresss(uint socket)
	{
		if (GNS_API.Started)
		{
			byte[] array;
			byte* value;
			if ((array = new byte[64]) == null || array.Length == 0)
			{
				value = null;
			}
			else
			{
				value = &array[0];
			}
			try
			{
				if (GNS_API.GNS_GetSocketAddress(socket, (IntPtr)((void*)value), 64))
				{
					return Marshal.PtrToStringAnsi((IntPtr)((void*)value));
				}
			}
			catch
			{
			}
			array = null;
			return string.Empty;
		}
		return string.Empty;
	}

	// Token: 0x04000051 RID: 81
	public static object UpdateLock = new object();

	// Token: 0x04000052 RID: 82
	public static bool Started;
}
