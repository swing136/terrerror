using System;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Testing
{
	// Token: 0x020002D4 RID: 724
	public static class DebugOptions
	{
		// Token: 0x06002462 RID: 9314 RVA: 0x00550034 File Offset: 0x0054E234
		public static void SyncToJoiningPlayer(int playerIndex)
		{
			if (DebugOptions.enableDebugCommands)
			{
				NetMessage.SendData(94, playerIndex, -1, NetworkText.FromLiteral("/showdebug"), 0, (float)(DebugOptions.Shared_ReportCommandUsage ? 1 : 0), 0f, 0f, 0, 0, 0);
				NetMessage.SendData(94, playerIndex, -1, NetworkText.FromLiteral("/randomizeprojslots"), 0, (float)(DebugOptions.Shared_RandomizeProjectileSlots ? 1 : 0), 0f, 0f, 0, 0, 0);
				NetMessage.SendData(94, playerIndex, -1, NetworkText.FromLiteral("/setserverping"), 0, (float)DebugOptions.Shared_ServerPing, 0f, 0f, 0, 0, 0);
			}
		}

		// Token: 0x04001E3B RID: 7739
		public static bool enableDebugCommands = false;

		// Token: 0x04001E3C RID: 7740
		public static bool Shared_ReportCommandUsage = true;

		// Token: 0x04001E3D RID: 7741
		public static bool Shared_RandomizeProjectileSlots = false;

		// Token: 0x04001E3E RID: 7742
		public static int Shared_ServerPing = 0;

		// Token: 0x04001E3F RID: 7743
		public static double UpdateWaitInMs = 0.0;

		// Token: 0x04001E40 RID: 7744
		public static double DrawWaitInMs = 0.0;

		// Token: 0x04001E41 RID: 7745
		public static bool DrawHitboxes = false;

		// Token: 0x04001E42 RID: 7746
		public static bool DrawAggro = false;

		// Token: 0x04001E43 RID: 7747
		public static bool DrawManaEstimates = true;

		// Token: 0x04001E44 RID: 7748
		public static bool ManaV2 = true;

		// Token: 0x04001E45 RID: 7749
		public static bool ManaPotionDelay = false;

		// Token: 0x04001E46 RID: 7750
		public static bool devLightTilesCheat;

		// Token: 0x04001E47 RID: 7751
		public static bool noLimits;

		// Token: 0x04001E48 RID: 7752
		public static int unlockMap;

		// Token: 0x04001E49 RID: 7753
		public static bool ShowSections;

		// Token: 0x04001E4A RID: 7754
		public static bool ShowUnbreakableWall;

		// Token: 0x04001E4B RID: 7755
		public static bool DrawLinkPoints;

		// Token: 0x04001E4C RID: 7756
		public static bool ForceGamepad;

		// Token: 0x04001E4D RID: 7757
		public static bool LogItemUse;

		// Token: 0x04001E4E RID: 7758
		public static bool ShowNetOffset;

		// Token: 0x04001E4F RID: 7759
		public static Vector2 FakeNetOffset;

		// Token: 0x04001E50 RID: 7760
		public static bool hideTiles = false;

		// Token: 0x04001E51 RID: 7761
		public static bool hideTiles2 = false;

		// Token: 0x04001E52 RID: 7762
		public static bool hideWalls = false;

		// Token: 0x04001E53 RID: 7763
		public static bool hideWater = false;

		// Token: 0x04001E54 RID: 7764
		public static bool NoDamageVar;

		// Token: 0x04001E55 RID: 7765
		public static bool LetProjectilesAimAtTargetDummies;

		// Token: 0x04001E56 RID: 7766
		public static bool PracticeMode;
	}
}
