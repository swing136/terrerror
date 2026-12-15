using System;
using Terraria.Social;

namespace Terraria.Achievements
{
	// Token: 0x02000B40 RID: 2880
	public abstract class AchievementTracker<T> : IAchievementTracker
	{
		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x0600536E RID: 21358 RVA: 0x00701E94 File Offset: 0x00700094
		public T Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x0600536F RID: 21359 RVA: 0x00701E9C File Offset: 0x0070009C
		public T MaxValue
		{
			get
			{
				return this._maxValue;
			}
		}

		// Token: 0x06005370 RID: 21360 RVA: 0x00701EA4 File Offset: 0x007000A4
		protected AchievementTracker(TrackerType type)
		{
			this._type = type;
		}

		// Token: 0x06005371 RID: 21361 RVA: 0x00701EB3 File Offset: 0x007000B3
		void IAchievementTracker.ReportAs(string name)
		{
			this._name = name;
		}

		// Token: 0x06005372 RID: 21362 RVA: 0x00701EBC File Offset: 0x007000BC
		TrackerType IAchievementTracker.GetTrackerType()
		{
			return this._type;
		}

		// Token: 0x06005373 RID: 21363 RVA: 0x00701EC4 File Offset: 0x007000C4
		void IAchievementTracker.Clear()
		{
			this.SetValue(default(T), true);
		}

		// Token: 0x06005374 RID: 21364 RVA: 0x00701EE4 File Offset: 0x007000E4
		public void SetValue(T newValue, bool reportUpdate = true)
		{
			if (!newValue.Equals(this._value))
			{
				this._value = newValue;
				if (reportUpdate)
				{
					this.ReportUpdate();
					if (this._value.Equals(this._maxValue))
					{
						this.OnComplete();
					}
				}
			}
		}

		// Token: 0x06005375 RID: 21365
		public abstract void ReportUpdate();

		// Token: 0x06005376 RID: 21366
		protected abstract void Load();

		// Token: 0x06005377 RID: 21367 RVA: 0x00701F3F File Offset: 0x0070013F
		void IAchievementTracker.Load()
		{
			this.Load();
		}

		// Token: 0x06005378 RID: 21368 RVA: 0x00701F47 File Offset: 0x00700147
		protected void OnComplete()
		{
			if (SocialAPI.Achievements != null)
			{
				SocialAPI.Achievements.StoreStats();
			}
		}

		// Token: 0x0400799F RID: 31135
		protected T _value;

		// Token: 0x040079A0 RID: 31136
		protected T _maxValue;

		// Token: 0x040079A1 RID: 31137
		protected string _name;

		// Token: 0x040079A2 RID: 31138
		private TrackerType _type;
	}
}
