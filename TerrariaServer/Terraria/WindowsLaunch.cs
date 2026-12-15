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
	// Token: 0x020000D9 RID: 217
	public static class WindowsLaunch
	{
		// Token: 0x06001369 RID: 4969 RVA: 0x0042F780 File Offset: 0x0042D980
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

		// Token: 0x0600136A RID: 4970
		[DllImport("Kernel32")]
		public static extern bool SetConsoleCtrlHandler(WindowsLaunch.HandlerRoutine handler, bool add);

		// Token: 0x0600136B RID: 4971 RVA: 0x0042F7CC File Offset: 0x0042D9CC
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
			WindowsLaunch._handleRoutine = new WindowsLaunch.HandlerRoutine(WindowsLaunch.ConsoleCtrlCheck);
			WindowsLaunch.SetConsoleCtrlHandler(WindowsLaunch._handleRoutine, true);
			WindowsLaunch.Preload("msvcr100.dll");
			WindowsLaunch.Preload("msvcp100.dll");
			WindowsLaunch.Preload("d3dx9_41.dll");
			WindowsLaunch.Preload("X3DAudio1_7.dll");
			Program.LaunchGame(args, false);
		}

		// Token: 0x0600136C RID: 4972
		[DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern IntPtr LoadLibraryEx(string path, IntPtr file, uint flags);

		// Token: 0x0600136D RID: 4973 RVA: 0x0042F860 File Offset: 0x0042DA60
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

		// Token: 0x040012AE RID: 4782
		private static WindowsLaunch.HandlerRoutine _handleRoutine;

		// Token: 0x040012AF RID: 4783
		private const uint LOAD_WITH_ALTERED_SEARCH_PATH = 8U;

		// Token: 0x020000DA RID: 218
		// (Invoke) Token: 0x0600136F RID: 4975
		public delegate bool HandlerRoutine(WindowsLaunch.CtrlTypes ctrlType);

		// Token: 0x020000DB RID: 219
		public enum CtrlTypes
		{
			// Token: 0x040012B1 RID: 4785
			CTRL_C_EVENT,
			// Token: 0x040012B2 RID: 4786
			CTRL_BREAK_EVENT,
			// Token: 0x040012B3 RID: 4787
			CTRL_CLOSE_EVENT,
			// Token: 0x040012B4 RID: 4788
			CTRL_LOGOFF_EVENT = 5,
			// Token: 0x040012B5 RID: 4789
			CTRL_SHUTDOWN_EVENT
		}
	}
}
