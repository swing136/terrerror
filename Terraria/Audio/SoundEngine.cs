using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using ReLogic.Utilities;

namespace Terraria.Audio
{
	// Token: 0x02000B37 RID: 2871
	public static class SoundEngine
	{
		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06005319 RID: 21273 RVA: 0x00700F27 File Offset: 0x006FF127
		// (set) Token: 0x0600531A RID: 21274 RVA: 0x00700F2E File Offset: 0x006FF12E
		public static bool IsAudioSupported { get; private set; }

		// Token: 0x0600531B RID: 21275 RVA: 0x00700F38 File Offset: 0x006FF138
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

		// Token: 0x0600531C RID: 21276 RVA: 0x00700F80 File Offset: 0x006FF180
		public static void Load(IServiceProvider services)
		{
			if (!SoundEngine.IsAudioSupported)
			{
				return;
			}
			SoundEngine.LegacySoundPlayer = new LegacySoundPlayer(services);
			SoundEngine.SoundPlayer = new SoundPlayer();
		}

		// Token: 0x0600531D RID: 21277 RVA: 0x00700FA0 File Offset: 0x006FF1A0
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

		// Token: 0x0600531E RID: 21278 RVA: 0x0070100D File Offset: 0x006FF20D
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

		// Token: 0x0600531F RID: 21279 RVA: 0x00701039 File Offset: 0x006FF239
		public static void PlaySound(int type, Vector2 position, int style = 1, float pitchOffset = 0f)
		{
			SoundEngine.PlaySound(type, (int)position.X, (int)position.Y, style, 1f, pitchOffset);
		}

		// Token: 0x06005320 RID: 21280 RVA: 0x00701057 File Offset: 0x006FF257
		public static SoundEffectInstance PlaySound(LegacySoundStyle type, Vector2 position, float pitchOffset = 0f, float volumeScale = 1f)
		{
			return SoundEngine.PlaySound(type, (int)position.X, (int)position.Y, pitchOffset, volumeScale);
		}

		// Token: 0x06005321 RID: 21281 RVA: 0x0070106F File Offset: 0x006FF26F
		public static SoundEffectInstance PlaySound(LegacySoundStyle type, int x = -1, int y = -1, float pitchOffset = 0f, float volumeScale = 1f)
		{
			if (type == null)
			{
				return null;
			}
			return SoundEngine.PlaySound(type.SoundId, x, y, type.Style, type.Volume * volumeScale, pitchOffset + type.GetRandomPitch());
		}

		// Token: 0x06005322 RID: 21282 RVA: 0x0070109A File Offset: 0x006FF29A
		public static SoundEffectInstance PlaySound(int type, int x = -1, int y = -1, int Style = 1, float volumeScale = 1f, float pitchOffset = 0f)
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return null;
			}
			return SoundEngine.LegacySoundPlayer.PlaySound(type, x, y, Style, volumeScale, pitchOffset);
		}

		// Token: 0x06005323 RID: 21283 RVA: 0x007010BE File Offset: 0x006FF2BE
		public static ActiveSound GetActiveSound(SlotId id)
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return null;
			}
			return SoundEngine.SoundPlayer.GetActiveSound(id);
		}

		// Token: 0x06005324 RID: 21284 RVA: 0x007010DC File Offset: 0x006FF2DC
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

		// Token: 0x06005325 RID: 21285 RVA: 0x0070112C File Offset: 0x006FF32C
		public static SlotId PlayTrackedLoopedSound(SoundStyle style, Vector2 position, ActiveSound.LoopedPlayCondition loopingCondition = null, SoundPlayOverrides overrides = default(SoundPlayOverrides))
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return SlotId.Invalid;
			}
			return SoundEngine.SoundPlayer.PlayLooped(style, position, loopingCondition, overrides);
		}

		// Token: 0x06005326 RID: 21286 RVA: 0x00701150 File Offset: 0x006FF350
		public static SlotId PlayTrackedSound(SoundStyle style)
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return SlotId.Invalid;
			}
			return SoundEngine.SoundPlayer.Play(style);
		}

		// Token: 0x06005327 RID: 21287 RVA: 0x00701171 File Offset: 0x006FF371
		public static void StopTrackedSounds()
		{
			if (!Main.dedServ && SoundEngine.IsAudioSupported)
			{
				SoundEngine.SoundPlayer.StopAll();
			}
		}

		// Token: 0x06005328 RID: 21288 RVA: 0x0070118B File Offset: 0x006FF38B
		public static SoundEffect GetTrackableSoundByStyleId(int id)
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return null;
			}
			return SoundEngine.LegacySoundPlayer.GetTrackableSoundByStyleId(id);
		}

		// Token: 0x06005329 RID: 21289 RVA: 0x007011A8 File Offset: 0x006FF3A8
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

		// Token: 0x0600532A RID: 21290 RVA: 0x007011CA File Offset: 0x006FF3CA
		public static ActiveSound FindActiveSound(SoundStyle style)
		{
			if (Main.dedServ || !SoundEngine.IsAudioSupported)
			{
				return null;
			}
			return SoundEngine.SoundPlayer.FindActiveSound(style);
		}

		// Token: 0x0600532B RID: 21291 RVA: 0x007011E8 File Offset: 0x006FF3E8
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

		// Token: 0x04007984 RID: 31108
		public static LegacySoundPlayer LegacySoundPlayer;

		// Token: 0x04007985 RID: 31109
		public static SoundPlayer SoundPlayer;

		// Token: 0x04007986 RID: 31110
		public static bool AreSoundsPaused;
	}
}
