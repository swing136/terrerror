using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x02000535 RID: 1333
	public struct PositionedChest
	{
		// Token: 0x06003062 RID: 12386 RVA: 0x005B9233 File Offset: 0x005B7433
		public PositionedChest(Chest chest, Vector2 position)
		{
			this.chest = chest;
			this.position = position;
		}

		// Token: 0x04006031 RID: 24625
		public Chest chest;

		// Token: 0x04006032 RID: 24626
		public Vector2 position;
	}
}
