using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000006 RID: 6
	internal static class UnsafeNativeMethods
	{
		// Token: 0x0600001A RID: 26
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr GetForegroundWindow();
	}
}
