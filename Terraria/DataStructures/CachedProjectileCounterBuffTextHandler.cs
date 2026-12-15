using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A7F RID: 2687
	public class CachedProjectileCounterBuffTextHandler : IBuffTextHandler
	{
		// Token: 0x06004F4A RID: 20298 RVA: 0x006D5970 File Offset: 0x006D3B70
		public CachedProjectileCounterBuffTextHandler(params int[] projectileTypesToLookFor)
		{
			this.projectilesToLookFor = projectileTypesToLookFor;
		}

		// Token: 0x06004F4B RID: 20299 RVA: 0x006D5980 File Offset: 0x006D3B80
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

		// Token: 0x04007693 RID: 30355
		private int[] projectilesToLookFor;
	}
}
