using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001B1 RID: 433
	[Serializable]
	public class PipelineException : Exception
	{
		// Token: 0x0600095A RID: 2394 RVA: 0x0002DD9C File Offset: 0x0002D19C
		public PipelineException()
		{
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0002DDB0 File Offset: 0x0002D1B0
		public PipelineException(string message) : base(message)
		{
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0002DDC4 File Offset: 0x0002D1C4
		public PipelineException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0002DDDC File Offset: 0x0002D1DC
		public PipelineException(string message, params object[] messageArgs) : base(string.Format(CultureInfo.CurrentCulture, message, messageArgs))
		{
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0002DDFC File Offset: 0x0002D1FC
		protected PipelineException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}
	}
}
