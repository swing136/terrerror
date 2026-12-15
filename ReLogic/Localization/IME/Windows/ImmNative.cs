using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ReLogic.Localization.IME.Windows
{
	// Token: 0x0200001B RID: 27
	internal static class ImmNative
	{
		// Token: 0x060000A4 RID: 164
		[DllImport("user32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		[return: MarshalAs(UnmanagedType.I1)]
		public static extern bool TranslateMessage(ref Message message);

		// Token: 0x060000A5 RID: 165
		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr GetForegroundWindow();
	}
}
