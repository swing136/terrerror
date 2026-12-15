using System;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Testing
{
	// Token: 0x0200025A RID: 602
	public static class DebugOptions
	{
		// Token: 0x06001F44 RID: 8004 RVA: 0x005237CC File Offset: 0x005219CC
		public static void SyncToJoiningPlayer(int playerIndex)
		{
			if (DebugOptions.enableDebugCommands)
			{
				NetMessage.SendData(94, playerIndex, -1, NetworkText.FromLiteral("/showdebug"), 0, (float)(DebugOptions.Shared_ReportCommandUsage ? 1 : 0), 0f, 0f, 0, 0, 0);
				NetMessage.SendData(94, playerIndex, -1, NetworkText.FromLiteral("/randomizeprojslots"), 0, (float)(DebugOptions.Shared_RandomizeProjectileSlots ? 1 : 0), 0f, 0f, 0, 0, 0);
				NetMessage.SendData(94, playerIndex, -1, NetworkText.FromLiteral("/setserverping"), 0, (float)DebugOptions.Shared_ServerPing, 0f, 0f, 0, 0, 0);
			}
		}

		// Token: 0x04001A8C RID: 6796
		public static bool enableDebugCommands = false;

		// Token: 0x04001A8D RID: 6797
		public static bool Shared_ReportCommandUsage = true;

		// Token: 0x04001A8E RID: 6798
		public static bool Shared_RandomizeProjectileSlots = false;

		// Token: 0x04001A8F RID: 6799
		public static int Shared_ServerPing = 0;

		// Token: 0x04001A90 RID: 6800
		public static double UpdateWaitInMs = 0.0;

		// Token: 0x04001A91 RID: 6801
		public static double DrawWaitInMs = 0.0;

		// Token: 0x04001A92 RID: 6802
		public static bool DrawHitboxes = false;

		// Token: 0x04001A93 RID: 6803
		public static bool DrawAggro = false;

		// Token: 0x04001A94 RID: 6804
		public static bool DrawManaEstimates = true;

		// Token: 0x04001A95 RID: 6805
		public static bool ManaV2 = true;

		// Token: 0x04001A96 RID: 6806
		public static bool ManaPotionDelay = false;

		// Token: 0x04001A97 RID: 6807
		public static bool devLightTilesCheat;

		// Token: 0x04001A98 RID: 6808
		public static bool noLimits;

		// Token: 0x04001A99 RID: 6809
		public static int unlockMap;

		// Token: 0x04001A9A RID: 6810
		public static bool ShowSections;

		// Token: 0x04001A9B RID: 6811
		public static bool ShowUnbreakableWall;

		// Token: 0x04001A9C RID: 6812
		public static bool DrawLinkPoints;

		// Token: 0x04001A9D RID: 6813
		public static bool ForceGamepad;

		// Token: 0x04001A9E RID: 6814
		public static bool LogItemUse;

		// Token: 0x04001A9F RID: 6815
		public static bool ShowNetOffset;

		// Token: 0x04001AA0 RID: 6816
		public static Vector2 FakeNetOffset;

		// Token: 0x04001AA1 RID: 6817
		public static bool hideTiles = false;

		// Token: 0x04001AA2 RID: 6818
		public static bool hideTiles2 = false;

		// Token: 0x04001AA3 RID: 6819
		public static bool hideWalls = false;

		// Token: 0x04001AA4 RID: 6820
		public static bool hideWater = false;

		// Token: 0x04001AA5 RID: 6821
		public static bool NoDamageVar;

		// Token: 0x04001AA6 RID: 6822
		public static bool LetProjectilesAimAtTargetDummies;

		// Token: 0x04001AA7 RID: 6823
		public static bool PracticeMode;
	}
}
