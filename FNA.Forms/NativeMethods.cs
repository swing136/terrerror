using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000005 RID: 5
	internal static class NativeMethods
	{
		// Token: 0x04000003 RID: 3
		public static HandleRef HWND_TOP = new HandleRef(null, (IntPtr)0);

		// Token: 0x04000004 RID: 4
		public static HandleRef HWND_BOTTOM = new HandleRef(null, (IntPtr)1);
	}
}
