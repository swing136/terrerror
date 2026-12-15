using System;
using System.Diagnostics;
using Terraria.Chat;
using Terraria.Localization;
using Terraria.Utilities;

namespace Terraria.Testing
{
	// Token: 0x02000267 RID: 615
	public static class Invariant
	{
		// Token: 0x06001F84 RID: 8068 RVA: 0x00524FF0 File Offset: 0x005231F0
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

		// Token: 0x06001F85 RID: 8069 RVA: 0x00525080 File Offset: 0x00523280
		public static void Assert<T>(bool condition, string format, T arg1)
		{
			if (condition)
			{
				return;
			}
			Invariant.Assert(false, string.Format(format, arg1));
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x00525098 File Offset: 0x00523298
		public static void Assert<T1, T2>(bool condition, string format, T1 arg1, T2 arg2)
		{
			if (condition)
			{
				return;
			}
			Invariant.Assert(false, string.Format(format, arg1, arg2));
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x005250B6 File Offset: 0x005232B6
		public static void Assert<T1, T2, T3>(bool condition, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			if (condition)
			{
				return;
			}
			Invariant.Assert(false, string.Format(format, arg1, arg2, arg3));
		}

		// Token: 0x04001ADA RID: 6874
		public static bool assertionsEnabled;
	}
}
