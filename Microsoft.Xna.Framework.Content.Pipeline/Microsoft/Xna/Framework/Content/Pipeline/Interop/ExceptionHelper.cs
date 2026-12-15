using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000003 RID: 3
	internal class ExceptionHelper
	{
		// Token: 0x06000068 RID: 104 RVA: 0x0000A700 File Offset: 0x00009B00
		private ExceptionHelper()
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00001AF8 File Offset: 0x00000EF8
		public static Exception GetExceptionFromResult(int result)
		{
			return new Exception(InternalHelper.GetErrorString(result));
		}
	}
}
