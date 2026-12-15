using System;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x0200006A RID: 106
	public static class Mouse
	{
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x00023793 File Offset: 0x00021993
		// (set) Token: 0x06001082 RID: 4226 RVA: 0x0002379A File Offset: 0x0002199A
		public static IntPtr WindowHandle { get; set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x000237A2 File Offset: 0x000219A2
		// (set) Token: 0x06001084 RID: 4228 RVA: 0x000237B3 File Offset: 0x000219B3
		public static bool IsRelativeMouseModeEXT
		{
			get
			{
				return FNAPlatform.GetRelativeMouseMode(Mouse.WindowHandle);
			}
			set
			{
				FNAPlatform.SetRelativeMouseMode(Mouse.WindowHandle, value);
			}
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x000237C8 File Offset: 0x000219C8
		public static MouseState GetState()
		{
			int num;
			int num2;
			ButtonState leftButton;
			ButtonState middleButton;
			ButtonState rightButton;
			ButtonState xButton;
			ButtonState xButton2;
			FNAPlatform.GetMouseState(Mouse.WindowHandle, out num, out num2, out leftButton, out middleButton, out rightButton, out xButton, out xButton2);
			num = (int)((double)num * (double)Mouse.INTERNAL_BackBufferWidth / (double)Mouse.INTERNAL_WindowWidth);
			num2 = (int)((double)num2 * (double)Mouse.INTERNAL_BackBufferHeight / (double)Mouse.INTERNAL_WindowHeight);
			return new MouseState(num, num2, Mouse.INTERNAL_MouseWheel, leftButton, middleButton, rightButton, xButton, xButton2);
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x0002382C File Offset: 0x00021A2C
		public static void SetPosition(int x, int y)
		{
			if (Mouse.IsRelativeMouseModeEXT)
			{
				return;
			}
			x = (int)((double)x * (double)Mouse.INTERNAL_WindowWidth / (double)Mouse.INTERNAL_BackBufferWidth);
			y = (int)((double)y * (double)Mouse.INTERNAL_WindowHeight / (double)Mouse.INTERNAL_BackBufferHeight);
			FNAPlatform.SetMousePosition(Mouse.WindowHandle, x, y);
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x00023878 File Offset: 0x00021A78
		internal static void INTERNAL_onClicked(int button)
		{
			if (Mouse.ClickedEXT != null)
			{
				Mouse.ClickedEXT(button);
			}
		}

		// Token: 0x04000761 RID: 1889
		internal static int INTERNAL_WindowWidth = GraphicsDeviceManager.DefaultBackBufferWidth;

		// Token: 0x04000762 RID: 1890
		internal static int INTERNAL_WindowHeight = GraphicsDeviceManager.DefaultBackBufferHeight;

		// Token: 0x04000763 RID: 1891
		internal static int INTERNAL_BackBufferWidth = GraphicsDeviceManager.DefaultBackBufferWidth;

		// Token: 0x04000764 RID: 1892
		internal static int INTERNAL_BackBufferHeight = GraphicsDeviceManager.DefaultBackBufferHeight;

		// Token: 0x04000765 RID: 1893
		internal static int INTERNAL_MouseWheel = 0;

		// Token: 0x04000766 RID: 1894
		public static Action<int> ClickedEXT;
	}
}
