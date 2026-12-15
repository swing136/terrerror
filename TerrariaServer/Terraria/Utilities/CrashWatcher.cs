using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using Open.Nat;

namespace Terraria.Utilities
{
	// Token: 0x0200019E RID: 414
	public static class CrashWatcher
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06001A56 RID: 6742 RVA: 0x004F86A2 File Offset: 0x004F68A2
		// (set) Token: 0x06001A57 RID: 6743 RVA: 0x004F86A9 File Offset: 0x004F68A9
		public static bool LogAllExceptions { get; set; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06001A58 RID: 6744 RVA: 0x004F86B1 File Offset: 0x004F68B1
		// (set) Token: 0x06001A59 RID: 6745 RVA: 0x004F86B8 File Offset: 0x004F68B8
		public static bool DumpOnException { get; set; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06001A5A RID: 6746 RVA: 0x004F86C0 File Offset: 0x004F68C0
		// (set) Token: 0x06001A5B RID: 6747 RVA: 0x004F86C7 File Offset: 0x004F68C7
		public static bool DumpOnCrash { get; private set; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06001A5C RID: 6748 RVA: 0x004F86CF File Offset: 0x004F68CF
		// (set) Token: 0x06001A5D RID: 6749 RVA: 0x004F86D6 File Offset: 0x004F68D6
		public static CrashDump.Options CrashDumpOptions { get; private set; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06001A5E RID: 6750 RVA: 0x004F86DE File Offset: 0x004F68DE
		private static string DumpPath
		{
			get
			{
				return Path.Combine(Main.SavePath, "Dumps");
			}
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x004F86F0 File Offset: 0x004F68F0
		public static void Inititialize()
		{
			Console.WriteLine("Error Logging Enabled.");
			AppDomain.CurrentDomain.FirstChanceException += delegate(object sender, FirstChanceExceptionEventArgs exceptionArgs)
			{
				if (CrashWatcher.LogAllExceptions)
				{
					bool flag = false;
					if (exceptionArgs.Exception is WebException || exceptionArgs.Exception is MappingException || exceptionArgs.Exception is NatDeviceNotFoundException || exceptionArgs.Exception is AggregateException)
					{
						flag = true;
					}
					if (!flag)
					{
						string customStackTrace = new StackTrace(1, true).ToString();
						string text = CrashWatcher.PrintException(exceptionArgs.Exception, customStackTrace);
						Console.Write("================\r\n" + string.Format("{0}: First-Chance Exception\r\nThread: {1} [{2}]\r\nCulture: {3}\r\nException: {4}\r\n", new object[]
						{
							DateTime.Now,
							Thread.CurrentThread.ManagedThreadId,
							Thread.CurrentThread.Name,
							Thread.CurrentThread.CurrentCulture.Name,
							text
						}) + "================\r\n\r\n");
					}
				}
			};
			AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs exceptionArgs)
			{
				string text = CrashWatcher.PrintException((Exception)exceptionArgs.ExceptionObject, null);
				Console.Write("================\r\n" + string.Format("{0}: Unhandled Exception\r\nThread: {1} [{2}]\r\nCulture: {3}\r\nException: {4}\r\n", new object[]
				{
					DateTime.Now,
					Thread.CurrentThread.ManagedThreadId,
					Thread.CurrentThread.Name,
					Thread.CurrentThread.CurrentCulture.Name,
					text
				}) + "================\r\n");
				if (CrashWatcher.DumpOnCrash)
				{
					CrashDump.WriteException(CrashWatcher.CrashDumpOptions, CrashWatcher.DumpPath);
				}
			};
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x004F875C File Offset: 0x004F695C
		public static void ReportNetworkException(Exception exception)
		{
			if (CrashWatcher.LogAllExceptions)
			{
				string customStackTrace = new StackTrace(1, true).ToString();
				string text = CrashWatcher.PrintException(exception, customStackTrace);
				Console.Write("================\r\n" + string.Format("{0}: Network Exception\r\nThread: {1} [{2}]\r\nCulture: {3}\r\nException: {4}\r\n", new object[]
				{
					DateTime.Now,
					Thread.CurrentThread.ManagedThreadId,
					Thread.CurrentThread.Name,
					Thread.CurrentThread.CurrentCulture.Name,
					text
				}) + "================\r\n\r\n");
			}
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x004F87F4 File Offset: 0x004F69F4
		private static string PrintException(Exception ex, string customStackTrace = null)
		{
			string text = (customStackTrace == null) ? ex.ToString() : string.Concat(new object[]
			{
				ex.GetType(),
				": ",
				ex.Message,
				"\n",
				customStackTrace
			});
			try
			{
				int num = (int)typeof(Exception).GetProperty("HResult", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetGetMethod(true).Invoke(ex, null);
				if (num != 0)
				{
					text = text + "\nHResult: " + num;
				}
			}
			catch
			{
			}
			if (ex is ReflectionTypeLoadException)
			{
				foreach (Exception ex2 in ((ReflectionTypeLoadException)ex).LoaderExceptions)
				{
					text = text + "\n+--> " + CrashWatcher.PrintException(ex2, null);
				}
			}
			return text;
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x004F88D0 File Offset: 0x004F6AD0
		public static void EnableCrashDumps(CrashDump.Options options)
		{
			CrashWatcher.DumpOnCrash = true;
			CrashWatcher.CrashDumpOptions = options;
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x004F88DE File Offset: 0x004F6ADE
		public static void DisableCrashDumps()
		{
			CrashWatcher.DumpOnCrash = false;
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x0001997E File Offset: 0x00017B7E
		[Conditional("DEBUG")]
		private static void HookDebugExceptionDialog()
		{
		}
	}
}
