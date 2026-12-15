using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Terraria.Testing;

namespace Terraria.Audio
{
	// Token: 0x02000B1F RID: 2847
	public class ActiveSound
	{
		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06005238 RID: 21048 RVA: 0x006FBF9F File Offset: 0x006FA19F
		// (set) Token: 0x06005239 RID: 21049 RVA: 0x006FBFA7 File Offset: 0x006FA1A7
		public SoundEffectInstance Sound { get; private set; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x0600523A RID: 21050 RVA: 0x006FBFB0 File Offset: 0x006FA1B0
		// (set) Token: 0x0600523B RID: 21051 RVA: 0x006FBFB8 File Offset: 0x006FA1B8
		public SoundStyle Style { get; private set; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x0600523C RID: 21052 RVA: 0x006FBFC1 File Offset: 0x006FA1C1
		public bool IsPlaying
		{
			get
			{
				return this.Sound != null && this.Sound.State == SoundState.Playing;
			}
		}

		// Token: 0x0600523D RID: 21053 RVA: 0x006FBFDB File Offset: 0x006FA1DB
		private void UseOverrides(SoundPlayOverrides overrides)
		{
			if (overrides.Volume != null)
			{
				this.Volume = overrides.Volume.Value;
			}
		}

		// Token: 0x0600523E RID: 21054 RVA: 0x006FC000 File Offset: 0x006FA200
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

		// Token: 0x0600523F RID: 21055 RVA: 0x006FC05C File Offset: 0x006FA25C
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

		// Token: 0x06005240 RID: 21056 RVA: 0x006FC0B8 File Offset: 0x006FA2B8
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

		// Token: 0x06005241 RID: 21057 RVA: 0x006FC118 File Offset: 0x006FA318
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

		// Token: 0x06005242 RID: 21058 RVA: 0x006FC180 File Offset: 0x006FA380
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

		// Token: 0x06005243 RID: 21059 RVA: 0x006FC1E9 File Offset: 0x006FA3E9
		public void Stop()
		{
			if (this.Sound != null)
			{
				this.Sound.Stop();
			}
		}

		// Token: 0x06005244 RID: 21060 RVA: 0x006FC1FE File Offset: 0x006FA3FE
		public void Pause()
		{
			if (this.Sound != null && this.Sound.State == SoundState.Playing)
			{
				this.Sound.Pause();
			}
		}

		// Token: 0x06005245 RID: 21061 RVA: 0x006FC220 File Offset: 0x006FA420
		public void Resume()
		{
			if (this.Sound != null && this.Sound.State == SoundState.Paused)
			{
				this.Sound.Resume();
			}
		}

		// Token: 0x06005246 RID: 21062 RVA: 0x006FC244 File Offset: 0x006FA444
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

		// Token: 0x06005247 RID: 21063 RVA: 0x006FC2A0 File Offset: 0x006FA4A0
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

		// Token: 0x040078F9 RID: 30969
		public readonly bool IsGlobal;

		// Token: 0x040078FA RID: 30970
		public Vector2 Position;

		// Token: 0x040078FB RID: 30971
		public float Volume;

		// Token: 0x040078FC RID: 30972
		public float Pitch;

		// Token: 0x040078FE RID: 30974
		public ActiveSound.LoopedPlayCondition Condition;

		// Token: 0x02000B20 RID: 2848
		// (Invoke) Token: 0x06005249 RID: 21065
		public delegate bool LoopedPlayCondition();
	}
}
