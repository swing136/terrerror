using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000A8 RID: 168
	[Serializable]
	public sealed class NoSuitableGraphicsDeviceException : Exception
	{
		// Token: 0x060013F0 RID: 5104 RVA: 0x0002EB98 File Offset: 0x0002CD98
		public NoSuitableGraphicsDeviceException()
		{
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x0002EBA0 File Offset: 0x0002CDA0
		public NoSuitableGraphicsDeviceException(string message) : base(message)
		{
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x0002EBA9 File Offset: 0x0002CDA9
		public NoSuitableGraphicsDeviceException(string message, Exception inner) : base(message, inner)
		{
		}
	}
}
