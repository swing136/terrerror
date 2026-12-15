using System;
using System.Collections.Generic;
using System.Diagnostics;
using ReLogic.Content;

namespace Terraria.Testing
{
	// Token: 0x020002AC RID: 684
	internal class DebugOverrides
	{
		// Token: 0x060022EF RID: 8943 RVA: 0x0054AE88 File Offset: 0x00549088
		[Conditional("DEBUG")]
		public static void Replace(string key, ref int value)
		{
			double num = (double)value;
			value = (int)num;
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x0054AEA0 File Offset: 0x005490A0
		[Conditional("DEBUG")]
		public static void Replace(string key, ref float value)
		{
			double num = (double)value;
			value = (float)num;
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x0054AEB8 File Offset: 0x005490B8
		[Conditional("DEBUG")]
		public static void Replace(string key, ref double value)
		{
			DebugOverrides.Update();
			double num;
			if (!DebugOverrides.Overrides.TryGetValue(key, out num))
			{
				return;
			}
			value = num;
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x0054AEDD File Offset: 0x005490DD
		[Conditional("DEBUG")]
		public static void Set(string key, double value)
		{
			DebugOverrides.Init();
			DebugOverrides.Overrides[key] = value;
			DebugOverrides.Save();
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x0000B7AA File Offset: 0x000099AA
		private static void Init()
		{
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x0054AEF5 File Offset: 0x005490F5
		private static void Update()
		{
			DebugOverrides.Init();
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x0000B7AA File Offset: 0x000099AA
		private static void Save()
		{
		}

		// Token: 0x04001CFC RID: 7420
		public static Dictionary<string, double> Overrides;

		// Token: 0x04001CFD RID: 7421
		private static readonly FileChangeWatcher<int> _changeWatcher = new FileChangeWatcher<int>();

		// Token: 0x04001CFE RID: 7422
		private static uint lastWatcherCheck = Main.GameUpdateCount;
	}
}
