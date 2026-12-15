using System;
using Terraria.Audio;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD0 RID: 2768
	public class RejectionMenuInfo
	{
		// Token: 0x06004FFE RID: 20478 RVA: 0x006D73ED File Offset: 0x006D55ED
		public void DefaultExitAction()
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			Main.menuMode = 0;
			Main.netMode = 0;
		}

		// Token: 0x04007743 RID: 30531
		public ReturnFromRejectionMenuAction ExitAction;

		// Token: 0x04007744 RID: 30532
		public string TextToShow;
	}
}
