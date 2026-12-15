using System;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B29 RID: 2857
	public class CueAudioTrack : IAudioTrack, IDisposable
	{
		// Token: 0x06005298 RID: 21144 RVA: 0x006FA989 File Offset: 0x006F8B89
		public CueAudioTrack(SoundBank bank, string cueName)
		{
			this._soundBank = bank;
			this._cueName = cueName;
			this.Reuse();
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06005299 RID: 21145 RVA: 0x006FA9A5 File Offset: 0x006F8BA5
		public bool IsPlaying
		{
			get
			{
				return this._cue.IsPlaying;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x0600529A RID: 21146 RVA: 0x006FA9B2 File Offset: 0x006F8BB2
		public bool IsStopped
		{
			get
			{
				return this._cue.IsStopped;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x0600529B RID: 21147 RVA: 0x006FA9BF File Offset: 0x006F8BBF
		public bool IsPaused
		{
			get
			{
				return this._cue.IsPaused;
			}
		}

		// Token: 0x0600529C RID: 21148 RVA: 0x006FA9CC File Offset: 0x006F8BCC
		public void Stop(AudioStopOptions options)
		{
			this._cue.Stop(options);
		}

		// Token: 0x0600529D RID: 21149 RVA: 0x006FA9DA File Offset: 0x006F8BDA
		public void Play()
		{
			this._cue.Play();
		}

		// Token: 0x0600529E RID: 21150 RVA: 0x006FA9E7 File Offset: 0x006F8BE7
		public void SetVariable(string variableName, float value)
		{
			this._cue.SetVariable(variableName, value);
		}

		// Token: 0x0600529F RID: 21151 RVA: 0x006FA9F6 File Offset: 0x006F8BF6
		public void Resume()
		{
			this._cue.Resume();
		}

		// Token: 0x060052A0 RID: 21152 RVA: 0x006FAA03 File Offset: 0x006F8C03
		public void Reuse()
		{
			if (this._cue != null)
			{
				this.Stop(AudioStopOptions.Immediate);
			}
			this._cue = this._soundBank.GetCue(this._cueName);
		}

		// Token: 0x060052A1 RID: 21153 RVA: 0x006FAA2B File Offset: 0x006F8C2B
		public void Pause()
		{
			this._cue.Pause();
		}

		// Token: 0x060052A2 RID: 21154 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Dispose()
		{
		}

		// Token: 0x060052A3 RID: 21155 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Update()
		{
		}

		// Token: 0x04007907 RID: 30983
		private Cue _cue;

		// Token: 0x04007908 RID: 30984
		private string _cueName;

		// Token: 0x04007909 RID: 30985
		private SoundBank _soundBank;
	}
}
