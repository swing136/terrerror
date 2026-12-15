using System;
using Microsoft.Xna.Framework;
using Terraria.Enums;

namespace Terraria.GameContent
{
	// Token: 0x020004DD RID: 1245
	public class DontStarveSeed
	{
		// Token: 0x06002EB4 RID: 11956 RVA: 0x005AF7E0 File Offset: 0x005AD9E0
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

		// Token: 0x06002EB5 RID: 11957 RVA: 0x005AF86C File Offset: 0x005ADA6C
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

		// Token: 0x06002EB6 RID: 11958 RVA: 0x005AF8DD File Offset: 0x005ADADD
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

		// Token: 0x06002EB7 RID: 11959 RVA: 0x005AF917 File Offset: 0x005ADB17
		public static void Initialize()
		{
			Player.Hooks.OnEnterWorld += DontStarveSeed.Hook_OnEnterWorld;
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x005AF92A File Offset: 0x005ADB2A
		private static void Hook_OnEnterWorld(Player player)
		{
			player.UpdateStarvingState(false);
		}
	}
}
