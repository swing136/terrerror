using System;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B2E RID: 2862
	public class MusicCueHolder
	{
		// Token: 0x060052DA RID: 21210 RVA: 0x006FE6CD File Offset: 0x006FC8CD
		public MusicCueHolder(SoundBank soundBank, string cueName)
		{
			this._soundBank = soundBank;
			this._cueName = cueName;
			this._loadedCue = null;
		}

		// Token: 0x060052DB RID: 21211 RVA: 0x006FE6EC File Offset: 0x006FC8EC
		public void Pause()
		{
			if (this._loadedCue == null)
			{
				return;
			}
			if (this._loadedCue.IsPaused)
			{
				return;
			}
			if (!this._loadedCue.IsPlaying)
			{
				return;
			}
			try
			{
				this._loadedCue.Pause();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060052DC RID: 21212 RVA: 0x006FE740 File Offset: 0x006FC940
		public void Resume()
		{
			if (this._loadedCue == null)
			{
				return;
			}
			if (!this._loadedCue.IsPaused)
			{
				return;
			}
			try
			{
				this._loadedCue.Resume();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060052DD RID: 21213 RVA: 0x006FE788 File Offset: 0x006FC988
		public void Stop()
		{
			if (this._loadedCue == null)
			{
				return;
			}
			this.SetVolume(0f);
			this._loadedCue.Stop(AudioStopOptions.Immediate);
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060052DE RID: 21214 RVA: 0x006FE7AA File Offset: 0x006FC9AA
		public bool IsPlaying
		{
			get
			{
				return this._loadedCue != null && this._loadedCue.IsPlaying;
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060052DF RID: 21215 RVA: 0x006FE7C1 File Offset: 0x006FC9C1
		public bool IsOngoing
		{
			get
			{
				return this._loadedCue != null && (this._loadedCue.IsPlaying || !this._loadedCue.IsStopped);
			}
		}

		// Token: 0x060052E0 RID: 21216 RVA: 0x006FE7EA File Offset: 0x006FC9EA
		public void RestartAndTryPlaying(float volume)
		{
			this.PurgeCue();
			this.TryPlaying(volume);
		}

		// Token: 0x060052E1 RID: 21217 RVA: 0x006FE7F9 File Offset: 0x006FC9F9
		private void PurgeCue()
		{
			if (this._loadedCue == null)
			{
				return;
			}
			this._loadedCue.Stop(AudioStopOptions.Immediate);
			this._loadedCue.Dispose();
			this._loadedCue = null;
		}

		// Token: 0x060052E2 RID: 21218 RVA: 0x006FE822 File Offset: 0x006FCA22
		public void Play(float volume)
		{
			this.LoadTrack(false);
			this.SetVolume(volume);
			this._loadedCue.Play();
		}

		// Token: 0x060052E3 RID: 21219 RVA: 0x006FE83D File Offset: 0x006FCA3D
		public void TryPlaying(float volume)
		{
			this.LoadTrack(false);
			if (!this._loadedCue.IsPrepared)
			{
				return;
			}
			this.SetVolume(volume);
			if (!this._loadedCue.IsPlaying)
			{
				this._loadedCue.Play();
			}
		}

		// Token: 0x060052E4 RID: 21220 RVA: 0x006FE873 File Offset: 0x006FCA73
		public void SetVolume(float volume)
		{
			this._lastSetVolume = volume;
			if (this._loadedCue != null)
			{
				this._loadedCue.SetVariable("Volume", this._lastSetVolume);
			}
		}

		// Token: 0x060052E5 RID: 21221 RVA: 0x006FE89A File Offset: 0x006FCA9A
		private void LoadTrack(bool forceReload)
		{
			if (forceReload || this._loadedCue == null)
			{
				this._loadedCue = this._soundBank.GetCue(this._cueName);
			}
		}

		// Token: 0x04007966 RID: 31078
		private SoundBank _soundBank;

		// Token: 0x04007967 RID: 31079
		private string _cueName;

		// Token: 0x04007968 RID: 31080
		private Cue _loadedCue;

		// Token: 0x04007969 RID: 31081
		private float _lastSetVolume;
	}
}
