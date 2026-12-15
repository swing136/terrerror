using System;
using Terraria.IO;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000162 RID: 354
	public static class Passes
	{
		// Token: 0x02000163 RID: 355
		public class Clear : GenPass
		{
			// Token: 0x06001918 RID: 6424 RVA: 0x004F3D37 File Offset: 0x004F1F37
			public Clear() : base("clear", 1.0)
			{
			}

			// Token: 0x06001919 RID: 6425 RVA: 0x004F3D50 File Offset: 0x004F1F50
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

		// Token: 0x02000164 RID: 356
		public class ScatterCustom : GenPass
		{
			// Token: 0x0600191A RID: 6426 RVA: 0x004F3DAF File Offset: 0x004F1FAF
			public ScatterCustom(string name, double loadWeight, int count, GenBase.CustomPerUnitAction perUnit = null) : base(name, loadWeight)
			{
				this._perUnit = perUnit;
				this._count = count;
			}

			// Token: 0x0600191B RID: 6427 RVA: 0x004F3DC8 File Offset: 0x004F1FC8
			public void SetCustomAction(GenBase.CustomPerUnitAction perUnit)
			{
				this._perUnit = perUnit;
			}

			// Token: 0x0600191C RID: 6428 RVA: 0x004F3DD4 File Offset: 0x004F1FD4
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

			// Token: 0x04001509 RID: 5385
			private GenBase.CustomPerUnitAction _perUnit;

			// Token: 0x0400150A RID: 5386
			private int _count;
		}
	}
}
