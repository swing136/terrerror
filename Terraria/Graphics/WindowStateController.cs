using System;
using System.Drawing;
using System.Windows.Forms;
using ReLogic.OS;

namespace Terraria.Graphics
{
	// Token: 0x02000465 RID: 1125
	public class WindowStateController
	{
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06002BCF RID: 11215 RVA: 0x0054F050 File Offset: 0x0054D250
		public bool CanMoveWindowAcrossScreens
		{
			get
			{
				return Platform.IsWindows;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06002BD0 RID: 11216 RVA: 0x00597527 File Offset: 0x00595727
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

		// Token: 0x06002BD1 RID: 11217 RVA: 0x00597548 File Offset: 0x00595748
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

		// Token: 0x06002BD2 RID: 11218 RVA: 0x005975E0 File Offset: 0x005957E0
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

		// Token: 0x06002BD3 RID: 11219 RVA: 0x00597629 File Offset: 0x00595829
		private bool WouldViewFitInScreen(Rectangle view, Rectangle screen)
		{
			return view.Width <= screen.Width && view.Height <= screen.Height;
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x00597650 File Offset: 0x00595850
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
