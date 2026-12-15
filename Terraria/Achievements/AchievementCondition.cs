using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Terraria.Achievements
{
	// Token: 0x02000B3A RID: 2874
	[JsonObject(1)]
	public abstract class AchievementCondition
	{
		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06005344 RID: 21316 RVA: 0x007016CC File Offset: 0x006FF8CC
		// (remove) Token: 0x06005345 RID: 21317 RVA: 0x00701704 File Offset: 0x006FF904
		public event AchievementCondition.AchievementUpdate OnComplete;

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06005346 RID: 21318 RVA: 0x00701739 File Offset: 0x006FF939
		public bool IsCompleted
		{
			get
			{
				return this._isCompleted;
			}
		}

		// Token: 0x06005347 RID: 21319 RVA: 0x00701741 File Offset: 0x006FF941
		protected AchievementCondition(string name)
		{
			this.Name = name;
		}

		// Token: 0x06005348 RID: 21320 RVA: 0x00701750 File Offset: 0x006FF950
		public virtual void Load(JObject state)
		{
			this._isCompleted = (bool)state["Completed"];
		}

		// Token: 0x06005349 RID: 21321 RVA: 0x00701768 File Offset: 0x006FF968
		public virtual void Clear()
		{
			this._isCompleted = false;
		}

		// Token: 0x0600534A RID: 21322 RVA: 0x00701771 File Offset: 0x006FF971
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

		// Token: 0x0600534B RID: 21323 RVA: 0x0007EC93 File Offset: 0x0007CE93
		protected virtual IAchievementTracker CreateAchievementTracker()
		{
			return null;
		}

		// Token: 0x0600534C RID: 21324 RVA: 0x00701797 File Offset: 0x006FF997
		public IAchievementTracker GetAchievementTracker()
		{
			if (this._tracker == null)
			{
				this._tracker = this.CreateAchievementTracker();
			}
			return this._tracker;
		}

		// Token: 0x04007992 RID: 31122
		public readonly string Name;

		// Token: 0x04007994 RID: 31124
		protected IAchievementTracker _tracker;

		// Token: 0x04007995 RID: 31125
		[JsonProperty("Completed")]
		private bool _isCompleted;

		// Token: 0x02000B3B RID: 2875
		// (Invoke) Token: 0x0600534E RID: 21326
		public delegate void AchievementUpdate(AchievementCondition condition);
	}
}
