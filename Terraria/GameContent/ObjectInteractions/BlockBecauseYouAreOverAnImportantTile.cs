using System;
using Terraria.ID;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000626 RID: 1574
	public class BlockBecauseYouAreOverAnImportantTile : ISmartInteractBlockReasonProvider
	{
		// Token: 0x060034B1 RID: 13489 RVA: 0x005DF104 File Offset: 0x005DD304
		public bool ShouldBlockSmartInteract(SmartInteractScanSettings settings)
		{
			int tileTargetX = Player.tileTargetX;
			int tileTargetY = Player.tileTargetY;
			if (!WorldGen.InWorld(tileTargetX, tileTargetY, 10))
			{
				return true;
			}
			Tile tile = Main.tile[tileTargetX, tileTargetY];
			return tile == null || (tile.active() && TileID.Sets.DisableSmartInteract[(int)tile.type]);
		}
	}
}
