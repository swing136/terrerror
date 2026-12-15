using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Microsoft.Xna.Framework.Audio;
using ReLogic.Content.Sources;

namespace Terraria.Audio
{
	// Token: 0x02000B2B RID: 2859
	public class LegacyAudioSystem : IAudioSystem, IDisposable
	{
		// Token: 0x060052AD RID: 21165 RVA: 0x006FC764 File Offset: 0x006FA964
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

		// Token: 0x060052AE RID: 21166 RVA: 0x006FC81C File Offset: 0x006FAA1C
		public void UseSources(List<IContentSource> sourcesFromLowestToHighest)
		{
			this.FileSources = sourcesFromLowestToHighest;
			this.LoadFromSources();
		}

		// Token: 0x060052AF RID: 21167 RVA: 0x006FC82C File Offset: 0x006FAA2C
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

		// Token: 0x060052B0 RID: 21168 RVA: 0x006FC874 File Offset: 0x006FAA74
		private IAudioTrack FindReplacementTrack(List<IContentSource> sources, string assetPath)
		{
			IAudioTrack audioTrack = null;
			for (int i = 0; i < sources.Count; i++)
			{
				IContentSource contentSource = sources[i];
				if (contentSource.HasAsset(assetPath))
				{
					string extension = contentSource.GetExtension(assetPath);
					try
					{
						IAudioTrack audioTrack2 = null;
						if (!(extension == ".ogg"))
						{
							if (!(extension == ".wav"))
							{
								if (extension == ".mp3")
								{
									audioTrack2 = new MP3AudioTrack(contentSource.OpenStream(assetPath));
								}
							}
							else
							{
								audioTrack2 = new WAVAudioTrack(contentSource.OpenStream(assetPath));
							}
						}
						else
						{
							audioTrack2 = new OGGAudioTrack(contentSource.OpenStream(assetPath));
						}
						if (audioTrack2 != null)
						{
							if (audioTrack != null)
							{
								audioTrack.Dispose();
							}
							audioTrack = audioTrack2;
						}
					}
					catch
					{
						string textToShow = "A resource pack failed to load " + assetPath + "!";
						Main.IssueReporter.AddReport(textToShow);
						Main.IssueReporterIndicator.AttemptLettingPlayerKnow();
					}
				}
			}
			return audioTrack;
		}

		// Token: 0x060052B1 RID: 21169 RVA: 0x006FC960 File Offset: 0x006FAB60
		public ReadOnlyCollection<RendererDetail> VeryExpensiveWayToGetAllAudioRenderers()
		{
			AudioEngine audioEngine = new AudioEngine("Content\\TerrariaMusic.xgs");
			ReadOnlyCollection<RendererDetail> rendererDetails = audioEngine.RendererDetails;
			audioEngine.Dispose();
			return rendererDetails;
		}

		// Token: 0x060052B2 RID: 21170 RVA: 0x006FC984 File Offset: 0x006FAB84
		public LegacyAudioSystem()
		{
			this.Init("");
		}

		// Token: 0x060052B3 RID: 21171 RVA: 0x006FC998 File Offset: 0x006FAB98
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

		// Token: 0x060052B4 RID: 21172 RVA: 0x006FCA52 File Offset: 0x006FAC52
		public IEnumerator PrepareWaveBank()
		{
			while (!this.WaveBank.IsPrepared)
			{
				this.Engine.Update();
				yield return null;
			}
			yield break;
		}

		// Token: 0x060052B5 RID: 21173 RVA: 0x006FCA64 File Offset: 0x006FAC64
		public void LoadCue(int cueIndex, string cueName)
		{
			CueAudioTrack cueAudioTrack = new CueAudioTrack(this.SoundBank, cueName);
			this.TrackNamesByIndex[cueIndex] = cueName;
			this.DefaultTrackByIndex[cueIndex] = cueAudioTrack;
			this.AudioTracks[cueIndex] = cueAudioTrack;
		}

		// Token: 0x060052B6 RID: 21174 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void UpdateMisc()
		{
		}

		// Token: 0x060052B7 RID: 21175 RVA: 0x006FCAA4 File Offset: 0x006FACA4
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

		// Token: 0x060052B8 RID: 21176 RVA: 0x006FCB2C File Offset: 0x006FAD2C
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

		// Token: 0x060052B9 RID: 21177 RVA: 0x006FCBA8 File Offset: 0x006FADA8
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

		// Token: 0x060052BA RID: 21178 RVA: 0x006FCC88 File Offset: 0x006FAE88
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

		// Token: 0x060052BB RID: 21179 RVA: 0x006FCD12 File Offset: 0x006FAF12
		public bool IsTrackPlaying(int trackIndex)
		{
			return this.WaveBank.IsPrepared && this.AudioTracks[trackIndex] != null && this.AudioTracks[trackIndex].IsPlaying;
		}

		// Token: 0x060052BC RID: 21180 RVA: 0x006FCD3C File Offset: 0x006FAF3C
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

		// Token: 0x060052BD RID: 21181 RVA: 0x006FCE08 File Offset: 0x006FB008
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

		// Token: 0x060052BE RID: 21182 RVA: 0x006FCEC3 File Offset: 0x006FB0C3
		public void UpdateAudioEngine()
		{
			this.Engine.Update();
		}

		// Token: 0x060052BF RID: 21183 RVA: 0x006FCED0 File Offset: 0x006FB0D0
		public void SetPlayCallback(int trackIndex, AudioTrackPlayCallback callback)
		{
			this.PlayCallbacks[trackIndex] = callback;
		}

		// Token: 0x060052C0 RID: 21184 RVA: 0x006FCEDB File Offset: 0x006FB0DB
		public void Dispose()
		{
			this.SoundBank.Dispose();
			this.WaveBank.Dispose();
			this.Engine.Dispose();
		}

		// Token: 0x060052C1 RID: 21185 RVA: 0x006FCEFE File Offset: 0x006FB0FE
		public List<RendererDetail> GetAvailableAudioRenderers()
		{
			List<RendererDetail> list = new List<RendererDetail>();
			list.AddRange(this.VeryExpensiveWayToGetAllAudioRenderers());
			return list;
		}

		// Token: 0x060052C2 RID: 21186 RVA: 0x006FCF14 File Offset: 0x006FB114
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

		// Token: 0x04007911 RID: 30993
		public IAudioTrack[] AudioTracks;

		// Token: 0x04007912 RID: 30994
		public int MusicReplayDelay;

		// Token: 0x04007913 RID: 30995
		public AudioEngine Engine;

		// Token: 0x04007914 RID: 30996
		public SoundBank SoundBank;

		// Token: 0x04007915 RID: 30997
		public WaveBank WaveBank;

		// Token: 0x04007916 RID: 30998
		public Dictionary<int, string> TrackNamesByIndex;

		// Token: 0x04007917 RID: 30999
		public Dictionary<int, IAudioTrack> DefaultTrackByIndex;

		// Token: 0x04007918 RID: 31000
		public List<IContentSource> FileSources;

		// Token: 0x04007919 RID: 31001
		public int[] TrackLoopCounts;

		// Token: 0x0400791A RID: 31002
		public AudioTrackPlayCallback[] PlayCallbacks;
	}
}
