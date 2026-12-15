using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Cinematics
{
	// Token: 0x02000B00 RID: 2816
	public class Film
	{
		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060051A3 RID: 20899 RVA: 0x006F8DAE File Offset: 0x006F6FAE
		public int Frame
		{
			get
			{
				return this._frame;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060051A4 RID: 20900 RVA: 0x006F8DB6 File Offset: 0x006F6FB6
		public int FrameCount
		{
			get
			{
				return this._frameCount;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060051A5 RID: 20901 RVA: 0x006F8DBE File Offset: 0x006F6FBE
		public int AppendPoint
		{
			get
			{
				return this._nextSequenceAppendTime;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x060051A6 RID: 20902 RVA: 0x006F8DC6 File Offset: 0x006F6FC6
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
		}

		// Token: 0x060051A7 RID: 20903 RVA: 0x006F8DCE File Offset: 0x006F6FCE
		public void AddSequence(int start, int duration, FrameEvent frameEvent)
		{
			this._sequences.Add(new Film.Sequence(frameEvent, start, duration));
			this._nextSequenceAppendTime = Math.Max(this._nextSequenceAppendTime, start + duration);
			this._frameCount = Math.Max(this._frameCount, start + duration);
		}

		// Token: 0x060051A8 RID: 20904 RVA: 0x006F8E0B File Offset: 0x006F700B
		public void AppendSequence(int duration, FrameEvent frameEvent)
		{
			this.AddSequence(this._nextSequenceAppendTime, duration, frameEvent);
		}

		// Token: 0x060051A9 RID: 20905 RVA: 0x006F8E1C File Offset: 0x006F701C
		public void AddSequences(int start, int duration, params FrameEvent[] frameEvents)
		{
			foreach (FrameEvent frameEvent in frameEvents)
			{
				this.AddSequence(start, duration, frameEvent);
			}
		}

		// Token: 0x060051AA RID: 20906 RVA: 0x006F8E48 File Offset: 0x006F7048
		public void AppendSequences(int duration, params FrameEvent[] frameEvents)
		{
			int nextSequenceAppendTime = this._nextSequenceAppendTime;
			foreach (FrameEvent frameEvent in frameEvents)
			{
				this._sequences.Add(new Film.Sequence(frameEvent, nextSequenceAppendTime, duration));
				this._nextSequenceAppendTime = Math.Max(this._nextSequenceAppendTime, nextSequenceAppendTime + duration);
				this._frameCount = Math.Max(this._frameCount, nextSequenceAppendTime + duration);
			}
		}

		// Token: 0x060051AB RID: 20907 RVA: 0x006F8EAB File Offset: 0x006F70AB
		public void AppendEmptySequence(int duration)
		{
			this.AddSequence(this._nextSequenceAppendTime, duration, new FrameEvent(Film.EmptyFrameEvent));
		}

		// Token: 0x060051AC RID: 20908 RVA: 0x006F8EC6 File Offset: 0x006F70C6
		public void AppendKeyFrame(FrameEvent frameEvent)
		{
			this.AddKeyFrame(this._nextSequenceAppendTime, frameEvent);
		}

		// Token: 0x060051AD RID: 20909 RVA: 0x006F8ED8 File Offset: 0x006F70D8
		public void AppendKeyFrames(params FrameEvent[] frameEvents)
		{
			int nextSequenceAppendTime = this._nextSequenceAppendTime;
			foreach (FrameEvent frameEvent in frameEvents)
			{
				this._sequences.Add(new Film.Sequence(frameEvent, nextSequenceAppendTime, 1));
			}
			this._frameCount = Math.Max(this._frameCount, nextSequenceAppendTime + 1);
		}

		// Token: 0x060051AE RID: 20910 RVA: 0x006F8F27 File Offset: 0x006F7127
		public void AddKeyFrame(int frame, FrameEvent frameEvent)
		{
			this._sequences.Add(new Film.Sequence(frameEvent, frame, 1));
			this._frameCount = Math.Max(this._frameCount, frame + 1);
		}

		// Token: 0x060051AF RID: 20911 RVA: 0x006F8F50 File Offset: 0x006F7150
		public void AddKeyFrames(int frame, params FrameEvent[] frameEvents)
		{
			foreach (FrameEvent frameEvent in frameEvents)
			{
				this.AddKeyFrame(frame, frameEvent);
			}
		}

		// Token: 0x060051B0 RID: 20912 RVA: 0x006F8F7C File Offset: 0x006F717C
		public bool OnUpdate(GameTime gameTime)
		{
			if (this._sequences.Count == 0)
			{
				return false;
			}
			foreach (Film.Sequence sequence in this._sequences)
			{
				int num = this._frame - sequence.Start;
				if (num >= 0 && num < sequence.Duration)
				{
					sequence.Event(new FrameEventData(this._frame, sequence.Start, sequence.Duration));
				}
			}
			int num2 = this._frame + 1;
			this._frame = num2;
			return num2 != this._frameCount;
		}

		// Token: 0x060051B1 RID: 20913 RVA: 0x006F9030 File Offset: 0x006F7230
		public virtual void OnBegin()
		{
			this._isActive = true;
		}

		// Token: 0x060051B2 RID: 20914 RVA: 0x006F9039 File Offset: 0x006F7239
		public virtual void OnEnd()
		{
			this._isActive = false;
		}

		// Token: 0x060051B3 RID: 20915 RVA: 0x0001997E File Offset: 0x00017B7E
		private static void EmptyFrameEvent(FrameEventData evt)
		{
		}

		// Token: 0x040078C0 RID: 30912
		private int _frame;

		// Token: 0x040078C1 RID: 30913
		private int _frameCount;

		// Token: 0x040078C2 RID: 30914
		private int _nextSequenceAppendTime;

		// Token: 0x040078C3 RID: 30915
		private bool _isActive;

		// Token: 0x040078C4 RID: 30916
		private List<Film.Sequence> _sequences = new List<Film.Sequence>();

		// Token: 0x02000B01 RID: 2817
		private class Sequence
		{
			// Token: 0x170005E9 RID: 1513
			// (get) Token: 0x060051B5 RID: 20917 RVA: 0x006F9055 File Offset: 0x006F7255
			public FrameEvent Event
			{
				get
				{
					return this._frameEvent;
				}
			}

			// Token: 0x170005EA RID: 1514
			// (get) Token: 0x060051B6 RID: 20918 RVA: 0x006F905D File Offset: 0x006F725D
			public int Duration
			{
				get
				{
					return this._duration;
				}
			}

			// Token: 0x170005EB RID: 1515
			// (get) Token: 0x060051B7 RID: 20919 RVA: 0x006F9065 File Offset: 0x006F7265
			public int Start
			{
				get
				{
					return this._start;
				}
			}

			// Token: 0x060051B8 RID: 20920 RVA: 0x006F906D File Offset: 0x006F726D
			public Sequence(FrameEvent frameEvent, int start, int duration)
			{
				this._frameEvent = frameEvent;
				this._start = start;
				this._duration = duration;
			}

			// Token: 0x040078C5 RID: 30917
			private FrameEvent _frameEvent;

			// Token: 0x040078C6 RID: 30918
			private int _duration;

			// Token: 0x040078C7 RID: 30919
			private int _start;
		}
	}
}
