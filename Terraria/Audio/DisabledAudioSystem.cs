using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using ReLogic.Content.Sources;

namespace Terraria.Audio
{
	// Token: 0x02000B24 RID: 2852
	public class DisabledAudioSystem : IAudioSystem, IDisposable
	{
		// Token: 0x06005263 RID: 21091 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void LoadFromSources()
		{
		}

		// Token: 0x06005264 RID: 21092 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void UseSources(List<IContentSource> sources)
		{
		}

		// Token: 0x06005265 RID: 21093 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Update()
		{
		}

		// Token: 0x06005266 RID: 21094 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void UpdateMisc()
		{
		}

		// Token: 0x06005268 RID: 21096 RVA: 0x006FC601 File Offset: 0x006FA801
		public IEnumerator PrepareWaveBank()
		{
			yield break;
		}

		// Token: 0x06005269 RID: 21097 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void LoadCue(int cueIndex, string cueName)
		{
		}

		// Token: 0x0600526A RID: 21098 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void PauseAll()
		{
		}

		// Token: 0x0600526B RID: 21099 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ResumeAll()
		{
		}

		// Token: 0x0600526C RID: 21100 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void UpdateAmbientCueState(int i, bool gameIsActive, ref float trackVolume, float systemVolume)
		{
		}

		// Token: 0x0600526D RID: 21101 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void UpdateAmbientCueTowardStopping(int i, float stoppingSpeed, ref float trackVolume, float systemVolume)
		{
		}

		// Token: 0x0600526E RID: 21102 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public bool IsTrackPlaying(int trackIndex)
		{
			return false;
		}

		// Token: 0x0600526F RID: 21103 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void UpdateCommonTrack(bool active, int i, float totalVolume, ref float tempFade)
		{
		}

		// Token: 0x06005270 RID: 21104 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void UpdateCommonTrackTowardStopping(int i, float totalVolume, ref float tempFade, bool isMainTrackAudible)
		{
		}

		// Token: 0x06005271 RID: 21105 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void UpdateAudioEngine()
		{
		}

		// Token: 0x06005272 RID: 21106 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void SetPlayCallback(int trackIndex, AudioTrackPlayCallback callback)
		{
		}

		// Token: 0x06005273 RID: 21107 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Dispose()
		{
		}

		// Token: 0x06005274 RID: 21108 RVA: 0x006FC609 File Offset: 0x006FA809
		public List<RendererDetail> GetAvailableAudioRenderers()
		{
			return new List<RendererDetail>();
		}

		// Token: 0x06005275 RID: 21109 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ChangeAudioDevice(string deviceId)
		{
		}
	}
}
