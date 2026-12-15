using System;

namespace Terraria.GameContent.Ambience
{
	// Token: 0x02000769 RID: 1897
	public class AmbientSkyDrawCache
	{
		// Token: 0x06003AF6 RID: 15094 RVA: 0x005FEB20 File Offset: 0x005FCD20
		public void SetUnderworldInfo(int drawIndex, float scale)
		{
			this.Underworld[drawIndex] = new AmbientSkyDrawCache.UnderworldCache
			{
				Scale = scale
			};
		}

		// Token: 0x06003AF7 RID: 15095 RVA: 0x005FEB4C File Offset: 0x005FCD4C
		public void SetOceanLineInfo(float yScreenPosition, float oceanOpacity)
		{
			this.OceanLineInfo = new AmbientSkyDrawCache.OceanLineCache
			{
				YScreenPosition = yScreenPosition,
				OceanOpacity = oceanOpacity
			};
		}

		// Token: 0x0400676C RID: 26476
		public static AmbientSkyDrawCache Instance = new AmbientSkyDrawCache();

		// Token: 0x0400676D RID: 26477
		public AmbientSkyDrawCache.UnderworldCache[] Underworld = new AmbientSkyDrawCache.UnderworldCache[5];

		// Token: 0x0400676E RID: 26478
		public AmbientSkyDrawCache.OceanLineCache OceanLineInfo;

		// Token: 0x0200076A RID: 1898
		public struct UnderworldCache
		{
			// Token: 0x0400676F RID: 26479
			public float Scale;
		}

		// Token: 0x0200076B RID: 1899
		public struct OceanLineCache
		{
			// Token: 0x04006770 RID: 26480
			public float YScreenPosition;

			// Token: 0x04006771 RID: 26481
			public float OceanOpacity;
		}
	}
}
