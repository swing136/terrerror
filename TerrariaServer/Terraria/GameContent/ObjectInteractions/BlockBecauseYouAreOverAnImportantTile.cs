using System;
using Terraria.ID;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000770 RID: 1904
	public class BlockBecauseYouAreOverAnImportantTile : ISmartInteractBlockReasonProvider
	{
		// Token: 0x06003F27 RID: 16167 RVA: 0x0063358C File Offset: 0x0063178C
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
