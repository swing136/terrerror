using System;

namespace Terraria.GameContent
{
	// Token: 0x0200059A RID: 1434
	[Flags]
	public enum GameNotificationType
	{
		// Token: 0x040061EE RID: 25070
		None = 0,
		// Token: 0x040061EF RID: 25071
		Damage = 1,
		// Token: 0x040061F0 RID: 25072
		SpawnOrDeath = 2,
		// Token: 0x040061F1 RID: 25073
		WorldGen = 4,
		// Token: 0x040061F2 RID: 25074
		All = 7
	}
}
