using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x0200050B RID: 1291
	public struct PositionedChest
	{
		// Token: 0x06002F7E RID: 12158 RVA: 0x005B7B5D File Offset: 0x005B5D5D
		public PositionedChest(Chest chest, Vector2 position)
		{
			this.chest = chest;
			this.position = position;
		}

		// Token: 0x0400600B RID: 24587
		public Chest chest;

		// Token: 0x0400600C RID: 24588
		public Vector2 position;
	}
}
