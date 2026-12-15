using System;
using System.Runtime.InteropServices;

namespace ReLogic.OS.Windows
{
	// Token: 0x0200000C RID: 12
	internal static class NativeMethods
	{
		// Token: 0x06000040 RID: 64
		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

		// Token: 0x06000041 RID: 65
		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr DefWindowProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
	}
}
