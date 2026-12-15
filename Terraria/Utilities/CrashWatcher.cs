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
	// Token: 0x02000202 RID: 514
	public static class CrashWatcher
	{
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001EAB RID: 7851 RVA: 0x0052CE4D File Offset: 0x0052B04D
		// (set) Token: 0x06001EAC RID: 7852 RVA: 0x0052CE54 File Offset: 0x0052B054
		public static bool LogAllExceptions { get; set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001EAD RID: 7853 RVA: 0x0052CE5C File Offset: 0x0052B05C
		// (set) Token: 0x06001EAE RID: 7854 RVA: 0x0052CE63 File Offset: 0x0052B063
		public static bool DumpOnException { get; set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001EAF RID: 7855 RVA: 0x0052CE6B File Offset: 0x0052B06B
		// (set) Token: 0x06001EB0 RID: 7856 RVA: 0x0052CE72 File Offset: 0x0052B072
		public static bool DumpOnCrash { get; private set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x0052CE7A File Offset: 0x0052B07A
		// (set) Token: 0x06001EB2 RID: 7858 RVA: 0x0052CE81 File Offset: 0x0052B081
		public static CrashDump.Options CrashDumpOptions { get; private set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001EB3 RID: 7859 RVA: 0x0052CE89 File Offset: 0x0052B089
		private static string DumpPath
		{
			get
			{
				return Path.Combine(Main.SavePath, "Dumps");
			}
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x0052CE9C File Offset: 0x0052B09C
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

		// Token: 0x06001EB5 RID: 7861 RVA: 0x0052CF08 File Offset: 0x0052B108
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

		// Token: 0x06001EB6 RID: 7862 RVA: 0x0052CFA0 File Offset: 0x0052B1A0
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

		// Token: 0x06001EB7 RID: 7863 RVA: 0x0052D07C File Offset: 0x0052B27C
		public static void EnableCrashDumps(CrashDump.Options options)
		{
			CrashWatcher.DumpOnCrash = true;
			CrashWatcher.CrashDumpOptions = options;
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x0052D08A File Offset: 0x0052B28A
		public static void DisableCrashDumps()
		{
			CrashWatcher.DumpOnCrash = false;
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x0000B7AA File Offset: 0x000099AA
		[Conditional("DEBUG")]
		private static void HookDebugExceptionDialog()
		{
		}
	}
}
