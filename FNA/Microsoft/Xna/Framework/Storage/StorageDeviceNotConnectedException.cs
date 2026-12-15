using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Storage
{
	// Token: 0x0200003E RID: 62
	public class StorageDeviceNotConnectedException : ExternalException
	{
		// Token: 0x06000E77 RID: 3703 RVA: 0x0001FA98 File Offset: 0x0001DC98
		public StorageDeviceNotConnectedException()
		{
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x0001FAA0 File Offset: 0x0001DCA0
		public StorageDeviceNotConnectedException(string message) : base(message)
		{
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x0001FAA9 File Offset: 0x0001DCA9
		public StorageDeviceNotConnectedException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
