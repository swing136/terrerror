using System;

namespace Terraria.Social.Base
{
	// Token: 0x02000368 RID: 872
	public abstract class AWorkshopProgressReporter
	{
		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06002828 RID: 10280
		public abstract bool HasOngoingTasks { get; }

		// Token: 0x06002829 RID: 10281
		public abstract bool TryGetProgress(out float progress);
	}
}
