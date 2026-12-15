using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x02000154 RID: 340
	[Serializable]
	public sealed class InstancePlayLimitException : ExternalException
	{
		// Token: 0x0600182A RID: 6186 RVA: 0x0003E538 File Offset: 0x0003C738
		public InstancePlayLimitException()
		{
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x0003E540 File Offset: 0x0003C740
		public InstancePlayLimitException(string message) : base(message)
		{
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x0003E549 File Offset: 0x0003C749
		public InstancePlayLimitException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
