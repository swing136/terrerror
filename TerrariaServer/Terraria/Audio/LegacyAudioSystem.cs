using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Microsoft.Xna.Framework.Audio;
using ReLogic.Content.Sources;

namespace Terraria.Audio
{
	// Token: 0x02000B2A RID: 2858
	public class LegacyAudioSystem : IAudioSystem, IDisposable
	{
		// Token: 0x060052A4 RID: 21156 RVA: 0x006FAA38 File Offset: 0x006F8C38
		public void LoadFromSources()
		{
			List<IContentSource> fileSources = this.FileSources;
			for (int i = 0; i < this.AudioTracks.Length; i++)
			{
				string str;
				if (this.TrackNamesByIndex.TryGetValue(i, out str))
				{
					string assetPath = "Music" + Path.DirectorySeparatorChar.ToString() + str;
					IAudioTrack audioTrack = this.DefaultTrackByIndex[i];
					IAudioTrack audioTrack2 = audioTrack;
					IAudioTrack audioTrack3 = this.FindReplacementTrack(fileSources, assetPath);
					if (audioTrack3 != null)
					{
						audioTrack2 = audioTrack3;
					}
					if (this.AudioTracks[i] != audioTrack2)
					{
						this.AudioTracks[i].Stop(AudioStopOptions.Immediate);
					}
					if (this.AudioTracks[i] != audioTrack)
					{
						this.AudioTracks[i].Dispose();
					}
					this.AudioTracks[i] = audioTrack2;
				}
			}
		}

		// Token: 0x060052A5 RID: 21157 RVA: 0x006FAAF0 File Offset: 0x006F8CF0
		public void UseSources(List<IContentSource> sourcesFromLowestToHighest)
		{
			this.FileSources = sourcesFromLowestToHighest;
			this.LoadFromSources();
		}

		// Token: 0x060052A6 RID: 21158 RVA: 0x006FAB00 File Offset: 0x006F8D00
		public void Update()
		{
			if (!this.WaveBank.IsPrepared)
			{
				return;
			}
			for (int i = 0; i < this.AudioTracks.Length; i++)
			{
				if (this.AudioTracks[i] != null)
				{
					this.AudioTracks[i].Update();
				}
			}
		}

		// Token: 0x060052A7 RID: 21159 RVA: 0x006FAB48 File Offset: 0x006F8D48
		private IAudioTrack FindReplacementTrack(List<IContentSource> sources, string assetPath)
		{
			IAudioTrack result = null;
			for (int i = 0; i < sources.Count; i++)
			{
				sources[i].HasAsset(assetPath);
			}
			return result;
		}

		// Token: 0x060052A8 RID: 21160 RVA: 0x006FAB78 File Offset: 0x006F8D78
		public ReadOnlyCollection<RendererDetail> VeryExpensiveWayToGetAllAudioRenderers()
		{
			AudioEngine audioEngine = new AudioEngine("Content\\TerrariaMusic.xgs");
			ReadOnlyCollection<RendererDetail> rendererDetails = audioEngine.RendererDetails;
			audioEngine.Dispose();
			return rendererDetails;
		}

		// Token: 0x060052A9 RID: 21161 RVA: 0x006FAB9C File Offset: 0x006F8D9C
		public LegacyAudioSystem()
		{
			this.Init("");
		}

		// Token: 0x060052AA RID: 21162 RVA: 0x006FABB0 File Offset: 0x006F8DB0
		public void Init(string renderer = "")
		{
			this.Engine = new AudioEngine("Content\\TerrariaMusic.xgs", TimeSpan.FromMilliseconds(250.0), renderer);
			this.SoundBank = new SoundBank(this.Engine, "Content\\Sound Bank.xsb");
			this.Engine.Update();
			this.WaveBank = new WaveBank(this.Engine, "Content\\Wave Bank.xwb", 0, 512);
			this.Engine.Update();
			this.AudioTracks = new IAudioTrack[Main.maxMusic];
			this.TrackNamesByIndex = new Dictionary<int, string>();
			this.DefaultTrackByIndex = new Dictionary<int, IAudioTrack>();
			this.TrackLoopCounts = new int[Main.maxMusic];
			this.PlayCallbacks = new AudioTrackPlayCallback[Main.maxMusic];
		}

		// Token: 0x060052AB RID: 21163 RVA: 0x006FAC6A File Offset: 0x006F8E6A
		public IEnumerator PrepareWaveBank()
		{
			while (!this.WaveBank.IsPrepared)
			{
				this.Engine.Update();
				yield return null;
			}
			yield break;
		}

		// Token: 0x060052AC RID: 21164 RVA: 0x006FAC7C File Offset: 0x006F8E7C
		public void LoadCue(int cueIndex, string cueName)
		{
			CueAudioTrack cueAudioTrack = new CueAudioTrack(this.SoundBank, cueName);
			this.TrackNamesByIndex[cueIndex] = cueName;
			this.DefaultTrackByIndex[cueIndex] = cueAudioTrack;
			this.AudioTracks[cueIndex] = cueAudioTrack;
		}

		// Token: 0x060052AD RID: 21165 RVA: 0x0001997E File Offset: 0x00017B7E
		public void UpdateMisc()
		{
		}

		// Token: 0x060052AE RID: 21166 RVA: 0x006FACBC File Offset: 0x006F8EBC
		public void PauseAll()
		{
			if (!this.WaveBank.IsPrepared)
			{
				return;
			}
			float[] musicFade = Main.musicFade;
			for (int i = 0; i < this.AudioTracks.Length; i++)
			{
				if (this.AudioTracks[i] != null && !this.AudioTracks[i].IsPaused && this.AudioTracks[i].IsPlaying && musicFade[i] > 0f)
				{
					try
					{
						this.AudioTracks[i].Pause();
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x060052AF RID: 21167 RVA: 0x006FAD44 File Offset: 0x006F8F44
		public void ResumeAll()
		{
			if (!this.WaveBank.IsPrepared)
			{
				return;
			}
			float[] musicFade = Main.musicFade;
			for (int i = 0; i < this.AudioTracks.Length; i++)
			{
				if (this.AudioTracks[i] != null && this.AudioTracks[i].IsPaused && musicFade[i] > 0f)
				{
					try
					{
						this.AudioTracks[i].Resume();
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x060052B0 RID: 21168 RVA: 0x006FADC0 File Offset: 0x006F8FC0
		public void UpdateAmbientCueState(int i, bool gameIsActive, ref float trackVolume, float systemVolume)
		{
			if (!this.WaveBank.IsPrepared || this.AudioTracks[i] == null)
			{
				return;
			}
			if (systemVolume == 0f)
			{
				if (this.AudioTracks[i].IsPlaying)
				{
					this.AudioTracks[i].Stop(AudioStopOptions.Immediate);
					return;
				}
			}
			else
			{
				if (!this.AudioTracks[i].IsPlaying)
				{
					this.AudioTracks[i].Reuse();
					this.AudioTracks[i].Play();
					this.AudioTracks[i].SetVariable("Volume", trackVolume * systemVolume);
					return;
				}
				if (this.AudioTracks[i].IsPaused && gameIsActive)
				{
					this.AudioTracks[i].Resume();
					return;
				}
				trackVolume += 0.005f;
				if (trackVolume > 1f)
				{
					trackVolume = 1f;
				}
				this.AudioTracks[i].SetVariable("Volume", trackVolume * systemVolume);
			}
		}

		// Token: 0x060052B1 RID: 21169 RVA: 0x006FAEA0 File Offset: 0x006F90A0
		public void UpdateAmbientCueTowardStopping(int i, float stoppingSpeed, ref float trackVolume, float systemVolume)
		{
			if (!this.WaveBank.IsPrepared || this.AudioTracks[i] == null)
			{
				return;
			}
			if (!this.AudioTracks[i].IsPlaying)
			{
				trackVolume = 0f;
				return;
			}
			if (trackVolume > 0f)
			{
				trackVolume -= stoppingSpeed;
				if (trackVolume < 0f)
				{
					trackVolume = 0f;
				}
			}
			if (trackVolume <= 0f)
			{
				this.AudioTracks[i].Stop(AudioStopOptions.Immediate);
				return;
			}
			this.AudioTracks[i].SetVariable("Volume", trackVolume * systemVolume);
		}

		// Token: 0x060052B2 RID: 21170 RVA: 0x006FAF2A File Offset: 0x006F912A
		public bool IsTrackPlaying(int trackIndex)
		{
			return this.WaveBank.IsPrepared && this.AudioTracks[trackIndex] != null && this.AudioTracks[trackIndex].IsPlaying;
		}

		// Token: 0x060052B3 RID: 21171 RVA: 0x006FAF54 File Offset: 0x006F9154
		public void UpdateCommonTrack(bool active, int i, float totalVolume, ref float tempFade)
		{
			if (!this.WaveBank.IsPrepared || this.AudioTracks[i] == null)
			{
				return;
			}
			tempFade += 0.005f;
			if (tempFade > 1f)
			{
				tempFade = 1f;
			}
			if (!this.AudioTracks[i].IsPlaying && active)
			{
				this.AudioTracks[i].Reuse();
				this.AudioTracks[i].SetVariable("Volume", totalVolume);
				this.AudioTracks[i].Play();
				if (this.PlayCallbacks[i] != null)
				{
					this.PlayCallbacks[i](i, this.TrackLoopCounts[i]);
				}
				this.TrackLoopCounts[i]++;
				return;
			}
			this.AudioTracks[i].SetVariable("Volume", totalVolume);
		}

		// Token: 0x060052B4 RID: 21172 RVA: 0x006FB020 File Offset: 0x006F9220
		public void UpdateCommonTrackTowardStopping(int i, float totalVolume, ref float tempFade, bool isMainTrackAudible)
		{
			if (!this.WaveBank.IsPrepared || this.AudioTracks[i] == null)
			{
				return;
			}
			if (!this.AudioTracks[i].IsPlaying && this.AudioTracks[i].IsStopped)
			{
				tempFade = 0f;
				return;
			}
			if (isMainTrackAudible)
			{
				tempFade -= 0.005f;
			}
			else if (Main.curMusic == 0)
			{
				tempFade = 0f;
			}
			if (tempFade <= 0f)
			{
				tempFade = 0f;
				this.AudioTracks[i].SetVariable("Volume", 0f);
				this.AudioTracks[i].Stop(AudioStopOptions.Immediate);
				this.TrackLoopCounts[i] = 0;
				return;
			}
			this.AudioTracks[i].SetVariable("Volume", totalVolume);
		}

		// Token: 0x060052B5 RID: 21173 RVA: 0x006FB0DB File Offset: 0x006F92DB
		public void UpdateAudioEngine()
		{
			this.Engine.Update();
		}

		// Token: 0x060052B6 RID: 21174 RVA: 0x006FB0E8 File Offset: 0x006F92E8
		public void SetPlayCallback(int trackIndex, AudioTrackPlayCallback callback)
		{
			this.PlayCallbacks[trackIndex] = callback;
		}

		// Token: 0x060052B7 RID: 21175 RVA: 0x006FB0F3 File Offset: 0x006F92F3
		public void Dispose()
		{
			this.SoundBank.Dispose();
			this.WaveBank.Dispose();
			this.Engine.Dispose();
		}

		// Token: 0x060052B8 RID: 21176 RVA: 0x006FB116 File Offset: 0x006F9316
		public List<RendererDetail> GetAvailableAudioRenderers()
		{
			List<RendererDetail> list = new List<RendererDetail>();
			list.AddRange(this.VeryExpensiveWayToGetAllAudioRenderers());
			return list;
		}

		// Token: 0x060052B9 RID: 21177 RVA: 0x006FB12C File Offset: 0x006F932C
		public void ChangeAudioDevice(string deviceId)
		{
			this.Dispose();
			this.Init(deviceId);
			for (int i = 1; i < Main.maxMusic; i++)
			{
				this.LoadCue(i, "Music_" + i);
			}
			this.LoadFromSources();
			SoundEngine.Reload();
		}

		// Token: 0x0400790A RID: 30986
		public IAudioTrack[] AudioTracks;

		// Token: 0x0400790B RID: 30987
		public int MusicReplayDelay;

		// Token: 0x0400790C RID: 30988
		public AudioEngine Engine;

		// Token: 0x0400790D RID: 30989
		public SoundBank SoundBank;

		// Token: 0x0400790E RID: 30990
		public WaveBank WaveBank;

		// Token: 0x0400790F RID: 30991
		public Dictionary<int, string> TrackNamesByIndex;

		// Token: 0x04007910 RID: 30992
		public Dictionary<int, IAudioTrack> DefaultTrackByIndex;

		// Token: 0x04007911 RID: 30993
		public List<IContentSource> FileSources;

		// Token: 0x04007912 RID: 30994
		public int[] TrackLoopCounts;

		// Token: 0x04007913 RID: 30995
		public AudioTrackPlayCallback[] PlayCallbacks;
	}
}
