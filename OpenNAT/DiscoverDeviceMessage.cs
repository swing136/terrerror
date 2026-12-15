using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace Open.Nat
{
	// Token: 0x0200001A RID: 26
	internal static class DiscoverDeviceMessage
	{
		// Token: 0x0600009A RID: 154 RVA: 0x00003F10 File Offset: 0x00002110
		public static string Encode(string serviceType, IPAddress address)
		{
			string str = string.Format((address.AddressFamily == AddressFamily.InterNetwork) ? "{0}" : "[{0}]", address);
			string format = "M-SEARCH * HTTP/1.1\r\nHOST: " + str + ":1900\r\nMAN: \"ssdp:discover\"\r\nMX: 3\r\nST: urn:schemas-upnp-org:service:{0}\r\n\r\n";
			return string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				serviceType
			});
		}
	}
}
