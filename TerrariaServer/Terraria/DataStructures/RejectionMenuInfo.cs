using System;
using Terraria.Audio;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC5 RID: 2757
	public class RejectionMenuInfo
	{
		// Token: 0x06004FBC RID: 20412 RVA: 0x006D4EC5 File Offset: 0x006D30C5
		public void DefaultExitAction()
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			Main.menuMode = 0;
			Main.netMode = 0;
		}

		// Token: 0x0400771C RID: 30492
		public ReturnFromRejectionMenuAction ExitAction;

		// Token: 0x0400771D RID: 30493
		public string TextToShow;
	}
}
