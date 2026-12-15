using System;
using Microsoft.Xna.Framework.Audio;
using Terraria.Testing;
using Terraria.Utilities;

namespace Terraria.Audio
{
	// Token: 0x02000B2D RID: 2861
	public class LegacySoundStyle : SoundStyle
	{
		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060052CB RID: 21195 RVA: 0x006FE474 File Offset: 0x006FC674
		public int Style
		{
			get
			{
				if (this.Variations != 1)
				{
					return LegacySoundStyle.Random.Next(this._style, this._style + this.Variations);
				}
				return this._style;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060052CC RID: 21196 RVA: 0x006FE4A3 File Offset: 0x006FC6A3
		public override bool IsTrackable
		{
			get
			{
				return this.SoundId == 42;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060052CD RID: 21197 RVA: 0x006FE4AF File Offset: 0x006FC6AF
		public override int MaxTrackedInstances
		{
			get
			{
				return this._maxTrackedInstances;
			}
		}

		// Token: 0x060052CE RID: 21198 RVA: 0x006FE4B7 File Offset: 0x006FC6B7
		public LegacySoundStyle(int soundId, int style, SoundType type = SoundType.Sound, int maxTrackedInstances = 0) : base(type)
		{
			this._style = style;
			this.Variations = 1;
			this.SoundId = soundId;
			this._maxTrackedInstances = maxTrackedInstances;
		}

		// Token: 0x060052CF RID: 21199 RVA: 0x006FE4DD File Offset: 0x006FC6DD
		public LegacySoundStyle(int soundId, int style, int variations, SoundType type = SoundType.Sound, int maxTrackedInstances = 0) : base(type)
		{
			Invariant.Assert(variations > 0, "Sounds should always have at least one variation, as it is inclusive of the base sound.");
			this._style = style;
			this.Variations = variations;
			this.SoundId = soundId;
			this._maxTrackedInstances = maxTrackedInstances;
		}

		// Token: 0x060052D0 RID: 21200 RVA: 0x006FE512 File Offset: 0x006FC712
		private LegacySoundStyle(int soundId, int style, int variations, SoundType type, float volume, float pitchVariance, int maxTrackedInstances) : base(volume, pitchVariance, type)
		{
			Invariant.Assert(variations > 0, "Sounds should always have at least one variation, as it is inclusive of the base sound.");
			this._style = style;
			this.Variations = variations;
			this.SoundId = soundId;
			this._maxTrackedInstances = maxTrackedInstances;
		}

		// Token: 0x060052D1 RID: 21201 RVA: 0x006FE54B File Offset: 0x006FC74B
		public LegacySoundStyle WithVolume(float volume)
		{
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, base.Type, volume, base.PitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052D2 RID: 21202 RVA: 0x006FE578 File Offset: 0x006FC778
		public LegacySoundStyle WithVolumePerceived(float volume)
		{
			float num = 1.6609f;
			float volume2 = (float)Math.Pow((double)volume, (double)num);
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, base.Type, volume2, base.PitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052D3 RID: 21203 RVA: 0x006FE5C0 File Offset: 0x006FC7C0
		public LegacySoundStyle WithPitchVariance(float pitchVariance)
		{
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, base.Type, base.Volume, pitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052D4 RID: 21204 RVA: 0x006FE5EC File Offset: 0x006FC7EC
		public LegacySoundStyle AsMusic()
		{
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, SoundType.Music, base.Volume, base.PitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052D5 RID: 21205 RVA: 0x006FE618 File Offset: 0x006FC818
		public LegacySoundStyle AsAmbient()
		{
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, SoundType.Ambient, base.Volume, base.PitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052D6 RID: 21206 RVA: 0x006FE644 File Offset: 0x006FC844
		public LegacySoundStyle AsSound()
		{
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, SoundType.Sound, base.Volume, base.PitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052D7 RID: 21207 RVA: 0x006FE670 File Offset: 0x006FC870
		public bool Includes(int soundId, int style)
		{
			return this.SoundId == soundId && style >= this._style && style < this._style + this.Variations;
		}

		// Token: 0x060052D8 RID: 21208 RVA: 0x006FE696 File Offset: 0x006FC896
		public override SoundEffect GetRandomSound()
		{
			Invariant.Assert(this.SoundId == 42, "GetRandomSound only works with \"trackable\" sounds.");
			if (this.IsTrackable)
			{
				return SoundEngine.GetTrackableSoundByStyleId(this.Style);
			}
			return null;
		}

		// Token: 0x04007961 RID: 31073
		private static readonly UnifiedRandom Random = new UnifiedRandom();

		// Token: 0x04007962 RID: 31074
		private readonly int _style;

		// Token: 0x04007963 RID: 31075
		public readonly int Variations;

		// Token: 0x04007964 RID: 31076
		public readonly int SoundId;

		// Token: 0x04007965 RID: 31077
		public readonly int _maxTrackedInstances;
	}
}
