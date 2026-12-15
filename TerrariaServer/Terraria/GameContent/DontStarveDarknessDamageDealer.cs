using System;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x020004DC RID: 1244
	public class DontStarveDarknessDamageDealer
	{
		// Token: 0x06002EAA RID: 11946 RVA: 0x005AF615 File Offset: 0x005AD815
		public static void Reset()
		{
			DontStarveDarknessDamageDealer.ResetTimer();
			DontStarveDarknessDamageDealer.saidMessage = false;
			DontStarveDarknessDamageDealer.lastFrameWasTooBright = true;
		}

		// Token: 0x06002EAB RID: 11947 RVA: 0x005AF628 File Offset: 0x005AD828
		private static void ResetTimer()
		{
			DontStarveDarknessDamageDealer.darknessTimer = -1;
			DontStarveDarknessDamageDealer.darknessHitTimer = 0;
		}

		// Token: 0x06002EAC RID: 11948 RVA: 0x005AF636 File Offset: 0x005AD836
		private static int GetDarknessDamagePerHit()
		{
			return 250;
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x005AF63D File Offset: 0x005AD83D
		private static int GetDarknessTimeBeforeStartingHits()
		{
			return 120;
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x005AF641 File Offset: 0x005AD841
		private static int GetDarknessTimeForMessage()
		{
			return 60;
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x005AF648 File Offset: 0x005AD848
		public static void Update(Player player)
		{
			if (player.dead || !FocusHelper.AllowDontStarveDarknessDamage || player.shimmering || Main.disableDontStarveDarknessDamage)
			{
				DontStarveDarknessDamageDealer.ResetTimer();
				return;
			}
			DontStarveDarknessDamageDealer.UpdateDarknessState(player);
			int darknessTimeBeforeStartingHits = DontStarveDarknessDamageDealer.GetDarknessTimeBeforeStartingHits();
			if (DontStarveDarknessDamageDealer.darknessTimer >= darknessTimeBeforeStartingHits)
			{
				DontStarveDarknessDamageDealer.darknessTimer = darknessTimeBeforeStartingHits;
				DontStarveDarknessDamageDealer.darknessHitTimer++;
				if (DontStarveDarknessDamageDealer.darknessHitTimer > 60 && !player.immune)
				{
					int darknessDamagePerHit = DontStarveDarknessDamageDealer.GetDarknessDamagePerHit();
					SoundEngine.PlaySound(SoundID.Item1, player.Center, 0f, 1f);
					player.Hurt(PlayerDeathReason.ByOther(17), darknessDamagePerHit, 0, false, false, false, -1, true);
					DontStarveDarknessDamageDealer.darknessHitTimer = 0;
				}
			}
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x005AF6EC File Offset: 0x005AD8EC
		private static void UpdateDarknessState(Player player)
		{
			if (DontStarveDarknessDamageDealer.IsPlayerSafe(player))
			{
				if (DontStarveDarknessDamageDealer.saidMessage)
				{
					if (!Main.getGoodWorld)
					{
						Main.NewText(Language.GetTextValue("Game.DarknessSafe"), 50, 200, 50);
					}
					DontStarveDarknessDamageDealer.saidMessage = false;
				}
				DontStarveDarknessDamageDealer.ResetTimer();
				return;
			}
			int darknessTimeForMessage = DontStarveDarknessDamageDealer.GetDarknessTimeForMessage();
			if (DontStarveDarknessDamageDealer.darknessTimer >= darknessTimeForMessage && !DontStarveDarknessDamageDealer.saidMessage)
			{
				if (!Main.getGoodWorld)
				{
					Main.NewText(Language.GetTextValue("Game.DarknessDanger"), 200, 50, 50);
				}
				DontStarveDarknessDamageDealer.saidMessage = true;
			}
			DontStarveDarknessDamageDealer.darknessTimer++;
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x005AF77C File Offset: 0x005AD97C
		private static bool IsPlayerSafe(Player player)
		{
			return Lighting.GetColor((int)player.Center.X / 16, (int)player.Center.Y / 16).ToVector3().Length() >= 0.1f;
		}

		// Token: 0x04005F27 RID: 24359
		public const int DARKNESS_HIT_TIMER_MAX_BEFORE_HIT = 60;

		// Token: 0x04005F28 RID: 24360
		public static int darknessTimer = -1;

		// Token: 0x04005F29 RID: 24361
		public static int darknessHitTimer = 0;

		// Token: 0x04005F2A RID: 24362
		public static bool saidMessage = false;

		// Token: 0x04005F2B RID: 24363
		public static bool lastFrameWasTooBright = true;
	}
}
