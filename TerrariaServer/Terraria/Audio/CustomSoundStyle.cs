using System;
using Microsoft.Xna.Framework.Audio;
using Terraria.Testing;
using Terraria.Utilities;

namespace Terraria.Audio
{
	// Token: 0x02000B23 RID: 2851
	public class CustomSoundStyle : SoundStyle
	{
		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x0600525A RID: 21082 RVA: 0x0012871C File Offset: 0x0012691C
		public override bool IsTrackable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x0600525B RID: 21083 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public override int MaxTrackedInstances
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600525C RID: 21084 RVA: 0x006FA8D5 File Offset: 0x006F8AD5
		public CustomSoundStyle(SoundEffect soundEffect, SoundType type = SoundType.Sound, float volume = 1f, float pitchVariance = 0f) : base(volume, pitchVariance, type)
		{
			this._soundEffects = new SoundEffect[]
			{
				soundEffect
			};
		}

		// Token: 0x0600525D RID: 21085 RVA: 0x006FA8F1 File Offset: 0x006F8AF1
		public CustomSoundStyle(SoundEffect[] soundEffects, SoundType type = SoundType.Sound, float volume = 1f, float pitchVariance = 0f) : base(volume, pitchVariance, type)
		{
			Invariant.Assert(soundEffects != null && soundEffects.Length != 0, "CustomSoundStyle with no effects");
			this._soundEffects = soundEffects;
		}

		// Token: 0x0600525E RID: 21086 RVA: 0x006FA919 File Offset: 0x006F8B19
		public override SoundEffect GetRandomSound()
		{
			return this._soundEffects[CustomSoundStyle.Random.Next(this._soundEffects.Length)];
		}

		// Token: 0x04007903 RID: 30979
		private static readonly UnifiedRandom Random = new UnifiedRandom();

		// Token: 0x04007904 RID: 30980
		private readonly SoundEffect[] _soundEffects;
	}
}
