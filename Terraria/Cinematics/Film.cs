using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Cinematics
{
	// Token: 0x02000B01 RID: 2817
	public class Film
	{
		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x060051AC RID: 20908 RVA: 0x006FAADE File Offset: 0x006F8CDE
		public int Frame
		{
			get
			{
				return this._frame;
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060051AD RID: 20909 RVA: 0x006FAAE6 File Offset: 0x006F8CE6
		public int FrameCount
		{
			get
			{
				return this._frameCount;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060051AE RID: 20910 RVA: 0x006FAAEE File Offset: 0x006F8CEE
		public int AppendPoint
		{
			get
			{
				return this._nextSequenceAppendTime;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060051AF RID: 20911 RVA: 0x006FAAF6 File Offset: 0x006F8CF6
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
		}

		// Token: 0x060051B0 RID: 20912 RVA: 0x006FAAFE File Offset: 0x006F8CFE
		public void AddSequence(int start, int duration, FrameEvent frameEvent)
		{
			this._sequences.Add(new Film.Sequence(frameEvent, start, duration));
			this._nextSequenceAppendTime = Math.Max(this._nextSequenceAppendTime, start + duration);
			this._frameCount = Math.Max(this._frameCount, start + duration);
		}

		// Token: 0x060051B1 RID: 20913 RVA: 0x006FAB3B File Offset: 0x006F8D3B
		public void AppendSequence(int duration, FrameEvent frameEvent)
		{
			this.AddSequence(this._nextSequenceAppendTime, duration, frameEvent);
		}

		// Token: 0x060051B2 RID: 20914 RVA: 0x006FAB4C File Offset: 0x006F8D4C
		public void AddSequences(int start, int duration, params FrameEvent[] frameEvents)
		{
			foreach (FrameEvent frameEvent in frameEvents)
			{
				this.AddSequence(start, duration, frameEvent);
			}
		}

		// Token: 0x060051B3 RID: 20915 RVA: 0x006FAB78 File Offset: 0x006F8D78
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

		// Token: 0x060051B4 RID: 20916 RVA: 0x006FABDB File Offset: 0x006F8DDB
		public void AppendEmptySequence(int duration)
		{
			this.AddSequence(this._nextSequenceAppendTime, duration, new FrameEvent(Film.EmptyFrameEvent));
		}

		// Token: 0x060051B5 RID: 20917 RVA: 0x006FABF6 File Offset: 0x006F8DF6
		public void AppendKeyFrame(FrameEvent frameEvent)
		{
			this.AddKeyFrame(this._nextSequenceAppendTime, frameEvent);
		}

		// Token: 0x060051B6 RID: 20918 RVA: 0x006FAC08 File Offset: 0x006F8E08
		public void AppendKeyFrames(params FrameEvent[] frameEvents)
		{
			int nextSequenceAppendTime = this._nextSequenceAppendTime;
			foreach (FrameEvent frameEvent in frameEvents)
			{
				this._sequences.Add(new Film.Sequence(frameEvent, nextSequenceAppendTime, 1));
			}
			this._frameCount = Math.Max(this._frameCount, nextSequenceAppendTime + 1);
		}

		// Token: 0x060051B7 RID: 20919 RVA: 0x006FAC57 File Offset: 0x006F8E57
		public void AddKeyFrame(int frame, FrameEvent frameEvent)
		{
			this._sequences.Add(new Film.Sequence(frameEvent, frame, 1));
			this._frameCount = Math.Max(this._frameCount, frame + 1);
		}

		// Token: 0x060051B8 RID: 20920 RVA: 0x006FAC80 File Offset: 0x006F8E80
		public void AddKeyFrames(int frame, params FrameEvent[] frameEvents)
		{
			foreach (FrameEvent frameEvent in frameEvents)
			{
				this.AddKeyFrame(frame, frameEvent);
			}
		}

		// Token: 0x060051B9 RID: 20921 RVA: 0x006FACAC File Offset: 0x006F8EAC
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

		// Token: 0x060051BA RID: 20922 RVA: 0x006FAD60 File Offset: 0x006F8F60
		public virtual void OnBegin()
		{
			this._isActive = true;
		}

		// Token: 0x060051BB RID: 20923 RVA: 0x006FAD69 File Offset: 0x006F8F69
		public virtual void OnEnd()
		{
			this._isActive = false;
		}

		// Token: 0x060051BC RID: 20924 RVA: 0x0000B7AA File Offset: 0x000099AA
		private static void EmptyFrameEvent(FrameEventData evt)
		{
		}

		// Token: 0x040078C7 RID: 30919
		private int _frame;

		// Token: 0x040078C8 RID: 30920
		private int _frameCount;

		// Token: 0x040078C9 RID: 30921
		private int _nextSequenceAppendTime;

		// Token: 0x040078CA RID: 30922
		private bool _isActive;

		// Token: 0x040078CB RID: 30923
		private List<Film.Sequence> _sequences = new List<Film.Sequence>();

		// Token: 0x02000B02 RID: 2818
		private class Sequence
		{
			// Token: 0x170005E8 RID: 1512
			// (get) Token: 0x060051BE RID: 20926 RVA: 0x006FAD85 File Offset: 0x006F8F85
			public FrameEvent Event
			{
				get
				{
					return this._frameEvent;
				}
			}

			// Token: 0x170005E9 RID: 1513
			// (get) Token: 0x060051BF RID: 20927 RVA: 0x006FAD8D File Offset: 0x006F8F8D
			public int Duration
			{
				get
				{
					return this._duration;
				}
			}

			// Token: 0x170005EA RID: 1514
			// (get) Token: 0x060051C0 RID: 20928 RVA: 0x006FAD95 File Offset: 0x006F8F95
			public int Start
			{
				get
				{
					return this._start;
				}
			}

			// Token: 0x060051C1 RID: 20929 RVA: 0x006FAD9D File Offset: 0x006F8F9D
			public Sequence(FrameEvent frameEvent, int start, int duration)
			{
				this._frameEvent = frameEvent;
				this._start = start;
				this._duration = duration;
			}

			// Token: 0x040078CC RID: 30924
			private FrameEvent _frameEvent;

			// Token: 0x040078CD RID: 30925
			private int _duration;

			// Token: 0x040078CE RID: 30926
			private int _start;
		}
	}
}
