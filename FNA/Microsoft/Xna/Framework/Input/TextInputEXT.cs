using System;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x0200006C RID: 108
	public static class TextInputEXT
	{
		// Token: 0x1400001D RID: 29
		// (add) Token: 0x0600109F RID: 4255 RVA: 0x00023B7C File Offset: 0x00021D7C
		// (remove) Token: 0x060010A0 RID: 4256 RVA: 0x00023BB0 File Offset: 0x00021DB0
		public static event Action<char> TextInput;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060010A1 RID: 4257 RVA: 0x00023BE4 File Offset: 0x00021DE4
		// (remove) Token: 0x060010A2 RID: 4258 RVA: 0x00023C18 File Offset: 0x00021E18
		public static event Action<string, int, int> TextEditing;

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x00023C4B File Offset: 0x00021E4B
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x00023C52 File Offset: 0x00021E52
		public static IntPtr WindowHandle { get; set; }

		// Token: 0x060010A5 RID: 4261 RVA: 0x00023C5A File Offset: 0x00021E5A
		public static bool IsTextInputActive()
		{
			return FNAPlatform.IsTextInputActive(TextInputEXT.WindowHandle);
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00023C6B File Offset: 0x00021E6B
		public static bool IsScreenKeyboardShown()
		{
			return FNAPlatform.IsScreenKeyboardShown(TextInputEXT.WindowHandle);
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00023C7C File Offset: 0x00021E7C
		public static bool IsScreenKeyboardShown(IntPtr window)
		{
			return FNAPlatform.IsScreenKeyboardShown(window);
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x00023C89 File Offset: 0x00021E89
		public static void StartTextInput()
		{
			FNAPlatform.StartTextInput(TextInputEXT.WindowHandle);
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x00023C9A File Offset: 0x00021E9A
		public static void StopTextInput()
		{
			FNAPlatform.StopTextInput(TextInputEXT.WindowHandle);
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x00023CAB File Offset: 0x00021EAB
		public static void SetInputRectangle(Rectangle rectangle)
		{
			FNAPlatform.SetTextInputRectangle(TextInputEXT.WindowHandle, rectangle);
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x00023CBD File Offset: 0x00021EBD
		internal static void OnTextInput(char c)
		{
			if (TextInputEXT.TextInput != null)
			{
				TextInputEXT.TextInput(c);
			}
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x00023CD1 File Offset: 0x00021ED1
		internal static void OnTextEditing(string text, int start, int length)
		{
			if (TextInputEXT.TextEditing != null)
			{
				TextInputEXT.TextEditing(text, start, length);
			}
		}
	}
}
