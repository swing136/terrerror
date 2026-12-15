using System;
using System.Collections.Generic;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x02000341 RID: 833
	public class WorkshopProgressReporter : AWorkshopProgressReporter
	{
		// Token: 0x0600273B RID: 10043 RVA: 0x00559559 File Offset: 0x00557759
		public WorkshopProgressReporter(List<WorkshopHelper.UGCBased.APublisherInstance> publisherInstances)
		{
			this._publisherInstances = publisherInstances;
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600273C RID: 10044 RVA: 0x00559568 File Offset: 0x00557768
		public override bool HasOngoingTasks
		{
			get
			{
				return this._publisherInstances.Count > 0;
			}
		}

		// Token: 0x0600273D RID: 10045 RVA: 0x00559578 File Offset: 0x00557778
		public override bool TryGetProgress(out float progress)
		{
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < this._publisherInstances.Count; i++)
			{
				float num3;
				if (this._publisherInstances[i].TryGetProgress(out num3))
				{
					num += num3;
					num2 += 1f;
				}
			}
			progress = 0f;
			if (num2 == 0f)
			{
				return false;
			}
			progress = num / num2;
			return true;
		}

		// Token: 0x04001F98 RID: 8088
		private List<WorkshopHelper.UGCBased.APublisherInstance> _publisherInstances;
	}
}
