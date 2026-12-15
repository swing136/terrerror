using System;
using System.Collections.Generic;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x020002ED RID: 749
	public class WorkshopProgressReporter : AWorkshopProgressReporter
	{
		// Token: 0x0600237F RID: 9087 RVA: 0x00531CA1 File Offset: 0x0052FEA1
		public WorkshopProgressReporter(List<WorkshopHelper.UGCBased.APublisherInstance> publisherInstances)
		{
			this._publisherInstances = publisherInstances;
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06002380 RID: 9088 RVA: 0x00531CB0 File Offset: 0x0052FEB0
		public override bool HasOngoingTasks
		{
			get
			{
				return this._publisherInstances.Count > 0;
			}
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x00531CC0 File Offset: 0x0052FEC0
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

		// Token: 0x04001D21 RID: 7457
		private List<WorkshopHelper.UGCBased.APublisherInstance> _publisherInstances;
	}
}
