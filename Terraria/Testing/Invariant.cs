using System;
using System.Diagnostics;
using Terraria.Chat;
using Terraria.Localization;
using Terraria.Utilities;

namespace Terraria.Testing
{
	// Token: 0x020002AD RID: 685
	public static class Invariant
	{
		// Token: 0x060022F8 RID: 8952 RVA: 0x0054AF14 File Offset: 0x00549114
		public static void Assert(bool condition, string message)
		{
			if (condition)
			{
				return;
			}
			if (Invariant.assertionsEnabled)
			{
				if (!Main.dedServ || Debugger.IsAttached || !CrashWatcher.LogAllExceptions)
				{
					Trace.Assert(false, message);
					return;
				}
				WorldGen.BroadcastText(NetworkText.FromLiteral("Invariant Failed: " + message), ChatColors.Error);
			}
			if (CrashWatcher.LogAllExceptions)
			{
				try
				{
					throw new Exception("Invariant Failed: " + message);
				}
				catch (Exception)
				{
				}
				return;
			}
			Console.Write("Invariant Failed: ");
			Console.WriteLine(message);
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x0054AFA4 File Offset: 0x005491A4
		public static void Assert<T>(bool condition, string format, T arg1)
		{
			if (condition)
			{
				return;
			}
			Invariant.Assert(false, string.Format(format, arg1));
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x0054AFBC File Offset: 0x005491BC
		public static void Assert<T1, T2>(bool condition, string format, T1 arg1, T2 arg2)
		{
			if (condition)
			{
				return;
			}
			Invariant.Assert(false, string.Format(format, arg1, arg2));
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x0054AFDA File Offset: 0x005491DA
		public static void Assert<T1, T2, T3>(bool condition, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			if (condition)
			{
				return;
			}
			Invariant.Assert(false, string.Format(format, arg1, arg2, arg3));
		}

		// Token: 0x04001CFF RID: 7423
		public static bool assertionsEnabled;
	}
}
