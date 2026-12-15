using System;
using System.Drawing;
using SDL3;

namespace System.Windows.Forms
{
	// Token: 0x02000003 RID: 3
	public class Form : Control
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002246 File Offset: 0x00000446
		public Form(IntPtr handle)
		{
			this.window = handle;
			this.handle = SDL.SDL_GetPointerProperty(SDL.SDL_GetWindowProperties(handle), "SDL.window.win32.hwnd", IntPtr.Zero);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002270 File Offset: 0x00000470
		public Form(IntPtr handle, IntPtr hwnd)
		{
			this.window = handle;
			this.handle = hwnd;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002286 File Offset: 0x00000486
		public static bool operator ==(Form form1, Form form2)
		{
			return form1.handle == form2.handle;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002299 File Offset: 0x00000499
		public static bool operator !=(Form form1, Form form2)
		{
			return form1.handle != form2.handle;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000022AC File Offset: 0x000004AC
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000022DC File Offset: 0x000004DC
		public FormBorderStyle FormBorderStyle
		{
			get
			{
				SDL.SDL_WindowFlags sdl_WindowFlags = SDL.SDL_GetWindowFlags(this.window);
				if ((sdl_WindowFlags & SDL.SDL_WindowFlags.SDL_WINDOW_RESIZABLE) != (SDL.SDL_WindowFlags)0UL)
				{
					return FormBorderStyle.Sizable;
				}
				if ((sdl_WindowFlags & SDL.SDL_WindowFlags.SDL_WINDOW_BORDERLESS) != (SDL.SDL_WindowFlags)0UL)
				{
					return FormBorderStyle.None;
				}
				throw new NotImplementedException();
			}
			set
			{
				if (value == FormBorderStyle.None)
				{
					SDL.SDL_SetWindowBordered(this.window, false);
					return;
				}
				if (value == FormBorderStyle.Sizable)
				{
					SDL.SDL_SetWindowBordered(this.window, true);
					return;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002310 File Offset: 0x00000510
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000233F File Offset: 0x0000053F
		public FormWindowState WindowState
		{
			get
			{
				SDL.SDL_WindowFlags sdl_WindowFlags = SDL.SDL_GetWindowFlags(this.window);
				if ((sdl_WindowFlags & SDL.SDL_WindowFlags.SDL_WINDOW_MAXIMIZED) != (SDL.SDL_WindowFlags)0UL)
				{
					return FormWindowState.Maximized;
				}
				if ((sdl_WindowFlags & SDL.SDL_WindowFlags.SDL_WINDOW_MINIMIZED) != (SDL.SDL_WindowFlags)0UL)
				{
					return FormWindowState.Minimized;
				}
				return FormWindowState.Normal;
			}
			set
			{
				if (value == FormWindowState.Maximized)
				{
					SDL.SDL_MaximizeWindow(this.window);
					return;
				}
				if (value == FormWindowState.Minimized)
				{
					SDL.SDL_MinimizeWindow(this.window);
					return;
				}
				if (value == FormWindowState.Normal)
				{
					SDL.SDL_RestoreWindow(this.window);
					return;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002378 File Offset: 0x00000578
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000023B4 File Offset: 0x000005B4
		public Point Location
		{
			get
			{
				int num;
				int num2;
				int num3;
				int num4;
				SDL.SDL_GetWindowBordersSize(this.window, out num, out num2, out num3, out num4);
				int num5;
				int num6;
				SDL.SDL_GetWindowPosition(this.window, out num5, out num6);
				return new Point(num5 - num2, num6 - num);
			}
			set
			{
				int num;
				int num2;
				int num3;
				int num4;
				SDL.SDL_GetWindowBordersSize(this.window, out num, out num2, out num3, out num4);
				SDL.SDL_SetWindowPosition(this.window, value.X + num2, value.Y + num);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000023F4 File Offset: 0x000005F4
		public Size ClientSize
		{
			get
			{
				int width;
				int height;
				SDL.SDL_GetWindowSize(this.window, out width, out height);
				return new Size(width, height);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002418 File Offset: 0x00000618
		public void Activate()
		{
			SDL.SDL_RaiseWindow(this.window);
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002426 File Offset: 0x00000626
		public static Form ActiveForm
		{
			get
			{
				return new Form(IntPtr.Zero, UnsafeNativeMethods.GetForegroundWindow());
			}
		}
	}
}
