using System;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B23 RID: 2851
	public abstract class ASoundEffectBasedAudioTrack : IAudioTrack, IDisposable
	{
		// Token: 0x06005250 RID: 21072 RVA: 0x006FC41C File Offset: 0x006FA61C
		public ASoundEffectBasedAudioTrack()
		{
		}

		// Token: 0x06005251 RID: 21073 RVA: 0x006FC444 File Offset: 0x006FA644
		protected void CreateSoundEffect(int sampleRate, AudioChannels channels)
		{
			this._sampleRate = sampleRate;
			this._channels = channels;
			this._soundEffectInstance = new DynamicSoundEffectInstance(this._sampleRate, this._channels);
		}

		// Token: 0x06005252 RID: 21074 RVA: 0x006FC46B File Offset: 0x006FA66B
		private void _soundEffectInstance_BufferNeeded(object sender, EventArgs e)
		{
			this.PrepareBuffer();
		}

		// Token: 0x06005253 RID: 21075 RVA: 0x006FC473 File Offset: 0x006FA673
		public void Update()
		{
			if (!this.IsPlaying || this._soundEffectInstance.PendingBufferCount >= 8)
			{
				return;
			}
			this.PrepareBuffer();
		}

		// Token: 0x06005254 RID: 21076 RVA: 0x006FC494 File Offset: 0x006FA694
		protected void ResetBuffer()
		{
			for (int i = 0; i < this._bufferToSubmit.Length; i++)
			{
				this._bufferToSubmit[i] = 0;
			}
		}

		// Token: 0x06005255 RID: 21077 RVA: 0x006FC4C0 File Offset: 0x006FA6C0
		protected void PrepareBuffer()
		{
			for (int i = 0; i < 2; i++)
			{
				this.ReadAheadPutAChunkIntoTheBuffer();
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06005256 RID: 21078 RVA: 0x006FC4DF File Offset: 0x006FA6DF
		public bool IsPlaying
		{
			get
			{
				return this._soundEffectInstance.State == SoundState.Playing;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06005257 RID: 21079 RVA: 0x006FC4EF File Offset: 0x006FA6EF
		public bool IsStopped
		{
			get
			{
				return this._soundEffectInstance.State == SoundState.Stopped;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06005258 RID: 21080 RVA: 0x006FC4FF File Offset: 0x006FA6FF
		public bool IsPaused
		{
			get
			{
				return this._soundEffectInstance.State == SoundState.Paused;
			}
		}

		// Token: 0x06005259 RID: 21081 RVA: 0x006FC50F File Offset: 0x006FA70F
		public void Stop(AudioStopOptions options)
		{
			this._soundEffectInstance.Stop(options == AudioStopOptions.Immediate);
		}

		// Token: 0x0600525A RID: 21082 RVA: 0x006FC520 File Offset: 0x006FA720
		public void Play()
		{
			this.PrepareToPlay();
			this._soundEffectInstance.Play();
		}

		// Token: 0x0600525B RID: 21083 RVA: 0x006FC533 File Offset: 0x006FA733
		public void Pause()
		{
			this._soundEffectInstance.Pause();
		}

		// Token: 0x0600525C RID: 21084 RVA: 0x006FC540 File Offset: 0x006FA740
		public void SetVariable(string variableName, float value)
		{
			if (variableName == "Volume")
			{
				float volume = this.ReMapVolumeToMatchXact(value);
				this._soundEffectInstance.Volume = volume;
				return;
			}
			if (variableName == "Pitch")
			{
				this._soundEffectInstance.Pitch = value;
				return;
			}
			if (!(variableName == "Pan"))
			{
				return;
			}
			this._soundEffectInstance.Pan = value;
		}

		// Token: 0x0600525D RID: 21085 RVA: 0x006FC5A4 File Offset: 0x006FA7A4
		private float ReMapVolumeToMatchXact(float musicVolume)
		{
			double num = 31.0 * (double)musicVolume - 25.0 - 11.94;
			return (float)Math.Pow(10.0, num / 20.0);
		}

		// Token: 0x0600525E RID: 21086 RVA: 0x006FC5EC File Offset: 0x006FA7EC
		public void Resume()
		{
			this._soundEffectInstance.Resume();
		}

		// Token: 0x0600525F RID: 21087 RVA: 0x006FC5F9 File Offset: 0x006FA7F9
		protected virtual void PrepareToPlay()
		{
			this.ResetBuffer();
		}

		// Token: 0x06005260 RID: 21088
		public abstract void Reuse();

		// Token: 0x06005261 RID: 21089 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void ReadAheadPutAChunkIntoTheBuffer()
		{
		}

		// Token: 0x06005262 RID: 21090
		public abstract void Dispose();

		// Token: 0x04007902 RID: 30978
		protected const int bufferLength = 4096;

		// Token: 0x04007903 RID: 30979
		protected const int bufferCountPerSubmit = 2;

		// Token: 0x04007904 RID: 30980
		protected const int buffersToCoverFor = 8;

		// Token: 0x04007905 RID: 30981
		protected byte[] _bufferToSubmit = new byte[4096];

		// Token: 0x04007906 RID: 30982
		protected float[] _temporaryBuffer = new float[2048];

		// Token: 0x04007907 RID: 30983
		private int _sampleRate;

		// Token: 0x04007908 RID: 30984
		private AudioChannels _channels;

		// Token: 0x04007909 RID: 30985
		protected DynamicSoundEffectInstance _soundEffectInstance;
	}
}
