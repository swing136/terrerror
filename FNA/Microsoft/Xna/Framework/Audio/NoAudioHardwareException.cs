using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x02000157 RID: 343
	[Serializable]
	public sealed class NoAudioHardwareException : ExternalException
	{
		// Token: 0x0600183F RID: 6207 RVA: 0x0003E77C File Offset: 0x0003C97C
		public NoAudioHardwareException()
		{
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x0003E784 File Offset: 0x0003C984
		public NoAudioHardwareException(string message) : base(message)
		{
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x0003E78D File Offset: 0x0003C98D
		public NoAudioHardwareException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
