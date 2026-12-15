using System;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B2A RID: 2858
	public class CueAudioTrack : IAudioTrack, IDisposable
	{
		// Token: 0x060052A1 RID: 21153 RVA: 0x006FC6B4 File Offset: 0x006FA8B4
		public CueAudioTrack(SoundBank bank, string cueName)
		{
			this._soundBank = bank;
			this._cueName = cueName;
			this.Reuse();
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060052A2 RID: 21154 RVA: 0x006FC6D0 File Offset: 0x006FA8D0
		public bool IsPlaying
		{
			get
			{
				return this._cue.IsPlaying;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060052A3 RID: 21155 RVA: 0x006FC6DD File Offset: 0x006FA8DD
		public bool IsStopped
		{
			get
			{
				return this._cue.IsStopped;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060052A4 RID: 21156 RVA: 0x006FC6EA File Offset: 0x006FA8EA
		public bool IsPaused
		{
			get
			{
				return this._cue.IsPaused;
			}
		}

		// Token: 0x060052A5 RID: 21157 RVA: 0x006FC6F7 File Offset: 0x006FA8F7
		public void Stop(AudioStopOptions options)
		{
			this._cue.Stop(options);
		}

		// Token: 0x060052A6 RID: 21158 RVA: 0x006FC705 File Offset: 0x006FA905
		public void Play()
		{
			this._cue.Play();
		}

		// Token: 0x060052A7 RID: 21159 RVA: 0x006FC712 File Offset: 0x006FA912
		public void SetVariable(string variableName, float value)
		{
			this._cue.SetVariable(variableName, value);
		}

		// Token: 0x060052A8 RID: 21160 RVA: 0x006FC721 File Offset: 0x006FA921
		public void Resume()
		{
			this._cue.Resume();
		}

		// Token: 0x060052A9 RID: 21161 RVA: 0x006FC72E File Offset: 0x006FA92E
		public void Reuse()
		{
			if (this._cue != null)
			{
				this.Stop(AudioStopOptions.Immediate);
			}
			this._cue = this._soundBank.GetCue(this._cueName);
		}

		// Token: 0x060052AA RID: 21162 RVA: 0x006FC756 File Offset: 0x006FA956
		public void Pause()
		{
			this._cue.Pause();
		}

		// Token: 0x060052AB RID: 21163 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Dispose()
		{
		}

		// Token: 0x060052AC RID: 21164 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Update()
		{
		}

		// Token: 0x0400790E RID: 30990
		private Cue _cue;

		// Token: 0x0400790F RID: 30991
		private string _cueName;

		// Token: 0x04007910 RID: 30992
		private SoundBank _soundBank;
	}
}
