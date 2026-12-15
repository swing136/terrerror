using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200007A RID: 122
	[Serializable]
	public sealed class DeviceLostException : Exception
	{
		// Token: 0x06001102 RID: 4354 RVA: 0x00024B96 File Offset: 0x00022D96
		public DeviceLostException()
		{
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x00024B9E File Offset: 0x00022D9E
		public DeviceLostException(string message) : base(message)
		{
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x00024BA7 File Offset: 0x00022DA7
		public DeviceLostException(string message, Exception inner) : base(message, inner)
		{
		}
	}
}
