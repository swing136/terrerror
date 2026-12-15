using System;
using Terraria.IO;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001C4 RID: 452
	public static class Passes
	{
		// Token: 0x020001C5 RID: 453
		public class Clear : GenPass
		{
			// Token: 0x06001D7A RID: 7546 RVA: 0x00528693 File Offset: 0x00526893
			public Clear() : base("clear", 1.0)
			{
			}

			// Token: 0x06001D7B RID: 7547 RVA: 0x005286AC File Offset: 0x005268AC
			protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
			{
				for (int i = 0; i < GenBase._worldWidth; i++)
				{
					for (int j = 0; j < GenBase._worldHeight; j++)
					{
						if (GenBase._tiles[i, j] == null)
						{
							GenBase._tiles[i, j] = new Tile();
						}
						else
						{
							GenBase._tiles[i, j].ClearEverything();
						}
					}
				}
			}
		}

		// Token: 0x020001C6 RID: 454
		public class ScatterCustom : GenPass
		{
			// Token: 0x06001D7C RID: 7548 RVA: 0x0052870B File Offset: 0x0052690B
			public ScatterCustom(string name, double loadWeight, int count, GenBase.CustomPerUnitAction perUnit = null) : base(name, loadWeight)
			{
				this._perUnit = perUnit;
				this._count = count;
			}

			// Token: 0x06001D7D RID: 7549 RVA: 0x00528724 File Offset: 0x00526924
			public void SetCustomAction(GenBase.CustomPerUnitAction perUnit)
			{
				this._perUnit = perUnit;
			}

			// Token: 0x06001D7E RID: 7550 RVA: 0x00528730 File Offset: 0x00526930
			protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
			{
				int i = this._count;
				while (i > 0)
				{
					if (this._perUnit(GenBase._random.Next(1, GenBase._worldWidth), GenBase._random.Next(1, GenBase._worldHeight), new object[0]))
					{
						i--;
					}
				}
			}

			// Token: 0x040017EE RID: 6126
			private GenBase.CustomPerUnitAction _perUnit;

			// Token: 0x040017EF RID: 6127
			private int _count;
		}
	}
}
