using System;
using Terraria.Social;

namespace Terraria.Achievements
{
	// Token: 0x02000B3C RID: 2876
	public abstract class AchievementTracker<T> : IAchievementTracker
	{
		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06005351 RID: 21329 RVA: 0x006FFDD8 File Offset: 0x006FDFD8
		public T Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06005352 RID: 21330 RVA: 0x006FFDE0 File Offset: 0x006FDFE0
		public T MaxValue
		{
			get
			{
				return this._maxValue;
			}
		}

		// Token: 0x06005353 RID: 21331 RVA: 0x006FFDE8 File Offset: 0x006FDFE8
		protected AchievementTracker(TrackerType type)
		{
			this._type = type;
		}

		// Token: 0x06005354 RID: 21332 RVA: 0x006FFDF7 File Offset: 0x006FDFF7
		void IAchievementTracker.ReportAs(string name)
		{
			this._name = name;
		}

		// Token: 0x06005355 RID: 21333 RVA: 0x006FFE00 File Offset: 0x006FE000
		TrackerType IAchievementTracker.GetTrackerType()
		{
			return this._type;
		}

		// Token: 0x06005356 RID: 21334 RVA: 0x006FFE08 File Offset: 0x006FE008
		void IAchievementTracker.Clear()
		{
			this.SetValue(default(T), true);
		}

		// Token: 0x06005357 RID: 21335 RVA: 0x006FFE28 File Offset: 0x006FE028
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

		// Token: 0x06005358 RID: 21336
		public abstract void ReportUpdate();

		// Token: 0x06005359 RID: 21337
		protected abstract void Load();

		// Token: 0x0600535A RID: 21338 RVA: 0x006FFE83 File Offset: 0x006FE083
		void IAchievementTracker.Load()
		{
			this.Load();
		}

		// Token: 0x0600535B RID: 21339 RVA: 0x006FFE8B File Offset: 0x006FE08B
		protected void OnComplete()
		{
			if (SocialAPI.Achievements != null)
			{
				SocialAPI.Achievements.StoreStats();
			}
		}

		// Token: 0x04007999 RID: 31129
		protected T _value;

		// Token: 0x0400799A RID: 31130
		protected T _maxValue;

		// Token: 0x0400799B RID: 31131
		protected string _name;

		// Token: 0x0400799C RID: 31132
		private TrackerType _type;
	}
}
