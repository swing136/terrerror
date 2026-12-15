using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B32 RID: 2866
	public static class SoundInstanceGarbageCollector
	{
		// Token: 0x060052FB RID: 21243 RVA: 0x007008FC File Offset: 0x006FEAFC
		public static void Track(SoundEffectInstance sound)
		{
			if (Program.IsFna)
			{
				SoundInstanceGarbageCollector._activeSounds.Add(sound);
			}
		}

		// Token: 0x060052FC RID: 21244 RVA: 0x00700910 File Offset: 0x006FEB10
		public static void Update()
		{
			for (int i = 0; i < SoundInstanceGarbageCollector._activeSounds.Count; i++)
			{
				if (SoundInstanceGarbageCollector._activeSounds[i] == null)
				{
					SoundInstanceGarbageCollector._activeSounds.RemoveAt(i);
					i--;
				}
				else if (SoundInstanceGarbageCollector._activeSounds[i].State == SoundState.Stopped)
				{
					SoundInstanceGarbageCollector._activeSounds[i].Dispose();
					SoundInstanceGarbageCollector._activeSounds.RemoveAt(i);
					i--;
				}
			}
		}

		// Token: 0x04007976 RID: 31094
		private static readonly List<SoundEffectInstance> _activeSounds = new List<SoundEffectInstance>(128);
	}
}
