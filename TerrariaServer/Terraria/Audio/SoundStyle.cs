using System;
using Microsoft.Xna.Framework.Audio;
using Terraria.Utilities;

namespace Terraria.Audio
{
	// Token: 0x02000B32 RID: 2866
	public abstract class SoundStyle
	{
		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06005308 RID: 21256 RVA: 0x006FF040 File Offset: 0x006FD240
		public float Volume
		{
			get
			{
				return this._volume;
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06005309 RID: 21257 RVA: 0x006FF048 File Offset: 0x006FD248
		public float PitchVariance
		{
			get
			{
				return this._pitchVariance;
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x0600530A RID: 21258 RVA: 0x006FF050 File Offset: 0x006FD250
		public SoundType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x0600530B RID: 21259
		public abstract bool IsTrackable { get; }

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x0600530C RID: 21260
		public abstract int MaxTrackedInstances { get; }

		// Token: 0x0600530D RID: 21261 RVA: 0x006FF058 File Offset: 0x006FD258
		public SoundStyle(float volume, float pitchVariance, SoundType type = SoundType.Sound)
		{
			this._volume = volume;
			this._pitchVariance = pitchVariance;
			this._type = type;
		}

		// Token: 0x0600530E RID: 21262 RVA: 0x006FF075 File Offset: 0x006FD275
		public SoundStyle(SoundType type = SoundType.Sound)
		{
			this._volume = 1f;
			this._pitchVariance = 0f;
			this._type = type;
		}

		// Token: 0x0600530F RID: 21263 RVA: 0x006FF09A File Offset: 0x006FD29A
		public float GetRandomPitch()
		{
			return SoundStyle._random.NextFloat() * this.PitchVariance - this.PitchVariance * 0.5f;
		}

		// Token: 0x06005310 RID: 21264
		public abstract SoundEffect GetRandomSound();

		// Token: 0x04007970 RID: 31088
		private static UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x04007971 RID: 31089
		private float _volume;

		// Token: 0x04007972 RID: 31090
		private float _pitchVariance;

		// Token: 0x04007973 RID: 31091
		private SoundType _type;
	}
}
