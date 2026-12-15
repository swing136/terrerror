using System;
using Microsoft.Xna.Framework;
using Terraria.Enums;

namespace Terraria.GameContent
{
	// Token: 0x02000542 RID: 1346
	public class DontStarveSeed
	{
		// Token: 0x0600308F RID: 12431 RVA: 0x005BBECC File Offset: 0x005BA0CC
		public static void ModifyNightColor(ref Color bgColorToSet, ref Color moonColor)
		{
			if (Main.GetMoonPhase() == MoonPhase.Full)
			{
				return;
			}
			float fromValue = (float)(Main.time / 32400.0);
			Color value = bgColorToSet;
			Color black = Color.Black;
			Color value2 = bgColorToSet;
			float amount = Utils.Remap(fromValue, 0f, 0.5f, 0f, 1f, true);
			float amount2 = Utils.Remap(fromValue, 0.5f, 1f, 0f, 1f, true);
			Color color = Color.Lerp(Color.Lerp(value, black, amount), value2, amount2);
			bgColorToSet = color;
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x005BBF58 File Offset: 0x005BA158
		public static void ModifyMinimumLightColorAtNight(ref byte minimalLight)
		{
			switch (Main.GetMoonPhase())
			{
			case MoonPhase.Full:
				minimalLight = 45;
				break;
			case MoonPhase.ThreeQuartersAtLeft:
			case MoonPhase.ThreeQuartersAtRight:
				minimalLight = 1;
				break;
			case MoonPhase.HalfAtLeft:
			case MoonPhase.HalfAtRight:
				minimalLight = 1;
				break;
			case MoonPhase.QuarterAtLeft:
			case MoonPhase.QuarterAtRight:
				minimalLight = 1;
				break;
			case MoonPhase.Empty:
				minimalLight = 1;
				break;
			}
			if (Main.bloodMoon)
			{
				minimalLight = Utils.Max<byte>(new byte[]
				{
					minimalLight,
					35
				});
			}
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x005BBFC9 File Offset: 0x005BA1C9
		public static void FixBiomeDarkness(ref Color bgColor, ref int R, ref int G, ref int B)
		{
			if (!Main.dontStarveWorld)
			{
				return;
			}
			R = (int)((byte)Math.Min((int)bgColor.R, R));
			G = (int)((byte)Math.Min((int)bgColor.G, G));
			B = (int)((byte)Math.Min((int)bgColor.B, B));
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x005BC003 File Offset: 0x005BA203
		public static void Initialize()
		{
			Player.Hooks.OnEnterWorld += DontStarveSeed.Hook_OnEnterWorld;
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x005BC016 File Offset: 0x005BA216
		private static void Hook_OnEnterWorld(Player player)
		{
			player.UpdateStarvingState(false);
		}
	}
}
