using System;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x02000829 RID: 2089
	public class CommonResourceBarMethods
	{
		// Token: 0x0600416C RID: 16748 RVA: 0x00639948 File Offset: 0x00637B48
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

		// Token: 0x0600416D RID: 16749 RVA: 0x006399A0 File Offset: 0x00637BA0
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
