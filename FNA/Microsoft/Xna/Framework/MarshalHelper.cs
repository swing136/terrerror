using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000038 RID: 56
	internal static class MarshalHelper
	{
		// Token: 0x06000D54 RID: 3412 RVA: 0x0001AEB3 File Offset: 0x000190B3
		internal static int SizeOf<T>()
		{
			return Marshal.SizeOf(typeof(T));
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0001AEC4 File Offset: 0x000190C4
		internal static string PtrToInternedStringAnsi(IntPtr ptr)
		{
			string text = Marshal.PtrToStringAnsi(ptr);
			if (text != null)
			{
				text = string.Intern(text);
			}
			return text;
		}
	}
}
