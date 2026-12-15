using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001D1 RID: 465
	public struct LandmassData
	{
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06001D95 RID: 7573 RVA: 0x00528A2D File Offset: 0x00526C2D
		// (set) Token: 0x06001D96 RID: 7574 RVA: 0x00528A4B File Offset: 0x00526C4B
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

		// Token: 0x04001800 RID: 6144
		public LandmassDataType DataType;

		// Token: 0x04001801 RID: 6145
		public Vector2 Position;

		// Token: 0x04001802 RID: 6146
		public int RadiusOrHalfSize;

		// Token: 0x04001803 RID: 6147
		public int Style;

		// Token: 0x04001804 RID: 6148
		public int ExtraData;
	}
}
