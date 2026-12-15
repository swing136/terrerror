using System;
using System.Drawing;
using System.Runtime.InteropServices;
using SDL3;

namespace System.Windows.Forms
{
	// Token: 0x02000002 RID: 2
	public class Control
	{
		// Token: 0x17000001 RID: 1
		// (set) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public virtual Size MinimumSize
		{
			set
			{
				int num;
				int num2;
				int num3;
				int num4;
				SDL.SDL_GetWindowBordersSize(this.window, out num, out num2, out num3, out num4);
				SDL.SDL_SetWindowMinimumSize(this.window, value.Width - num2 - num4, value.Height - num - num3);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002094 File Offset: 0x00000294
		// (set) Token: 0x06000003 RID: 3 RVA: 0x000020CC File Offset: 0x000002CC
		public int Width
		{
			get
			{
				int num;
				int num2;
				int num3;
				int num4;
				SDL.SDL_GetWindowBordersSize(this.window, out num, out num2, out num3, out num4);
				int num5;
				SDL.SDL_GetWindowSize(this.window, out num5, out num3);
				return num5 + num2 + num4;
			}
			set
			{
				int num;
				int h;
				SDL.SDL_GetWindowSize(this.window, out num, out h);
				int num2;
				int num3;
				int num4;
				SDL.SDL_GetWindowBordersSize(this.window, out num, out num2, out num3, out num4);
				SDL.SDL_SetWindowSize(this.window, value - num2 - num4, h);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002110 File Offset: 0x00000310
		// (set) Token: 0x06000005 RID: 5 RVA: 0x00002148 File Offset: 0x00000348
		public int Height
		{
			get
			{
				int num;
				int num2;
				int num3;
				int num4;
				SDL.SDL_GetWindowBordersSize(this.window, out num, out num2, out num3, out num4);
				int num5;
				SDL.SDL_GetWindowSize(this.window, out num4, out num5);
				return num5 + num + num3;
			}
			set
			{
				int w;
				int num;
				SDL.SDL_GetWindowSize(this.window, out w, out num);
				int num2;
				int num3;
				int num4;
				SDL.SDL_GetWindowBordersSize(this.window, out num2, out num, out num3, out num4);
				SDL.SDL_SetWindowSize(this.window, w, value - num2 - num3);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x0000218C File Offset: 0x0000038C
		public Rectangle Bounds
		{
			get
			{
				int num;
				int num2;
				SDL.SDL_GetWindowPosition(this.window, out num, out num2);
				int num3;
				int num4;
				int num5;
				int num6;
				SDL.SDL_GetWindowBordersSize(this.window, out num3, out num4, out num5, out num6);
				int num7;
				int num8;
				SDL.SDL_GetWindowSize(this.window, out num7, out num8);
				return new Rectangle(num - num4, num2 - num3, num7 + num4 + num6, num8 + num3 + num5);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021E6 File Offset: 0x000003E6
		public void SendToBack()
		{
			SafeNativeMethods.SetWindowPos(new HandleRef(this.window, this.handle), NativeMethods.HWND_BOTTOM, 0, 0, 0, 0, 3);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000220E File Offset: 0x0000040E
		public void BringToFront()
		{
			SafeNativeMethods.SetWindowPos(new HandleRef(this.window, this.handle), NativeMethods.HWND_TOP, 0, 0, 0, 0, 3);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002236 File Offset: 0x00000436
		public static Control FromHandle(IntPtr handle)
		{
			return new Form(handle);
		}

		// Token: 0x04000001 RID: 1
		private protected IntPtr window;

		// Token: 0x04000002 RID: 2
		private protected IntPtr handle;
	}
}
