using System;
using System.Drawing;
using System.Windows.Forms;
using ReLogic.OS;

namespace Terraria.Graphics
{
	// Token: 0x02000452 RID: 1106
	public class WindowStateController
	{
		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06002A55 RID: 10837 RVA: 0x00528B41 File Offset: 0x00526D41
		public bool CanMoveWindowAcrossScreens
		{
			get
			{
				return Platform.IsWindows;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06002A56 RID: 10838 RVA: 0x0058AA37 File Offset: 0x00588C37
		public string ScreenDeviceName
		{
			get
			{
				if (!Platform.IsWindows)
				{
					return "";
				}
				return Main.instance.Window.ScreenDeviceName;
			}
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x0058AA58 File Offset: 0x00588C58
		public void TryMovingToScreen(string screenDeviceName)
		{
			if (!this.CanMoveWindowAcrossScreens)
			{
				return;
			}
			Rectangle rectangle;
			if (!this.TryGetBounds(screenDeviceName, out rectangle))
			{
				return;
			}
			if (!this.IsVisibleOnAnyScreen(rectangle))
			{
				return;
			}
			System.Windows.Forms.Form form = (System.Windows.Forms.Form)System.Windows.Forms.Control.FromHandle(Main.instance.Window.Handle);
			if (!this.WouldViewFitInScreen(form.Bounds, rectangle))
			{
				return;
			}
			form.Location = new Point(rectangle.Width / 2 - form.Width / 2 + rectangle.X, rectangle.Height / 2 - form.Height / 2 + rectangle.Y);
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x0058AAF0 File Offset: 0x00588CF0
		private bool TryGetBounds(string screenDeviceName, out Rectangle bounds)
		{
			bounds = default(Rectangle);
			foreach (Screen screen in Screen.AllScreens)
			{
				if (screen.DeviceName == screenDeviceName)
				{
					bounds = screen.Bounds;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002A59 RID: 10841 RVA: 0x0058AB39 File Offset: 0x00588D39
		private bool WouldViewFitInScreen(Rectangle view, Rectangle screen)
		{
			return view.Width <= screen.Width && view.Height <= screen.Height;
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x0058AB60 File Offset: 0x00588D60
		private bool IsVisibleOnAnyScreen(Rectangle rect)
		{
			Screen[] allScreens = Screen.AllScreens;
			for (int i = 0; i < allScreens.Length; i++)
			{
				if (allScreens[i].WorkingArea.IntersectsWith(rect))
				{
					return true;
				}
			}
			return false;
		}
	}
}
