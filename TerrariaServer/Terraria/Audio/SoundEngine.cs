using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using ReLogic.Utilities;

namespace Terraria.Audio
{
	// Token: 0x02000B2F RID: 2863
	public static class SoundEngine
	{
		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x060052E6 RID: 21222 RVA: 0x006FE8BE File Offset: 0x006FCABE
		// (set) Token: 0x060052E7 RID: 21223 RVA: 0x006FE8C5 File Offset: 0x006FCAC5
		public static bool IsAudioSupported { get; private set; }

		// Token: 0x060052E8 RID: 21224 RVA: 0x006FE8D0 File Offset: 0x006FCAD0
		public static IAudioSystem Initialize()
		{
			SoundEngine.IsAudioSupported = SoundEngine.TestAudioSupport();
			try
			{
				if (SoundEngine.IsAudioSupported)
				{
					return new LegacyAudioSystem();
				}
			}
			catch (Exception)
			{
				SoundEngine.IsAudioSupported = false;
			}
			return new DisabledAudioSystem();
		}

		// Token: 0x060052E9 RID: 21225 RVA: 0x006FE918 File Offset: 0x006FCB18
		public static void Load(IServiceProvider services)
		{
			if (!SoundEngine.IsAudioSupported)
			{
				return;
			}
			SoundEngine.LegacySoundPlayer = new LegacySoundPlayer(services);
			SoundEngine.SoundPlayer = new SoundPlayer();
		}

		// Token: 0x060052EA RID: 21226 RVA: 0x006FE938 File Offset: 0x006FCB38
		public static void Update()
		{
			if (!SoundEngine.IsAudioSupported)
			{
				return;
			}
			if (Main.audioSystem != null)
			{
				Main.audioSystem.UpdateAudioEngine();
			}
			SoundInstanceGarbageCollector.Update();
			bool pauseSounds = FocusHelper.PauseSounds;
			if (!SoundEngine.AreSoundsPaused && pauseSounds)
			{
				SoundEngine.SoundPlayer.PauseAll();
			}
			else if (SoundEngine.AreSoundsPaused && !pauseSounds)
			{
				SoundEngine.SoundPlayer.ResumeAll();
			}
			SoundEngine.AreSoundsPaused = pauseSounds;
			SoundEngine.SoundPlayer.Update();
		}

		// Token: 0x060052EB RID: 21227 RVA: 0x006FE9A5 File Offset: 0x006FCBA5
		public static void Reload()
		{
			if (!SoundEngine.IsAudioSupported)
			{
				return;
			}
			if (SoundEngine.LegacySoundPlayer != null)
			{
				SoundEngine.LegacySoundPlayer.Reload();
			}
			if (SoundEngine.SoundPlayer != null)
			{
				SoundEngine.SoundPlayer.Reload();
			}
		}

		// Token: 0x060052EC RID: 21228 RVA: 0x006FE9D1 File Offset: 0x006FCBD1
		public static void PlaySound(int type, Vector2 position, int style = 1, float pitchOffset = 0f)
		{
			SoundEngine.PlaySound(type, (int)position.X, (int)position.Y, style, 1f, pitchOffset);
		}

		// Token: 0x060052ED RID: 21229 RVA: 0x006FE9EF File Offset: 0x006FCBEF
		public static SoundEffectInstance PlaySound(LegacySoundStyle type, Vector2 position, float pitchOffset = 0f, float volumeScale = 1f)
		{
			return SoundEngine.PlaySound(type, (int)position.X, (int)position.Y, pitchOffset, volumeScale);
		}

		// Token: 0x060052EE RID: 21230 RVA: 0x006FEA07 File Offset: 0x006FCC07
		public static SoundEffectInstance PlaySound(LegacySoundStyle type, int x = -1, int y = -1, float pitchOffset = 0f, float volumeScale = 1f)
		{
			if (type == null)
			{
				return null;
			}
			return SoundEngine.PlaySound(type.SoundId, x, y, type.Style, type.Volume * volumeScale, pitchOffset + type.GetRandomPitch());
		}

		// Token: 0x060052EF RID: 21231 RVA: 0x006FEA32 File Offset: 0x006FCC32
		public static SoundEffectInstance PlaySound(int type, int x = -1, int y = -1, int Style = 1, float volumeScale = 1f, float pitchOffset = 0f)
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return null;
			}
			return SoundEngine.LegacySoundPlayer.PlaySound(type, x, y, Style, volumeScale, pitchOffset);
		}

		// Token: 0x060052F0 RID: 21232 RVA: 0x006FEA56 File Offset: 0x006FCC56
		public static ActiveSound GetActiveSound(SlotId id)
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return null;
			}
			return SoundEngine.SoundPlayer.GetActiveSound(id);
		}

		// Token: 0x060052F1 RID: 21233 RVA: 0x006FEA74 File Offset: 0x006FCC74
		public static SlotId PlayTrackedSound(SoundStyle style, Vector2 position, SoundPlayOverrides overrides = default(SoundPlayOverrides))
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return SlotId.Invalid;
			}
			if (style.MaxTrackedInstances > 0 && SoundEngine.SoundPlayer.GetActiveSoundCount(style) >= style.MaxTrackedInstances)
			{
				return SlotId.Invalid;
			}
			return SoundEngine.SoundPlayer.Play(style, position, overrides);
		}

		// Token: 0x060052F2 RID: 21234 RVA: 0x006FEAC4 File Offset: 0x006FCCC4
		public static SlotId PlayTrackedLoopedSound(SoundStyle style, Vector2 position, ActiveSound.LoopedPlayCondition loopingCondition = null, SoundPlayOverrides overrides = default(SoundPlayOverrides))
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return SlotId.Invalid;
			}
			return SoundEngine.SoundPlayer.PlayLooped(style, position, loopingCondition, overrides);
		}

		// Token: 0x060052F3 RID: 21235 RVA: 0x006FEAE8 File Offset: 0x006FCCE8
		public static SlotId PlayTrackedSound(SoundStyle style)
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return SlotId.Invalid;
			}
			return SoundEngine.SoundPlayer.Play(style);
		}

		// Token: 0x060052F4 RID: 21236 RVA: 0x006FEB09 File Offset: 0x006FCD09
		public static void StopTrackedSounds()
		{
			if (!Main.dedServ && SoundEngine.IsAudioSupported)
			{
				SoundEngine.SoundPlayer.StopAll();
			}
		}

		// Token: 0x060052F5 RID: 21237 RVA: 0x006FEB23 File Offset: 0x006FCD23
		public static SoundEffect GetTrackableSoundByStyleId(int id)
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return null;
			}
			return SoundEngine.LegacySoundPlayer.GetTrackableSoundByStyleId(id);
		}

		// Token: 0x060052F6 RID: 21238 RVA: 0x006FEB40 File Offset: 0x006FCD40
		public static void StopAmbientSounds()
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return;
			}
			if (SoundEngine.LegacySoundPlayer != null)
			{
				SoundEngine.LegacySoundPlayer.StopAmbientSounds();
			}
		}

		// Token: 0x060052F7 RID: 21239 RVA: 0x006FEB62 File Offset: 0x006FCD62
		public static ActiveSound FindActiveSound(SoundStyle style)
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return null;
			}
			return SoundEngine.SoundPlayer.FindActiveSound(style);
		}

		// Token: 0x060052F8 RID: 21240 RVA: 0x006FEB80 File Offset: 0x006FCD80
		private static bool TestAudioSupport()
		{
			byte[] buffer = new byte[]
			{
				82,
				73,
				70,
				70,
				158,
				0,
				0,
				0,
				87,
				65,
				86,
				69,
				102,
				109,
				116,
				32,
				16,
				0,
				0,
				0,
				1,
				0,
				1,
				0,
				68,
				172,
				0,
				0,
				136,
				88,
				1,
				0,
				2,
				0,
				16,
				0,
				76,
				73,
				83,
				84,
				26,
				0,
				0,
				0,
				73,
				78,
				70,
				79,
				73,
				83,
				70,
				84,
				14,
				0,
				0,
				0,
				76,
				97,
				118,
				102,
				53,
				54,
				46,
				52,
				48,
				46,
				49,
				48,
				49,
				0,
				100,
				97,
				116,
				97,
				88,
				0,
				0,
				0,
				0,
				0,
				126,
				4,
				240,
				8,
				64,
				13,
				95,
				17,
				67,
				21,
				217,
				24,
				23,
				28,
				240,
				30,
				94,
				33,
				84,
				35,
				208,
				36,
				204,
				37,
				71,
				38,
				64,
				38,
				183,
				37,
				180,
				36,
				58,
				35,
				79,
				33,
				1,
				31,
				86,
				28,
				92,
				25,
				37,
				22,
				185,
				18,
				42,
				15,
				134,
				11,
				222,
				7,
				68,
				4,
				196,
				0,
				112,
				253,
				86,
				250,
				132,
				247,
				6,
				245,
				230,
				242,
				47,
				241,
				232,
				239,
				25,
				239,
				194,
				238,
				231,
				238,
				139,
				239,
				169,
				240,
				61,
				242,
				67,
				244,
				180,
				246
			};
			try
			{
				using (MemoryStream memoryStream = new MemoryStream(buffer))
				{
					SoundEffect.FromStream(memoryStream);
				}
			}
			catch (NoAudioHardwareException)
			{
				Console.WriteLine("No audio hardware found. Disabling all audio.");
				return false;
			}
			catch
			{
				return false;
			}
			return true;
		}

		// Token: 0x0400796A RID: 31082
		public static LegacySoundPlayer LegacySoundPlayer;

		// Token: 0x0400796B RID: 31083
		public static SoundPlayer SoundPlayer;

		// Token: 0x0400796C RID: 31084
		public static bool AreSoundsPaused;
	}
}
