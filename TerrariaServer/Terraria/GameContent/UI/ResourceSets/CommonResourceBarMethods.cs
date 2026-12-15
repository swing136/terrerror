using System;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x02000649 RID: 1609
	public class CommonResourceBarMethods
	{
		// Token: 0x0600392B RID: 14635 RVA: 0x0060B114 File Offset: 0x00609314
		public static void DrawLifeMouseOver()
		{
			if (!Main.mouseText)
			{
				Player localPlayer = Main.LocalPlayer;
				localPlayer.cursorItemIconEnabled = false;
				string text = localPlayer.statLife + "/" + localPlayer.statLifeMax2;
				Main.instance.MouseTextHackZoom(text, null, false);
				Main.mouseText = true;
			}
		}

		// Token: 0x0600392C RID: 14636 RVA: 0x0060B16C File Offset: 0x0060936C
		public static void DrawManaMouseOver()
		{
			if (!Main.mouseText)
			{
				Player localPlayer = Main.LocalPlayer;
				localPlayer.cursorItemIconEnabled = false;
				string text = localPlayer.statMana + "/" + localPlayer.statManaMax2;
				Main.instance.MouseTextHackZoom(text, null, false);
				Main.mouseText = true;
			}
		}
	}
}
