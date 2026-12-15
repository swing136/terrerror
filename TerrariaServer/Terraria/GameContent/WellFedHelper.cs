using System;

namespace Terraria.GameContent
{
	// Token: 0x02000573 RID: 1395
	public struct WellFedHelper
	{
		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060031AF RID: 12719 RVA: 0x005C7BF8 File Offset: 0x005C5DF8
		public int TimeLeft
		{
			get
			{
				return this._timeLeftRank1 + this._timeLeftRank2 + this._timeLeftRank3;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060031B0 RID: 12720 RVA: 0x005C7C0E File Offset: 0x005C5E0E
		public int Rank
		{
			get
			{
				if (this._timeLeftRank3 > 0)
				{
					return 3;
				}
				if (this._timeLeftRank2 > 0)
				{
					return 2;
				}
				if (this._timeLeftRank1 > 0)
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x005C7C34 File Offset: 0x005C5E34
		public void Eat(int foodRank, int foodBuffTime)
		{
			int num = foodBuffTime;
			if (foodRank >= 3)
			{
				this.AddTimeTo(ref this._timeLeftRank3, ref num, 72000);
			}
			if (foodRank >= 2)
			{
				this.AddTimeTo(ref this._timeLeftRank2, ref num, 72000);
			}
			if (foodRank >= 1)
			{
				this.AddTimeTo(ref this._timeLeftRank1, ref num, 72000);
			}
		}

		// Token: 0x060031B2 RID: 12722 RVA: 0x005C7C88 File Offset: 0x005C5E88
		public void Update()
		{
			this.ReduceTimeLeft();
		}

		// Token: 0x060031B3 RID: 12723 RVA: 0x005C7C90 File Offset: 0x005C5E90
		public void Clear()
		{
			this._timeLeftRank1 = 0;
			this._timeLeftRank2 = 0;
			this._timeLeftRank3 = 0;
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x005C7CA8 File Offset: 0x005C5EA8
		private void AddTimeTo(ref int foodTimeCounter, ref int timeLeftToAdd, int counterMaximumTime)
		{
			if (timeLeftToAdd == 0)
			{
				return;
			}
			int num = timeLeftToAdd;
			if (foodTimeCounter + num > counterMaximumTime)
			{
				num = counterMaximumTime - foodTimeCounter;
			}
			foodTimeCounter += num;
			timeLeftToAdd -= num;
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x005C7CD8 File Offset: 0x005C5ED8
		private void ReduceTimeLeft()
		{
			if (this._timeLeftRank3 > 0)
			{
				this._timeLeftRank3--;
				return;
			}
			if (this._timeLeftRank2 > 0)
			{
				this._timeLeftRank2--;
				return;
			}
			if (this._timeLeftRank1 > 0)
			{
				this._timeLeftRank1--;
			}
		}

		// Token: 0x0400610D RID: 24845
		private const int MAXIMUM_TIME_LEFT_PER_COUNTER = 72000;

		// Token: 0x0400610E RID: 24846
		private int _timeLeftRank1;

		// Token: 0x0400610F RID: 24847
		private int _timeLeftRank2;

		// Token: 0x04006110 RID: 24848
		private int _timeLeftRank3;
	}
}
