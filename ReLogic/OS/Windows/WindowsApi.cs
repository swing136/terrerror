using System;
using System.Runtime.InteropServices;

namespace ReLogic.OS.Windows
{
	// Token: 0x0200000D RID: 13
	internal static class WindowsApi
	{
		// Token: 0x06000042 RID: 66
		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr CallWindowProc(IntPtr lpPrevWndFunc, IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x06000043 RID: 67
		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
	}
}
