using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000104 RID: 260
	public class ContentLoadException : Exception
	{
		// Token: 0x060016E6 RID: 5862 RVA: 0x00038691 File Offset: 0x00036891
		public ContentLoadException()
		{
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x00038699 File Offset: 0x00036899
		public ContentLoadException(string message) : base(message)
		{
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x000386A2 File Offset: 0x000368A2
		public ContentLoadException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
