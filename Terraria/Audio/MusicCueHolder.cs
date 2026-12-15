using System;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B30 RID: 2864
	public class MusicCueHolder
	{
		// Token: 0x060052E7 RID: 21223 RVA: 0x00700564 File Offset: 0x006FE764
		public MusicCueHolder(SoundBank soundBank, string cueName)
		{
			this._soundBank = soundBank;
			this._cueName = cueName;
			this._loadedCue = null;
		}

		// Token: 0x060052E8 RID: 21224 RVA: 0x00700584 File Offset: 0x006FE784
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

		// Token: 0x060052E9 RID: 21225 RVA: 0x007005D8 File Offset: 0x006FE7D8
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

		// Token: 0x060052EA RID: 21226 RVA: 0x00700620 File Offset: 0x006FE820
		public void Stop()
		{
			if (this._loadedCue == null)
			{
				return;
			}
			this.SetVolume(0f);
			this._loadedCue.Stop(AudioStopOptions.Immediate);
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060052EB RID: 21227 RVA: 0x00700642 File Offset: 0x006FE842
		public bool IsPlaying
		{
			get
			{
				return this._loadedCue != null && this._loadedCue.IsPlaying;
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060052EC RID: 21228 RVA: 0x00700659 File Offset: 0x006FE859
		public bool IsOngoing
		{
			get
			{
				return this._loadedCue != null && (this._loadedCue.IsPlaying || !this._loadedCue.IsStopped);
			}
		}

		// Token: 0x060052ED RID: 21229 RVA: 0x00700682 File Offset: 0x006FE882
		public void RestartAndTryPlaying(float volume)
		{
			this.PurgeCue();
			this.TryPlaying(volume);
		}

		// Token: 0x060052EE RID: 21230 RVA: 0x00700691 File Offset: 0x006FE891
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

		// Token: 0x060052EF RID: 21231 RVA: 0x007006BA File Offset: 0x006FE8BA
		public void Play(float volume)
		{
			this.LoadTrack(false);
			this.SetVolume(volume);
			this._loadedCue.Play();
		}

		// Token: 0x060052F0 RID: 21232 RVA: 0x007006D5 File Offset: 0x006FE8D5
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

		// Token: 0x060052F1 RID: 21233 RVA: 0x0070070B File Offset: 0x006FE90B
		public void SetVolume(float volume)
		{
			this._lastSetVolume = volume;
			if (this._loadedCue != null)
			{
				this._loadedCue.SetVariable("Volume", this._lastSetVolume);
			}
		}

		// Token: 0x060052F2 RID: 21234 RVA: 0x00700732 File Offset: 0x006FE932
		private void LoadTrack(bool forceReload)
		{
			if (forceReload || this._loadedCue == null)
			{
				this._loadedCue = this._soundBank.GetCue(this._cueName);
			}
		}

		// Token: 0x0400796F RID: 31087
		private SoundBank _soundBank;

		// Token: 0x04007970 RID: 31088
		private string _cueName;

		// Token: 0x04007971 RID: 31089
		private Cue _loadedCue;

		// Token: 0x04007972 RID: 31090
		private float _lastSetVolume;
	}
}
