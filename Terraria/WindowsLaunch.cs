using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using SDL3;
using Terraria.Social;
using Terraria.Utilities;

namespace Terraria
{
	// Token: 0x02000035 RID: 53
	public static class WindowsLaunch
	{
		// Token: 0x060001DF RID: 479 RVA: 0x00013770 File Offset: 0x00011970
		private static bool ConsoleCtrlCheck(WindowsLaunch.CtrlTypes ctrlType)
		{
			bool flag = false;
			switch (ctrlType)
			{
			case WindowsLaunch.CtrlTypes.CTRL_C_EVENT:
				flag = true;
				break;
			case WindowsLaunch.CtrlTypes.CTRL_BREAK_EVENT:
				flag = true;
				break;
			case WindowsLaunch.CtrlTypes.CTRL_CLOSE_EVENT:
				flag = true;
				break;
			case WindowsLaunch.CtrlTypes.CTRL_LOGOFF_EVENT:
			case WindowsLaunch.CtrlTypes.CTRL_SHUTDOWN_EVENT:
				flag = true;
				break;
			}
			if (flag)
			{
				SocialAPI.Shutdown();
			}
			return true;
		}

		// Token: 0x060001E0 RID: 480
		[DllImport("Kernel32")]
		public static extern bool SetConsoleCtrlHandler(WindowsLaunch.HandlerRoutine handler, bool add);

		// Token: 0x060001E1 RID: 481 RVA: 0x000137BC File Offset: 0x000119BC
		[STAThread]
		private static void Main(string[] args)
		{
			SDL.SDL_SetHint("FNA3D_FORCE_DRIVER", "D3D11");
			AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs sargs)
			{
				string resourceName = new AssemblyName(sargs.Name).Name + ".dll";
				string text = Array.Find<string>(typeof(Program).Assembly.GetManifestResourceNames(), (string element) => element.EndsWith(resourceName));
				if (text == null)
				{
					return null;
				}
				Assembly result;
				using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(text))
				{
					byte[] array = new byte[manifestResourceStream.Length];
					manifestResourceStream.Read(array, 0, array.Length);
					result = Assembly.Load(array);
				}
				return result;
			};
			WindowsLaunch.Preload("msvcr100.dll");
			WindowsLaunch.Preload("msvcp100.dll");
			WindowsLaunch.Preload("d3dx9_41.dll");
			WindowsLaunch.Preload("X3DAudio1_7.dll");
			Program.LaunchGame(args, false);
		}

		// Token: 0x060001E2 RID: 482
		[DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern IntPtr LoadLibraryEx(string path, IntPtr file, uint flags);

		// Token: 0x060001E3 RID: 483 RVA: 0x00013834 File Offset: 0x00011A34
		private static void Preload(string nativeLibName)
		{
			if (WindowsLaunch.LoadLibraryEx(nativeLibName, IntPtr.Zero, 8U) != IntPtr.Zero)
			{
				return;
			}
			int lastWin32Error = Marshal.GetLastWin32Error();
			string text = string.Concat(new object[]
			{
				"Failed to load native lib: ",
				nativeLibName,
				", Error Code: ",
				lastWin32Error,
				" ",
				new Win32Exception(lastWin32Error).Message.Replace("%1", nativeLibName)
			});
			using (StreamWriter streamWriter = new StreamWriter("client-crashlog.txt", true))
			{
				streamWriter.WriteLine(DateTime.Now);
				streamWriter.WriteLine(text);
				streamWriter.WriteLine("");
			}
			Console.Error.WriteLine(text);
			MessageBox.Show(text, "Terraria: Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		// Token: 0x04000194 RID: 404
		private static WindowsLaunch.HandlerRoutine _handleRoutine;

		// Token: 0x04000195 RID: 405
		private const uint LOAD_WITH_ALTERED_SEARCH_PATH = 8U;

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x060001E5 RID: 485
		public delegate bool HandlerRoutine(WindowsLaunch.CtrlTypes ctrlType);

		// Token: 0x02000037 RID: 55
		public enum CtrlTypes
		{
			// Token: 0x04000197 RID: 407
			CTRL_C_EVENT,
			// Token: 0x04000198 RID: 408
			CTRL_BREAK_EVENT,
			// Token: 0x04000199 RID: 409
			CTRL_CLOSE_EVENT,
			// Token: 0x0400019A RID: 410
			CTRL_LOGOFF_EVENT = 5,
			// Token: 0x0400019B RID: 411
			CTRL_SHUTDOWN_EVENT
		}
	}
}
