using System;
using System.Reflection;

namespace Terraria.Utilities
{
	// Token: 0x020001A8 RID: 424
	public static class NewRuntimeMethods
	{
		// Token: 0x06001A97 RID: 6807 RVA: 0x004F913C File Offset: 0x004F733C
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

		// Token: 0x06001A98 RID: 6808 RVA: 0x004F91D3 File Offset: 0x004F73D3
		public static long GC_GetTotalAllocatedBytes()
		{
			return 0L;
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x004F91D7 File Offset: 0x004F73D7
		public static TimeSpan GC_GetTotalPauseDuration()
		{
			return TimeSpan.Zero;
		}

		// Token: 0x04001669 RID: 5737
		private static bool IsNet45OrNewer = Type.GetType("System.Reflection.ReflectionContext", false) != null;

		// Token: 0x0400166A RID: 5738
		private static MethodInfo _collect;
	}
}
