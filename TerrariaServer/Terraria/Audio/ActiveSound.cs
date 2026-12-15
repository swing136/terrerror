using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Terraria.Testing;

namespace Terraria.Audio
{
	// Token: 0x02000B1E RID: 2846
	public class ActiveSound
	{
		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x0600522F RID: 21039 RVA: 0x006FA273 File Offset: 0x006F8473
		// (set) Token: 0x06005230 RID: 21040 RVA: 0x006FA27B File Offset: 0x006F847B
		public SoundEffectInstance Sound { get; private set; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06005231 RID: 21041 RVA: 0x006FA284 File Offset: 0x006F8484
		// (set) Token: 0x06005232 RID: 21042 RVA: 0x006FA28C File Offset: 0x006F848C
		public SoundStyle Style { get; private set; }

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06005233 RID: 21043 RVA: 0x006FA295 File Offset: 0x006F8495
		public bool IsPlaying
		{
			get
			{
				return this.Sound != null && this.Sound.State == SoundState.Playing;
			}
		}

		// Token: 0x06005234 RID: 21044 RVA: 0x006FA2AF File Offset: 0x006F84AF
		private void UseOverrides(SoundPlayOverrides overrides)
		{
			if (overrides.Volume != null)
			{
				this.Volume = overrides.Volume.Value;
			}
		}

		// Token: 0x06005235 RID: 21045 RVA: 0x006FA2D4 File Offset: 0x006F84D4
		public ActiveSound(SoundStyle style, Vector2 position, SoundPlayOverrides overrides)
		{
			Invariant.Assert(style.IsTrackable, "Only trackable sounds may be used here.");
			this.Position = position;
			this.Volume = 1f;
			this.Pitch = style.PitchVariance;
			this.IsGlobal = false;
			this.Style = style;
			this.UseOverrides(overrides);
			this.Play();
		}

		// Token: 0x06005236 RID: 21046 RVA: 0x006FA330 File Offset: 0x006F8530
		public ActiveSound(SoundStyle style)
		{
			Invariant.Assert(style.IsTrackable, "Only trackable sounds may be used here.");
			this.Position = Vector2.Zero;
			this.Volume = 1f;
			this.Pitch = style.PitchVariance;
			this.IsGlobal = true;
			this.Style = style;
			this.Play();
		}

		// Token: 0x06005237 RID: 21047 RVA: 0x006FA38C File Offset: 0x006F858C
		public ActiveSound(SoundStyle style, Vector2 position, ActiveSound.LoopedPlayCondition condition, SoundPlayOverrides overrides)
		{
			Invariant.Assert(style.IsTrackable, "Only trackable sounds may be used here.");
			this.Position = position;
			this.Volume = 1f;
			this.Pitch = style.PitchVariance;
			this.IsGlobal = false;
			this.Style = style;
			this.UseOverrides(overrides);
			this.PlayLooped(condition);
		}

		// Token: 0x06005238 RID: 21048 RVA: 0x006FA3EC File Offset: 0x006F85EC
		private void Play()
		{
			SoundEffectInstance soundEffectInstance = this.Style.GetRandomSound().CreateInstance();
			this.Sound = soundEffectInstance;
			soundEffectInstance.Pitch += this.Style.GetRandomPitch();
			this.Pitch = soundEffectInstance.Pitch;
			soundEffectInstance.Volume = this.DetermineIntendedVolume();
			soundEffectInstance.Play();
			SoundInstanceGarbageCollector.Track(soundEffectInstance);
			this.Update();
		}

		// Token: 0x06005239 RID: 21049 RVA: 0x006FA454 File Offset: 0x006F8654
		private void PlayLooped(ActiveSound.LoopedPlayCondition condition)
		{
			SoundEffectInstance soundEffectInstance = this.Style.GetRandomSound().CreateInstance();
			this.Sound = soundEffectInstance;
			soundEffectInstance.Pitch += this.Style.GetRandomPitch();
			this.Pitch = soundEffectInstance.Pitch;
			soundEffectInstance.IsLooped = true;
			this.Condition = condition;
			soundEffectInstance.Play();
			SoundInstanceGarbageCollector.Track(soundEffectInstance);
			this.Update();
		}

		// Token: 0x0600523A RID: 21050 RVA: 0x006FA4BD File Offset: 0x006F86BD
		public void Stop()
		{
			if (this.Sound != null)
			{
				this.Sound.Stop();
			}
		}

		// Token: 0x0600523B RID: 21051 RVA: 0x006FA4D2 File Offset: 0x006F86D2
		public void Pause()
		{
			if (this.Sound != null && this.Sound.State == SoundState.Playing)
			{
				this.Sound.Pause();
			}
		}

		// Token: 0x0600523C RID: 21052 RVA: 0x006FA4F4 File Offset: 0x006F86F4
		public void Resume()
		{
			if (this.Sound != null && this.Sound.State == SoundState.Paused)
			{
				this.Sound.Resume();
			}
		}

		// Token: 0x0600523D RID: 21053 RVA: 0x006FA518 File Offset: 0x006F8718
		public void Update()
		{
			if (this.Sound == null)
			{
				return;
			}
			if (this.Condition != null && !this.Condition())
			{
				this.Sound.Stop(true);
				return;
			}
			float volume = this.DetermineIntendedVolume();
			this.Sound.Volume = volume;
			this.Sound.Pitch = this.Pitch;
		}

		// Token: 0x0600523E RID: 21054 RVA: 0x006FA574 File Offset: 0x006F8774
		private float DetermineIntendedVolume()
		{
			float num = 1f;
			if (!this.IsGlobal)
			{
				Vector2 vector = this.Position - Main.Camera.Center;
				this.Sound.Pan = MathHelper.Clamp(vector.X / ((float)Main.MaxWorldViewSize.X * 0.5f), -1f, 1f);
				num = MathHelper.Clamp(1f - vector.Length() / LegacySoundPlayer.SoundAttenuationDistance, 0f, 1f);
			}
			num *= this.Style.Volume * this.Volume;
			switch (this.Style.Type)
			{
			case SoundType.Sound:
				num *= Main.soundVolume;
				break;
			case SoundType.Ambient:
				num *= Main.ambientVolume;
				break;
			case SoundType.Music:
				num *= Main.musicVolume;
				break;
			}
			return MathHelper.Clamp(num, 0f, 1f);
		}

		// Token: 0x040078F2 RID: 30962
		public readonly bool IsGlobal;

		// Token: 0x040078F3 RID: 30963
		public Vector2 Position;

		// Token: 0x040078F4 RID: 30964
		public float Volume;

		// Token: 0x040078F5 RID: 30965
		public float Pitch;

		// Token: 0x040078F7 RID: 30967
		public ActiveSound.LoopedPlayCondition Condition;

		// Token: 0x02000B1F RID: 2847
		// (Invoke) Token: 0x06005240 RID: 21056
		public delegate bool LoopedPlayCondition();
	}
}
