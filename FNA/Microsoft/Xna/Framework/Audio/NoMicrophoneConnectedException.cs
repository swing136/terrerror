using System;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x02000158 RID: 344
	[Serializable]
	public sealed class NoMicrophoneConnectedException : Exception
	{
		// Token: 0x06001842 RID: 6210 RVA: 0x0003E797 File Offset: 0x0003C997
		public NoMicrophoneConnectedException()
		{
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x0003E79F File Offset: 0x0003C99F
		public NoMicrophoneConnectedException(string message) : base(message)
		{
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x0003E7A8 File Offset: 0x0003C9A8
		public NoMicrophoneConnectedException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
