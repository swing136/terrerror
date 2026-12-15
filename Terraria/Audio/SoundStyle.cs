using System;
using Microsoft.Xna.Framework.Audio;
using Terraria.Utilities;

namespace Terraria.Audio
{
	// Token: 0x02000B35 RID: 2869
	public abstract class SoundStyle
	{
		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x0600530A RID: 21258 RVA: 0x00700D3C File Offset: 0x006FEF3C
		public float Volume
		{
			get
			{
				return this._volume;
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x0600530B RID: 21259 RVA: 0x00700D44 File Offset: 0x006FEF44
		public float PitchVariance
		{
			get
			{
				return this._pitchVariance;
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x0600530C RID: 21260 RVA: 0x00700D4C File Offset: 0x006FEF4C
		public SoundType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x0600530D RID: 21261
		public abstract bool IsTrackable { get; }

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x0600530E RID: 21262
		public abstract int MaxTrackedInstances { get; }

		// Token: 0x0600530F RID: 21263 RVA: 0x00700D54 File Offset: 0x006FEF54
		public SoundStyle(float volume, float pitchVariance, SoundType type = SoundType.Sound)
		{
			this._volume = volume;
			this._pitchVariance = pitchVariance;
			this._type = type;
		}

		// Token: 0x06005310 RID: 21264 RVA: 0x00700D71 File Offset: 0x006FEF71
		public SoundStyle(SoundType type = SoundType.Sound)
		{
			this._volume = 1f;
			this._pitchVariance = 0f;
			this._type = type;
		}

		// Token: 0x06005311 RID: 21265 RVA: 0x00700D96 File Offset: 0x006FEF96
		public float GetRandomPitch()
		{
			return SoundStyle._random.NextFloat() * this.PitchVariance - this.PitchVariance * 0.5f;
		}

		// Token: 0x06005312 RID: 21266
		public abstract SoundEffect GetRandomSound();

		// Token: 0x0400797C RID: 31100
		private static UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x0400797D RID: 31101
		private float _volume;

		// Token: 0x0400797E RID: 31102
		private float _pitchVariance;

		// Token: 0x0400797F RID: 31103
		private SoundType _type;
	}
}
