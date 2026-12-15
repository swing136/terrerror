using System;

namespace Terraria.Cinematics
{
	// Token: 0x02000AFF RID: 2815
	public struct FrameEventData
	{
		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x060051A0 RID: 20896 RVA: 0x006FAA6D File Offset: 0x006F8C6D
		public int AbsoluteFrame
		{
			get
			{
				return this._absoluteFrame;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x060051A1 RID: 20897 RVA: 0x006FAA75 File Offset: 0x006F8C75
		public int Start
		{
			get
			{
				return this._start;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x060051A2 RID: 20898 RVA: 0x006FAA7D File Offset: 0x006F8C7D
		public int Duration
		{
			get
			{
				return this._duration;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x060051A3 RID: 20899 RVA: 0x006FAA85 File Offset: 0x006F8C85
		public int Frame
		{
			get
			{
				return this._absoluteFrame - this._start;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x060051A4 RID: 20900 RVA: 0x006FAA94 File Offset: 0x006F8C94
		public bool IsFirstFrame
		{
			get
			{
				return this._start == this._absoluteFrame;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x060051A5 RID: 20901 RVA: 0x006FAAA4 File Offset: 0x006F8CA4
		public bool IsLastFrame
		{
			get
			{
				return this.Remaining == 0;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x060051A6 RID: 20902 RVA: 0x006FAAAF File Offset: 0x006F8CAF
		public int Remaining
		{
			get
			{
				return this._start + this._duration - this._absoluteFrame - 1;
			}
		}

		// Token: 0x060051A7 RID: 20903 RVA: 0x006FAAC7 File Offset: 0x006F8CC7
		public FrameEventData(int absoluteFrame, int start, int duration)
		{
			this._absoluteFrame = absoluteFrame;
			this._start = start;
			this._duration = duration;
		}

		// Token: 0x040078C4 RID: 30916
		private int _absoluteFrame;

		// Token: 0x040078C5 RID: 30917
		private int _start;

		// Token: 0x040078C6 RID: 30918
		private int _duration;
	}
}
