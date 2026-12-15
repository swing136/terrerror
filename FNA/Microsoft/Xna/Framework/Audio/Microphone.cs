using System;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x02000155 RID: 341
	public class Microphone
	{
		// Token: 0x17000389 RID: 905
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x0003E553 File Offset: 0x0003C753
		public static ReadOnlyCollection<Microphone> All
		{
			get
			{
				if (Microphone.micList == null)
				{
					Microphone.micList = new ReadOnlyCollection<Microphone>(FNAPlatform.GetMicrophones());
				}
				return Microphone.micList;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x0003E575 File Offset: 0x0003C775
		public static Microphone Default
		{
			get
			{
				if (Microphone.All.Count == 0)
				{
					return null;
				}
				return Microphone.All[0];
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x0003E590 File Offset: 0x0003C790
		// (set) Token: 0x06001830 RID: 6192 RVA: 0x0003E598 File Offset: 0x0003C798
		public TimeSpan BufferDuration
		{
			get
			{
				return this.bufferDuration;
			}
			set
			{
				if (value.Milliseconds < 100 || value.Milliseconds > 1000 || value.Milliseconds % 10 != 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.bufferDuration = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001831 RID: 6193 RVA: 0x0003E5CC File Offset: 0x0003C7CC
		public bool IsHeadset
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06001832 RID: 6194 RVA: 0x0003E5CF File Offset: 0x0003C7CF
		public int SampleRate
		{
			get
			{
				return 44100;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06001833 RID: 6195 RVA: 0x0003E5D6 File Offset: 0x0003C7D6
		// (set) Token: 0x06001834 RID: 6196 RVA: 0x0003E5DE File Offset: 0x0003C7DE
		public MicrophoneState State { get; private set; }

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06001835 RID: 6197 RVA: 0x0003E5E8 File Offset: 0x0003C7E8
		// (remove) Token: 0x06001836 RID: 6198 RVA: 0x0003E620 File Offset: 0x0003C820
		public event EventHandler<EventArgs> BufferReady;

		// Token: 0x06001837 RID: 6199 RVA: 0x0003E655 File Offset: 0x0003C855
		internal Microphone(uint id, string name)
		{
			this.handle = id;
			this.Name = name;
			this.bufferDuration = TimeSpan.FromSeconds(1.0);
			this.State = MicrophoneState.Stopped;
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x0003E686 File Offset: 0x0003C886
		public int GetData(byte[] buffer)
		{
			return this.GetData(buffer, 0, buffer.Length);
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x0003E694 File Offset: 0x0003C894
		public int GetData(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentException("buffer is null!");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentException("offset");
			}
			if (count <= 0 || offset + count > buffer.Length)
			{
				throw new ArgumentException("count");
			}
			return FNAPlatform.GetMicrophoneSamples(this.handle, buffer, offset, count);
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x0003E6EE File Offset: 0x0003C8EE
		public TimeSpan GetSampleDuration(int sizeInBytes)
		{
			return SoundEffect.GetSampleDuration(sizeInBytes, this.SampleRate, AudioChannels.Mono);
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x0003E6FD File Offset: 0x0003C8FD
		public int GetSampleSizeInBytes(TimeSpan duration)
		{
			return SoundEffect.GetSampleSizeInBytes(duration, this.SampleRate, AudioChannels.Mono);
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x0003E70C File Offset: 0x0003C90C
		public void Start()
		{
			FNAPlatform.StartMicrophone(this.handle);
			this.State = MicrophoneState.Started;
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x0003E725 File Offset: 0x0003C925
		public void Stop()
		{
			FNAPlatform.StopMicrophone(this.handle);
			this.State = MicrophoneState.Stopped;
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x0003E73E File Offset: 0x0003C93E
		internal void CheckBuffer()
		{
			if (this.BufferReady != null && this.GetSampleDuration(FNAPlatform.GetMicrophoneQueuedBytes(this.handle)) > this.bufferDuration)
			{
				this.BufferReady(this, EventArgs.Empty);
			}
		}

		// Token: 0x04000B10 RID: 2832
		public readonly string Name;

		// Token: 0x04000B11 RID: 2833
		private TimeSpan bufferDuration;

		// Token: 0x04000B12 RID: 2834
		private uint handle;

		// Token: 0x04000B13 RID: 2835
		internal static ReadOnlyCollection<Microphone> micList;

		// Token: 0x04000B15 RID: 2837
		internal const int SAMPLERATE = 44100;
	}
}
