using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using ReLogic.Content.Sources;

namespace Terraria.Audio
{
	// Token: 0x02000B27 RID: 2855
	public interface IAudioSystem : IDisposable
	{
		// Token: 0x0600527D RID: 21117
		void LoadCue(int cueIndex, string cueName);

		// Token: 0x0600527E RID: 21118
		void PauseAll();

		// Token: 0x0600527F RID: 21119
		void ResumeAll();

		// Token: 0x06005280 RID: 21120
		void UpdateMisc();

		// Token: 0x06005281 RID: 21121
		void UpdateAudioEngine();

		// Token: 0x06005282 RID: 21122
		void UpdateAmbientCueState(int i, bool gameIsActive, ref float trackVolume, float systemVolume);

		// Token: 0x06005283 RID: 21123
		void UpdateAmbientCueTowardStopping(int i, float stoppingSpeed, ref float trackVolume, float systemVolume);

		// Token: 0x06005284 RID: 21124
		void UpdateCommonTrack(bool active, int i, float totalVolume, ref float tempFade);

		// Token: 0x06005285 RID: 21125
		void UpdateCommonTrackTowardStopping(int i, float totalVolume, ref float tempFade, bool isMainTrackAudible);

		// Token: 0x06005286 RID: 21126
		bool IsTrackPlaying(int trackIndex);

		// Token: 0x06005287 RID: 21127
		void UseSources(List<IContentSource> sources);

		// Token: 0x06005288 RID: 21128
		IEnumerator PrepareWaveBank();

		// Token: 0x06005289 RID: 21129
		void LoadFromSources();

		// Token: 0x0600528A RID: 21130
		void Update();

		// Token: 0x0600528B RID: 21131
		void SetPlayCallback(int trackIndex, AudioTrackPlayCallback callback);

		// Token: 0x0600528C RID: 21132
		List<RendererDetail> GetAvailableAudioRenderers();

		// Token: 0x0600528D RID: 21133
		void ChangeAudioDevice(string deviceId);
	}
}
