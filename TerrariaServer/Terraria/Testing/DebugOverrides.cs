using System;
using System.Collections.Generic;
using System.Diagnostics;
using ReLogic.Content;

namespace Terraria.Testing
{
	// Token: 0x02000259 RID: 601
	internal class DebugOverrides
	{
		// Token: 0x06001F3B RID: 7995 RVA: 0x00523740 File Offset: 0x00521940
		[Conditional("DEBUG")]
		public static void Replace(string key, ref int value)
		{
			double num = (double)value;
			value = (int)num;
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x00523758 File Offset: 0x00521958
		[Conditional("DEBUG")]
		public static void Replace(string key, ref float value)
		{
			double num = (double)value;
			value = (float)num;
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x00523770 File Offset: 0x00521970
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

		// Token: 0x06001F3E RID: 7998 RVA: 0x00523795 File Offset: 0x00521995
		[Conditional("DEBUG")]
		public static void Set(string key, double value)
		{
			DebugOverrides.Init();
			DebugOverrides.Overrides[key] = value;
			DebugOverrides.Save();
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x0001997E File Offset: 0x00017B7E
		private static void Init()
		{
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x005237AD File Offset: 0x005219AD
		private static void Update()
		{
			DebugOverrides.Init();
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x0001997E File Offset: 0x00017B7E
		private static void Save()
		{
		}

		// Token: 0x04001A89 RID: 6793
		public static Dictionary<string, double> Overrides;

		// Token: 0x04001A8A RID: 6794
		private static readonly FileChangeWatcher<int> _changeWatcher = new FileChangeWatcher<int>();

		// Token: 0x04001A8B RID: 6795
		private static uint lastWatcherCheck = Main.GameUpdateCount;
	}
}
