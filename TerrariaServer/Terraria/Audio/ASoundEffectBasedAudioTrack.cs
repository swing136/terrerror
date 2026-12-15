using System;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B22 RID: 2850
	public abstract class ASoundEffectBasedAudioTrack : IAudioTrack, IDisposable
	{
		// Token: 0x06005247 RID: 21063 RVA: 0x006FA6F0 File Offset: 0x006F88F0
		public ASoundEffectBasedAudioTrack()
		{
		}

		// Token: 0x06005248 RID: 21064 RVA: 0x006FA718 File Offset: 0x006F8918
		protected void CreateSoundEffect(int sampleRate, AudioChannels channels)
		{
			this._sampleRate = sampleRate;
			this._channels = channels;
			this._soundEffectInstance = new DynamicSoundEffectInstance(this._sampleRate, this._channels);
		}

		// Token: 0x06005249 RID: 21065 RVA: 0x006FA73F File Offset: 0x006F893F
		private void _soundEffectInstance_BufferNeeded(object sender, EventArgs e)
		{
			this.PrepareBuffer();
		}

		// Token: 0x0600524A RID: 21066 RVA: 0x006FA747 File Offset: 0x006F8947
		public void Update()
		{
			if (!this.IsPlaying || this._soundEffectInstance.PendingBufferCount >= 8)
			{
				return;
			}
			this.PrepareBuffer();
		}

		// Token: 0x0600524B RID: 21067 RVA: 0x006FA768 File Offset: 0x006F8968
		protected void ResetBuffer()
		{
			for (int i = 0; i < this._bufferToSubmit.Length; i++)
			{
				this._bufferToSubmit[i] = 0;
			}
		}

		// Token: 0x0600524C RID: 21068 RVA: 0x006FA794 File Offset: 0x006F8994
		protected void PrepareBuffer()
		{
			for (int i = 0; i < 2; i++)
			{
				this.ReadAheadPutAChunkIntoTheBuffer();
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x0600524D RID: 21069 RVA: 0x006FA7B3 File Offset: 0x006F89B3
		public bool IsPlaying
		{
			get
			{
				return this._soundEffectInstance.State == SoundState.Playing;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x0600524E RID: 21070 RVA: 0x006FA7C3 File Offset: 0x006F89C3
		public bool IsStopped
		{
			get
			{
				return this._soundEffectInstance.State == SoundState.Stopped;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x0600524F RID: 21071 RVA: 0x006FA7D3 File Offset: 0x006F89D3
		public bool IsPaused
		{
			get
			{
				return this._soundEffectInstance.State == SoundState.Paused;
			}
		}

		// Token: 0x06005250 RID: 21072 RVA: 0x006FA7E3 File Offset: 0x006F89E3
		public void Stop(AudioStopOptions options)
		{
			this._soundEffectInstance.Stop(options == AudioStopOptions.Immediate);
		}

		// Token: 0x06005251 RID: 21073 RVA: 0x006FA7F4 File Offset: 0x006F89F4
		public void Play()
		{
			this.PrepareToPlay();
			this._soundEffectInstance.Play();
		}

		// Token: 0x06005252 RID: 21074 RVA: 0x006FA807 File Offset: 0x006F8A07
		public void Pause()
		{
			this._soundEffectInstance.Pause();
		}

		// Token: 0x06005253 RID: 21075 RVA: 0x006FA814 File Offset: 0x006F8A14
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

		// Token: 0x06005254 RID: 21076 RVA: 0x006FA878 File Offset: 0x006F8A78
		private float ReMapVolumeToMatchXact(float musicVolume)
		{
			double num = 31.0 * (double)musicVolume - 25.0 - 11.94;
			return (float)Math.Pow(10.0, num / 20.0);
		}

		// Token: 0x06005255 RID: 21077 RVA: 0x006FA8C0 File Offset: 0x006F8AC0
		public void Resume()
		{
			this._soundEffectInstance.Resume();
		}

		// Token: 0x06005256 RID: 21078 RVA: 0x006FA8CD File Offset: 0x006F8ACD
		protected virtual void PrepareToPlay()
		{
			this.ResetBuffer();
		}

		// Token: 0x06005257 RID: 21079
		public abstract void Reuse();

		// Token: 0x06005258 RID: 21080 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void ReadAheadPutAChunkIntoTheBuffer()
		{
		}

		// Token: 0x06005259 RID: 21081
		public abstract void Dispose();

		// Token: 0x040078FB RID: 30971
		protected const int bufferLength = 4096;

		// Token: 0x040078FC RID: 30972
		protected const int bufferCountPerSubmit = 2;

		// Token: 0x040078FD RID: 30973
		protected const int buffersToCoverFor = 8;

		// Token: 0x040078FE RID: 30974
		protected byte[] _bufferToSubmit = new byte[4096];

		// Token: 0x040078FF RID: 30975
		protected float[] _temporaryBuffer = new float[2048];

		// Token: 0x04007900 RID: 30976
		private int _sampleRate;

		// Token: 0x04007901 RID: 30977
		private AudioChannels _channels;

		// Token: 0x04007902 RID: 30978
		protected DynamicSoundEffectInstance _soundEffectInstance;
	}
}
