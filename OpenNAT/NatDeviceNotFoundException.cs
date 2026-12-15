using System;
using System.Runtime.Serialization;

namespace Open.Nat
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class NatDeviceNotFoundException : Exception
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00002CBF File Offset: 0x00000EBF
		public NatDeviceNotFoundException()
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002CC7 File Offset: 0x00000EC7
		public NatDeviceNotFoundException(string message) : base(message)
		{
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002CD0 File Offset: 0x00000ED0
		public NatDeviceNotFoundException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002CDA File Offset: 0x00000EDA
		protected NatDeviceNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
