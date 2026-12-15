using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200007B RID: 123
	[Serializable]
	public sealed class DeviceNotResetException : Exception
	{
		// Token: 0x06001105 RID: 4357 RVA: 0x00024BB1 File Offset: 0x00022DB1
		public DeviceNotResetException()
		{
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x00024BB9 File Offset: 0x00022DB9
		public DeviceNotResetException(string message) : base(message)
		{
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x00024BC2 File Offset: 0x00022DC2
		public DeviceNotResetException(string message, Exception inner) : base(message, inner)
		{
		}
	}
}
