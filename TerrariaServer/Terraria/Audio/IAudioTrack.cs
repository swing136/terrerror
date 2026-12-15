using System;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B28 RID: 2856
	public interface IAudioTrack : IDisposable
	{
		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x0600528E RID: 21134
		bool IsPlaying { get; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x0600528F RID: 21135
		bool IsStopped { get; }

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06005290 RID: 21136
		bool IsPaused { get; }

		// Token: 0x06005291 RID: 21137
		void Stop(AudioStopOptions options);

		// Token: 0x06005292 RID: 21138
		void Play();

		// Token: 0x06005293 RID: 21139
		void Pause();

		// Token: 0x06005294 RID: 21140
		void SetVariable(string variableName, float value);

		// Token: 0x06005295 RID: 21141
		void Resume();

		// Token: 0x06005296 RID: 21142
		void Reuse();

		// Token: 0x06005297 RID: 21143
		void Update();
	}
}
