using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000005 RID: 5
	internal static class RefDeviceCache
	{
		// Token: 0x06000070 RID: 112 RVA: 0x0000A3D0 File Offset: 0x000097D0
		public static void Initialize()
		{
			RefDeviceCache.cacheEnabled = true;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000A3E8 File Offset: 0x000097E8
		public static void Shutdown()
		{
			RefDeviceCache.cacheEnabled = false;
			if (RefDeviceCache.cachedDevice != null)
			{
				IDisposable disposable = RefDeviceCache.cachedDevice;
				if (disposable != null)
				{
					disposable.Dispose();
				}
				RefDeviceCache.cachedDevice = null;
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000A41C File Offset: 0x0000981C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool CacheEnabled()
		{
			return RefDeviceCache.cacheEnabled;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000A66C File Offset: 0x00009A6C
		public unsafe static IDirect3DDevice9* GetCachedDevice()
		{
			if (RefDeviceCache.cachedDevice != null)
			{
				IDirect3DDevice9* ptr = RefDeviceCache.cachedDevice.D3DDevice();
				if (!calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr, *(*(int*)ptr + 12)))
				{
					goto IL_56;
				}
			}
			try
			{
				RefDeviceCache.cacheEnabled = false;
				if (RefDeviceCache.cachedDevice != null)
				{
					RefDevice refDevice = RefDeviceCache.cachedDevice;
					if (refDevice != null)
					{
						((IDisposable)refDevice).Dispose();
					}
					RefDeviceCache.cachedDevice = null;
				}
				RefDeviceCache.cachedDevice = new RefDevice();
			}
			finally
			{
				RefDeviceCache.cacheEnabled = true;
			}
			IL_56:
			return RefDeviceCache.cachedDevice.D3DDevice();
		}

		// Token: 0x0400006F RID: 111
		private static bool cacheEnabled;

		// Token: 0x04000070 RID: 112
		private static RefDevice cachedDevice = null;
	}
}
