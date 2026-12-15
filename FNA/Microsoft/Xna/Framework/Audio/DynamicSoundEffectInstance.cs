using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x02000153 RID: 339
	public sealed class DynamicSoundEffectInstance : SoundEffectInstance
	{
		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001818 RID: 6168 RVA: 0x0003DEBC File Offset: 0x0003C0BC
		public int PendingBufferCount
		{
			get
			{
				return this.queuedBuffers.Count;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x0003DEC9 File Offset: 0x0003C0C9
		// (set) Token: 0x0600181A RID: 6170 RVA: 0x0003DECC File Offset: 0x0003C0CC
		public override bool IsLooped
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x0600181B RID: 6171 RVA: 0x0003DED0 File Offset: 0x0003C0D0
		// (remove) Token: 0x0600181C RID: 6172 RVA: 0x0003DF08 File Offset: 0x0003C108
		public event EventHandler<EventArgs> BufferNeeded;

		// Token: 0x0600181D RID: 6173 RVA: 0x0003DF40 File Offset: 0x0003C140
		public DynamicSoundEffectInstance(int sampleRate, AudioChannels channels) : base(null)
		{
			FAudio.FAudio_AddRef(SoundEffect.Device().Handle);
			this.sampleRate = sampleRate;
			this.channels = channels;
			this.isDynamic = true;
			this.format = default(FAudio.FAudioWaveFormatEx);
			this.format.wFormatTag = 1;
			this.format.nChannels = (ushort)channels;
			this.format.nSamplesPerSec = (uint)sampleRate;
			this.format.wBitsPerSample = 16;
			this.format.nBlockAlign = 2 * this.format.nChannels;
			this.format.nAvgBytesPerSec = (uint)this.format.nBlockAlign * this.format.nSamplesPerSec;
			this.format.cbSize = 0;
			this.queuedBuffers = new List<IntPtr>();
			this.queuedSizes = new List<uint>();
			base.InitDSPSettings((uint)this.format.nChannels);
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x0003E028 File Offset: 0x0003C228
		~DynamicSoundEffectInstance()
		{
			base.Dispose();
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x0003E054 File Offset: 0x0003C254
		public TimeSpan GetSampleDuration(int sizeInBytes)
		{
			return SoundEffect.GetSampleDuration(sizeInBytes, this.sampleRate, this.channels);
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x0003E068 File Offset: 0x0003C268
		public int GetSampleSizeInBytes(TimeSpan duration)
		{
			return SoundEffect.GetSampleSizeInBytes(duration, this.sampleRate, this.channels);
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x0003E07C File Offset: 0x0003C27C
		public override void Play()
		{
			this.Update();
			base.Play();
			List<DynamicSoundEffectInstance> streams = FrameworkDispatcher.Streams;
			lock (streams)
			{
				if (!FrameworkDispatcher.Streams.Contains(this))
				{
					FrameworkDispatcher.Streams.Add(this);
				}
			}
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x0003E0DC File Offset: 0x0003C2DC
		public void SubmitBuffer(byte[] buffer)
		{
			this.SubmitBuffer(buffer, 0, buffer.Length);
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x0003E0EC File Offset: 0x0003C2EC
		public void SubmitBuffer(byte[] buffer, int offset, int count)
		{
			IntPtr intPtr = FNAPlatform.Malloc(count);
			Marshal.Copy(buffer, offset, intPtr, count);
			List<IntPtr> obj = this.queuedBuffers;
			lock (obj)
			{
				this.queuedBuffers.Add(intPtr);
				if (base.State != SoundState.Stopped)
				{
					FAudio.FAudioBuffer faudioBuffer = default(FAudio.FAudioBuffer);
					faudioBuffer.AudioBytes = (uint)count;
					faudioBuffer.pAudioData = intPtr;
					faudioBuffer.PlayLength = faudioBuffer.AudioBytes / (uint)this.channels / (uint)(this.format.wBitsPerSample / 8);
					FAudio.FAudioSourceVoice_SubmitSourceBuffer(this.handle, ref faudioBuffer, IntPtr.Zero);
				}
				else
				{
					this.queuedSizes.Add((uint)count);
				}
			}
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x0003E1AC File Offset: 0x0003C3AC
		public void SubmitFloatBufferEXT(float[] buffer)
		{
			this.SubmitFloatBufferEXT(buffer, 0, buffer.Length);
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0003E1BC File Offset: 0x0003C3BC
		public void SubmitFloatBufferEXT(float[] buffer, int offset, int count)
		{
			if (base.State != SoundState.Stopped && this.format.wFormatTag == 1)
			{
				throw new InvalidOperationException("Submit a float buffer before Playing!");
			}
			this.format.wFormatTag = 3;
			this.format.wBitsPerSample = 32;
			this.format.nBlockAlign = 4 * this.format.nChannels;
			this.format.nAvgBytesPerSec = (uint)this.format.nBlockAlign * this.format.nSamplesPerSec;
			IntPtr intPtr = FNAPlatform.Malloc(count * 4);
			Marshal.Copy(buffer, offset, intPtr, count);
			List<IntPtr> obj = this.queuedBuffers;
			lock (obj)
			{
				this.queuedBuffers.Add(intPtr);
				if (base.State != SoundState.Stopped)
				{
					FAudio.FAudioBuffer faudioBuffer = default(FAudio.FAudioBuffer);
					faudioBuffer.AudioBytes = (uint)(count * 4);
					faudioBuffer.pAudioData = intPtr;
					faudioBuffer.PlayLength = faudioBuffer.AudioBytes / (uint)this.channels / (uint)(this.format.wBitsPerSample / 8);
					FAudio.FAudioSourceVoice_SubmitSourceBuffer(this.handle, ref faudioBuffer, IntPtr.Zero);
				}
				else
				{
					this.queuedSizes.Add((uint)(count * 4));
				}
			}
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x0003E2F8 File Offset: 0x0003C4F8
		protected override void Dispose(bool disposing)
		{
			bool flag = !base.IsDisposed;
			base.Dispose(disposing);
			if (flag)
			{
				FAudio.FAudio_Release(SoundEffect.Device().Handle);
			}
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0003E31C File Offset: 0x0003C51C
		internal void QueueInitialBuffers()
		{
			FAudio.FAudioBuffer faudioBuffer = default(FAudio.FAudioBuffer);
			List<IntPtr> obj = this.queuedBuffers;
			lock (obj)
			{
				for (int i = 0; i < this.queuedBuffers.Count; i++)
				{
					faudioBuffer.AudioBytes = this.queuedSizes[i];
					faudioBuffer.pAudioData = this.queuedBuffers[i];
					faudioBuffer.PlayLength = faudioBuffer.AudioBytes / (uint)this.channels / (uint)(this.format.wBitsPerSample / 8);
					FAudio.FAudioSourceVoice_SubmitSourceBuffer(this.handle, ref faudioBuffer, IntPtr.Zero);
				}
				this.queuedSizes.Clear();
			}
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x0003E3DC File Offset: 0x0003C5DC
		internal void ClearBuffers()
		{
			List<IntPtr> obj = this.queuedBuffers;
			lock (obj)
			{
				foreach (IntPtr ptr in this.queuedBuffers)
				{
					FNAPlatform.Free(ptr);
				}
				this.queuedBuffers.Clear();
				this.queuedSizes.Clear();
			}
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x0003E474 File Offset: 0x0003C674
		internal void Update()
		{
			if (base.State != SoundState.Playing)
			{
				return;
			}
			if (this.handle != IntPtr.Zero)
			{
				FAudio.FAudioVoiceState faudioVoiceState;
				FAudio.FAudioSourceVoice_GetState(this.handle, out faudioVoiceState, 256U);
				while ((long)this.PendingBufferCount > (long)((ulong)faudioVoiceState.BuffersQueued))
				{
					List<IntPtr> obj = this.queuedBuffers;
					lock (obj)
					{
						FNAPlatform.Free(this.queuedBuffers[0]);
						this.queuedBuffers.RemoveAt(0);
					}
				}
			}
			int num = 3 - this.PendingBufferCount;
			while (num > 0 && this.BufferNeeded != null)
			{
				this.BufferNeeded(this, null);
				num--;
			}
		}

		// Token: 0x04000B08 RID: 2824
		internal FAudio.FAudioWaveFormatEx format;

		// Token: 0x04000B09 RID: 2825
		private int sampleRate;

		// Token: 0x04000B0A RID: 2826
		private AudioChannels channels;

		// Token: 0x04000B0B RID: 2827
		private List<IntPtr> queuedBuffers;

		// Token: 0x04000B0C RID: 2828
		private List<uint> queuedSizes;

		// Token: 0x04000B0D RID: 2829
		private const int MINIMUM_BUFFER_CHECK = 3;
	}
}
