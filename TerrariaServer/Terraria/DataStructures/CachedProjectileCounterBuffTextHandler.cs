using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A82 RID: 2690
	public class CachedProjectileCounterBuffTextHandler : IBuffTextHandler
	{
		// Token: 0x06004F11 RID: 20241 RVA: 0x006D32A6 File Offset: 0x006D14A6
		public CachedProjectileCounterBuffTextHandler(params int[] projectileTypesToLookFor)
		{
			this.projectilesToLookFor = projectileTypesToLookFor;
		}

		// Token: 0x06004F12 RID: 20242 RVA: 0x006D32B8 File Offset: 0x006D14B8
		public string HandleBuffText()
		{
			if (this.projectilesToLookFor == null)
			{
				return null;
			}
			int[] ownedProjectileCounts = Main.LocalPlayer.ownedProjectileCounts;
			float num = 0f;
			foreach (int num2 in this.projectilesToLookFor)
			{
				num += (float)ownedProjectileCounts[num2];
			}
			if (num > 0f)
			{
				return "x" + num;
			}
			return null;
		}

		// Token: 0x04007685 RID: 30341
		private int[] projectilesToLookFor;
	}
}
