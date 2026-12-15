using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Terraria.Achievements
{
	// Token: 0x02000B38 RID: 2872
	[JsonObject(1)]
	public abstract class AchievementCondition
	{
		// Token: 0x1400005E RID: 94
		// (add) Token: 0x0600532F RID: 21295 RVA: 0x006FF690 File Offset: 0x006FD890
		// (remove) Token: 0x06005330 RID: 21296 RVA: 0x006FF6C8 File Offset: 0x006FD8C8
		public event AchievementCondition.AchievementUpdate OnComplete;

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06005331 RID: 21297 RVA: 0x006FF6FD File Offset: 0x006FD8FD
		public bool IsCompleted
		{
			get
			{
				return this._isCompleted;
			}
		}

		// Token: 0x06005332 RID: 21298 RVA: 0x006FF705 File Offset: 0x006FD905
		protected AchievementCondition(string name)
		{
			this.Name = name;
		}

		// Token: 0x06005333 RID: 21299 RVA: 0x006FF714 File Offset: 0x006FD914
		public virtual void Load(JObject state)
		{
			this._isCompleted = (bool)state["Completed"];
		}

		// Token: 0x06005334 RID: 21300 RVA: 0x006FF72C File Offset: 0x006FD92C
		public virtual void Clear()
		{
			this._isCompleted = false;
		}

		// Token: 0x06005335 RID: 21301 RVA: 0x006FF735 File Offset: 0x006FD935
		public virtual void Complete()
		{
			if (this._isCompleted)
			{
				return;
			}
			this._isCompleted = true;
			if (this.OnComplete != null)
			{
				this.OnComplete(this);
			}
		}

		// Token: 0x06005336 RID: 21302 RVA: 0x00323B1B File Offset: 0x00321D1B
		protected virtual IAchievementTracker CreateAchievementTracker()
		{
			return null;
		}

		// Token: 0x06005337 RID: 21303 RVA: 0x006FF75B File Offset: 0x006FD95B
		public IAchievementTracker GetAchievementTracker()
		{
			if (this._tracker == null)
			{
				this._tracker = this.CreateAchievementTracker();
			}
			return this._tracker;
		}

		// Token: 0x0400798C RID: 31116
		public readonly string Name;

		// Token: 0x0400798E RID: 31118
		protected IAchievementTracker _tracker;

		// Token: 0x0400798F RID: 31119
		[JsonProperty("Completed")]
		private bool _isCompleted;

		// Token: 0x02000B39 RID: 2873
		// (Invoke) Token: 0x06005339 RID: 21305
		public delegate void AchievementUpdate(AchievementCondition condition);
	}
}
