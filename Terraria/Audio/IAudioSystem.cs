using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using ReLogic.Content.Sources;

namespace Terraria.Audio
{
	// Token: 0x02000B28 RID: 2856
	public interface IAudioSystem : IDisposable
	{
		// Token: 0x06005286 RID: 21126
		void LoadCue(int cueIndex, string cueName);

		// Token: 0x06005287 RID: 21127
		void PauseAll();

		// Token: 0x06005288 RID: 21128
		void ResumeAll();

		// Token: 0x06005289 RID: 21129
		void UpdateMisc();

		// Token: 0x0600528A RID: 21130
		void UpdateAudioEngine();

		// Token: 0x0600528B RID: 21131
		void UpdateAmbientCueState(int i, bool gameIsActive, ref float trackVolume, float systemVolume);

		// Token: 0x0600528C RID: 21132
		void UpdateAmbientCueTowardStopping(int i, float stoppingSpeed, ref float trackVolume, float systemVolume);

		// Token: 0x0600528D RID: 21133
		void UpdateCommonTrack(bool active, int i, float totalVolume, ref float tempFade);

		// Token: 0x0600528E RID: 21134
		void UpdateCommonTrackTowardStopping(int i, float totalVolume, ref float tempFade, bool isMainTrackAudible);

		// Token: 0x0600528F RID: 21135
		bool IsTrackPlaying(int trackIndex);

		// Token: 0x06005290 RID: 21136
		void UseSources(List<IContentSource> sources);

		// Token: 0x06005291 RID: 21137
		IEnumerator PrepareWaveBank();

		// Token: 0x06005292 RID: 21138
		void LoadFromSources();

		// Token: 0x06005293 RID: 21139
		void Update();

		// Token: 0x06005294 RID: 21140
		void SetPlayCallback(int trackIndex, AudioTrackPlayCallback callback);

		// Token: 0x06005295 RID: 21141
		List<RendererDetail> GetAvailableAudioRenderers();

		// Token: 0x06005296 RID: 21142
		void ChangeAudioDevice(string deviceId);
	}
}
