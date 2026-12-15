using System;
using Microsoft.Xna.Framework.Audio;
using Terraria.Testing;
using Terraria.Utilities;

namespace Terraria.Audio
{
	// Token: 0x02000B2E RID: 2862
	public class LegacySoundStyle : SoundStyle
	{
		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x060052D4 RID: 21204 RVA: 0x0070025C File Offset: 0x006FE45C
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

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060052D5 RID: 21205 RVA: 0x0070028B File Offset: 0x006FE48B
		public override bool IsTrackable
		{
			get
			{
				return this.SoundId == 42;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060052D6 RID: 21206 RVA: 0x00700297 File Offset: 0x006FE497
		public override int MaxTrackedInstances
		{
			get
			{
				return this._maxTrackedInstances;
			}
		}

		// Token: 0x060052D7 RID: 21207 RVA: 0x0070029F File Offset: 0x006FE49F
		public LegacySoundStyle(int soundId, int style, SoundType type = SoundType.Sound, int maxTrackedInstances = 0) : base(type)
		{
			this._style = style;
			this.Variations = 1;
			this.SoundId = soundId;
			this._maxTrackedInstances = maxTrackedInstances;
		}

		// Token: 0x060052D8 RID: 21208 RVA: 0x007002C5 File Offset: 0x006FE4C5
		public LegacySoundStyle(int soundId, int style, int variations, SoundType type = SoundType.Sound, int maxTrackedInstances = 0) : base(type)
		{
			Invariant.Assert(variations > 0, "Sounds should always have at least one variation, as it is inclusive of the base sound.");
			this._style = style;
			this.Variations = variations;
			this.SoundId = soundId;
			this._maxTrackedInstances = maxTrackedInstances;
		}

		// Token: 0x060052D9 RID: 21209 RVA: 0x007002FA File Offset: 0x006FE4FA
		private LegacySoundStyle(int soundId, int style, int variations, SoundType type, float volume, float pitchVariance, int maxTrackedInstances) : base(volume, pitchVariance, type)
		{
			Invariant.Assert(variations > 0, "Sounds should always have at least one variation, as it is inclusive of the base sound.");
			this._style = style;
			this.Variations = variations;
			this.SoundId = soundId;
			this._maxTrackedInstances = maxTrackedInstances;
		}

		// Token: 0x060052DA RID: 21210 RVA: 0x00700333 File Offset: 0x006FE533
		public LegacySoundStyle WithVolume(float volume)
		{
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, base.Type, volume, base.PitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052DB RID: 21211 RVA: 0x00700360 File Offset: 0x006FE560
		public LegacySoundStyle WithVolumePerceived(float volume)
		{
			float num = 1.6609f;
			float volume2 = (float)Math.Pow((double)volume, (double)num);
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, base.Type, volume2, base.PitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052DC RID: 21212 RVA: 0x007003A8 File Offset: 0x006FE5A8
		public LegacySoundStyle WithPitchVariance(float pitchVariance)
		{
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, base.Type, base.Volume, pitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052DD RID: 21213 RVA: 0x007003D4 File Offset: 0x006FE5D4
		public LegacySoundStyle AsMusic()
		{
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, SoundType.Music, base.Volume, base.PitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052DE RID: 21214 RVA: 0x00700400 File Offset: 0x006FE600
		public LegacySoundStyle AsAmbient()
		{
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, SoundType.Ambient, base.Volume, base.PitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052DF RID: 21215 RVA: 0x0070042C File Offset: 0x006FE62C
		public LegacySoundStyle AsSound()
		{
			return new LegacySoundStyle(this.SoundId, this._style, this.Variations, SoundType.Sound, base.Volume, base.PitchVariance, this.MaxTrackedInstances);
		}

		// Token: 0x060052E0 RID: 21216 RVA: 0x00700458 File Offset: 0x006FE658
		public bool Includes(int soundId, int style)
		{
			return this.SoundId == soundId && style >= this._style && style < this._style + this.Variations;
		}

		// Token: 0x060052E1 RID: 21217 RVA: 0x0070047E File Offset: 0x006FE67E
		public override SoundEffect GetRandomSound()
		{
			Invariant.Assert(this.SoundId == 42, "GetRandomSound only works with \"trackable\" sounds.");
			if (this.IsTrackable)
			{
				return SoundEngine.GetTrackableSoundByStyleId(this.Style);
			}
			return null;
		}

		// Token: 0x04007968 RID: 31080
		private static readonly UnifiedRandom Random = new UnifiedRandom();

		// Token: 0x04007969 RID: 31081
		private readonly int _style;

		// Token: 0x0400796A RID: 31082
		public readonly int Variations;

		// Token: 0x0400796B RID: 31083
		public readonly int SoundId;

		// Token: 0x0400796C RID: 31084
		public readonly int _maxTrackedInstances;
	}
}
