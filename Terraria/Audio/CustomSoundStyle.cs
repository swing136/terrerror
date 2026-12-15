using System;
using Microsoft.Xna.Framework.Audio;
using Terraria.Testing;
using Terraria.Utilities;

namespace Terraria.Audio
{
	// Token: 0x02000B26 RID: 2854
	public class CustomSoundStyle : SoundStyle
	{
		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x0600527C RID: 21116 RVA: 0x0003AE5D File Offset: 0x0003905D
		public override bool IsTrackable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x0600527D RID: 21117 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public override int MaxTrackedInstances
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600527E RID: 21118 RVA: 0x006FC649 File Offset: 0x006FA849
		public CustomSoundStyle(SoundEffect soundEffect, SoundType type = SoundType.Sound, float volume = 1f, float pitchVariance = 0f) : base(volume, pitchVariance, type)
		{
			this._soundEffects = new SoundEffect[]
			{
				soundEffect
			};
		}

		// Token: 0x0600527F RID: 21119 RVA: 0x006FC665 File Offset: 0x006FA865
		public CustomSoundStyle(SoundEffect[] soundEffects, SoundType type = SoundType.Sound, float volume = 1f, float pitchVariance = 0f) : base(volume, pitchVariance, type)
		{
			Invariant.Assert(soundEffects != null && soundEffects.Length != 0, "CustomSoundStyle with no effects");
			this._soundEffects = soundEffects;
		}

		// Token: 0x06005280 RID: 21120 RVA: 0x006FC68D File Offset: 0x006FA88D
		public override SoundEffect GetRandomSound()
		{
			return this._soundEffects[CustomSoundStyle.Random.Next(this._soundEffects.Length)];
		}

		// Token: 0x0400790C RID: 30988
		private static readonly UnifiedRandom Random = new UnifiedRandom();

		// Token: 0x0400790D RID: 30989
		private readonly SoundEffect[] _soundEffects;
	}
}
