using System;

namespace Terraria.GameContent
{
	// Token: 0x02000589 RID: 1417
	public struct WellFedHelper
	{
		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x060031FC RID: 12796 RVA: 0x005CC230 File Offset: 0x005CA430
		public int TimeLeft
		{
			get
			{
				return this._timeLeftRank1 + this._timeLeftRank2 + this._timeLeftRank3;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060031FD RID: 12797 RVA: 0x005CC246 File Offset: 0x005CA446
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

		// Token: 0x060031FE RID: 12798 RVA: 0x005CC26C File Offset: 0x005CA46C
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

		// Token: 0x060031FF RID: 12799 RVA: 0x005CC2C0 File Offset: 0x005CA4C0
		public void Update()
		{
			this.ReduceTimeLeft();
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x005CC2C8 File Offset: 0x005CA4C8
		public void Clear()
		{
			this._timeLeftRank1 = 0;
			this._timeLeftRank2 = 0;
			this._timeLeftRank3 = 0;
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x005CC2E0 File Offset: 0x005CA4E0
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

		// Token: 0x06003202 RID: 12802 RVA: 0x005CC310 File Offset: 0x005CA510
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

		// Token: 0x0400618B RID: 24971
		private const int MAXIMUM_TIME_LEFT_PER_COUNTER = 72000;

		// Token: 0x0400618C RID: 24972
		private int _timeLeftRank1;

		// Token: 0x0400618D RID: 24973
		private int _timeLeftRank2;

		// Token: 0x0400618E RID: 24974
		private int _timeLeftRank3;
	}
}
