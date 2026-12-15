using System;

namespace Terraria.Cinematics
{
	// Token: 0x02000AFE RID: 2814
	public struct FrameEventData
	{
		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06005197 RID: 20887 RVA: 0x006F8D3D File Offset: 0x006F6F3D
		public int AbsoluteFrame
		{
			get
			{
				return this._absoluteFrame;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06005198 RID: 20888 RVA: 0x006F8D45 File Offset: 0x006F6F45
		public int Start
		{
			get
			{
				return this._start;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06005199 RID: 20889 RVA: 0x006F8D4D File Offset: 0x006F6F4D
		public int Duration
		{
			get
			{
				return this._duration;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x0600519A RID: 20890 RVA: 0x006F8D55 File Offset: 0x006F6F55
		public int Frame
		{
			get
			{
				return this._absoluteFrame - this._start;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x0600519B RID: 20891 RVA: 0x006F8D64 File Offset: 0x006F6F64
		public bool IsFirstFrame
		{
			get
			{
				return this._start == this._absoluteFrame;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x0600519C RID: 20892 RVA: 0x006F8D74 File Offset: 0x006F6F74
		public bool IsLastFrame
		{
			get
			{
				return this.Remaining == 0;
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x0600519D RID: 20893 RVA: 0x006F8D7F File Offset: 0x006F6F7F
		public int Remaining
		{
			get
			{
				return this._start + this._duration - this._absoluteFrame - 1;
			}
		}

		// Token: 0x0600519E RID: 20894 RVA: 0x006F8D97 File Offset: 0x006F6F97
		public FrameEventData(int absoluteFrame, int start, int duration)
		{
			this._absoluteFrame = absoluteFrame;
			this._start = start;
			this._duration = duration;
		}

		// Token: 0x040078BD RID: 30909
		private int _absoluteFrame;

		// Token: 0x040078BE RID: 30910
		private int _start;

		// Token: 0x040078BF RID: 30911
		private int _duration;
	}
}
