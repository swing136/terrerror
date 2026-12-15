using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200017A RID: 378
	public struct LandmassData
	{
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x004F4852 File Offset: 0x004F2A52
		// (set) Token: 0x0600195A RID: 6490 RVA: 0x004F4870 File Offset: 0x004F2A70
		public Vector2 Top
		{
			get
			{
				return this.Position - new Vector2(0f, (float)this.RadiusOrHalfSize);
			}
			set
			{
				this.Position = value + new Vector2(0f, (float)this.RadiusOrHalfSize);
			}
		}

		// Token: 0x04001533 RID: 5427
		public LandmassDataType DataType;

		// Token: 0x04001534 RID: 5428
		public Vector2 Position;

		// Token: 0x04001535 RID: 5429
		public int RadiusOrHalfSize;

		// Token: 0x04001536 RID: 5430
		public int Style;

		// Token: 0x04001537 RID: 5431
		public int ExtraData;
	}
}
