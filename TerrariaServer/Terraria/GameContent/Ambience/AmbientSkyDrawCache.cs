using System;

namespace Terraria.GameContent.Ambience
{
	// Token: 0x02000A52 RID: 2642
	public class AmbientSkyDrawCache
	{
		// Token: 0x06004E66 RID: 20070 RVA: 0x006D0AE4 File Offset: 0x006CECE4
		public void SetUnderworldInfo(int drawIndex, float scale)
		{
			this.Underworld[drawIndex] = new AmbientSkyDrawCache.UnderworldCache
			{
				Scale = scale
			};
		}

		// Token: 0x06004E67 RID: 20071 RVA: 0x006D0B10 File Offset: 0x006CED10
		public void SetOceanLineInfo(float yScreenPosition, float oceanOpacity)
		{
			this.OceanLineInfo = new AmbientSkyDrawCache.OceanLineCache
			{
				YScreenPosition = yScreenPosition,
				OceanOpacity = oceanOpacity
			};
		}

		// Token: 0x040075B4 RID: 30132
		public static AmbientSkyDrawCache Instance = new AmbientSkyDrawCache();

		// Token: 0x040075B5 RID: 30133
		public AmbientSkyDrawCache.UnderworldCache[] Underworld = new AmbientSkyDrawCache.UnderworldCache[5];

		// Token: 0x040075B6 RID: 30134
		public AmbientSkyDrawCache.OceanLineCache OceanLineInfo;

		// Token: 0x02000A53 RID: 2643
		public struct UnderworldCache
		{
			// Token: 0x040075B7 RID: 30135
			public float Scale;
		}

		// Token: 0x02000A54 RID: 2644
		public struct OceanLineCache
		{
			// Token: 0x040075B8 RID: 30136
			public float YScreenPosition;

			// Token: 0x040075B9 RID: 30137
			public float OceanOpacity;
		}
	}
}
