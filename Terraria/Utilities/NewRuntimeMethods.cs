using System;
using System.Reflection;

namespace Terraria.Utilities
{
	// Token: 0x020001FB RID: 507
	public static class NewRuntimeMethods
	{
		// Token: 0x06001E87 RID: 7815 RVA: 0x0052C82C File Offset: 0x0052AA2C
		public static void GC_Collect(int generation, GCCollectionMode mode, bool blocking)
		{
			if (NewRuntimeMethods.IsNet45OrNewer)
			{
				MethodInfo collect;
				if ((collect = NewRuntimeMethods._collect) == null)
				{
					collect = typeof(GC).GetMethod("Collect", BindingFlags.Static | BindingFlags.Public, null, new Type[]
					{
						typeof(int),
						typeof(GCCollectionMode),
						typeof(bool)
					}, null);
				}
				NewRuntimeMethods._collect = collect;
				NewRuntimeMethods._collect.Invoke(null, new object[]
				{
					generation,
					mode,
					blocking
				});
			}
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x0052C8C3 File Offset: 0x0052AAC3
		public static long GC_GetTotalAllocatedBytes()
		{
			return 0L;
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x004FE6F9 File Offset: 0x004FC8F9
		public static TimeSpan GC_GetTotalPauseDuration()
		{
			return TimeSpan.Zero;
		}

		// Token: 0x04001916 RID: 6422
		private static bool IsNet45OrNewer = Type.GetType("System.Reflection.ReflectionContext", false) != null;

		// Token: 0x04001917 RID: 6423
		private static MethodInfo _collect;
	}
}
