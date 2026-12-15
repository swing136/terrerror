using System;

namespace Terraria.Social.Base
{
	// Token: 0x02000317 RID: 791
	public abstract class AWorkshopProgressReporter
	{
		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600247D RID: 9341
		public abstract bool HasOngoingTasks { get; }

		// Token: 0x0600247E RID: 9342
		public abstract bool TryGetProgress(out float progress);
	}
}
