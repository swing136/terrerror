using System;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B29 RID: 2857
	public interface IAudioTrack : IDisposable
	{
		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06005297 RID: 21143
		bool IsPlaying { get; }

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06005298 RID: 21144
		bool IsStopped { get; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06005299 RID: 21145
		bool IsPaused { get; }

		// Token: 0x0600529A RID: 21146
		void Stop(AudioStopOptions options);

		// Token: 0x0600529B RID: 21147
		void Play();

		// Token: 0x0600529C RID: 21148
		void Pause();

		// Token: 0x0600529D RID: 21149
		void SetVariable(string variableName, float value);

		// Token: 0x0600529E RID: 21150
		void Resume();

		// Token: 0x0600529F RID: 21151
		void Reuse();

		// Token: 0x060052A0 RID: 21152
		void Update();
	}
}
