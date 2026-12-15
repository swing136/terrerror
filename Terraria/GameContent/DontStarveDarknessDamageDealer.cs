using System;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x02000541 RID: 1345
	public class DontStarveDarknessDamageDealer
	{
		// Token: 0x06003085 RID: 12421 RVA: 0x005BBD01 File Offset: 0x005B9F01
		public static void Reset()
		{
			DontStarveDarknessDamageDealer.ResetTimer();
			DontStarveDarknessDamageDealer.saidMessage = false;
			DontStarveDarknessDamageDealer.lastFrameWasTooBright = true;
		}

		// Token: 0x06003086 RID: 12422 RVA: 0x005BBD14 File Offset: 0x005B9F14
		private static void ResetTimer()
		{
			DontStarveDarknessDamageDealer.darknessTimer = -1;
			DontStarveDarknessDamageDealer.darknessHitTimer = 0;
		}

		// Token: 0x06003087 RID: 12423 RVA: 0x005BBD22 File Offset: 0x005B9F22
		private static int GetDarknessDamagePerHit()
		{
			return 250;
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x005BBD29 File Offset: 0x005B9F29
		private static int GetDarknessTimeBeforeStartingHits()
		{
			return 120;
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x005BBD2D File Offset: 0x005B9F2D
		private static int GetDarknessTimeForMessage()
		{
			return 60;
		}

		// Token: 0x0600308A RID: 12426 RVA: 0x005BBD34 File Offset: 0x005B9F34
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

		// Token: 0x0600308B RID: 12427 RVA: 0x005BBDD8 File Offset: 0x005B9FD8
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

		// Token: 0x0600308C RID: 12428 RVA: 0x005BBE68 File Offset: 0x005BA068
		private static bool IsPlayerSafe(Player player)
		{
			return Lighting.GetColor((int)player.Center.X / 16, (int)player.Center.Y / 16).ToVector3().Length() >= 0.1f;
		}

		// Token: 0x04006084 RID: 24708
		public const int DARKNESS_HIT_TIMER_MAX_BEFORE_HIT = 60;

		// Token: 0x04006085 RID: 24709
		public static int darknessTimer = -1;

		// Token: 0x04006086 RID: 24710
		public static int darknessHitTimer = 0;

		// Token: 0x04006087 RID: 24711
		public static bool saidMessage = false;

		// Token: 0x04006088 RID: 24712
		public static bool lastFrameWasTooBright = true;
	}
}
