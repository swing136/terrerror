using System;
using System.Text;

namespace ReLogic.Text
{
	// Token: 0x02000007 RID: 7
	internal static class StringBuilderExtension
	{
		// Token: 0x0600001F RID: 31 RVA: 0x0000233D File Offset: 0x0000053D
		internal static bool IsEmpty(this StringBuilder stringBuilder)
		{
			return stringBuilder.Length == 0;
		}
	}
}
