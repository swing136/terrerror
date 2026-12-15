using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x020007A6 RID: 1958
	internal class WaterStriderLeashedCritter : JumperLeashedCritter
	{
		// Token: 0x06004016 RID: 16406 RVA: 0x00637B3C File Offset: 0x00635D3C
		public WaterStriderLeashedCritter()
		{
			this.minWaitTime = 240;
			this.maxWaitTime = 540;
			this.strayingRangeInBlocksX = 5;
			this.strayingRangeInBlocksY = 12;
			this.maxJumpWidth = 32f;
			this.minJumpWidth = 8f;
			this.maxJumpHeight = 0f;
			this.maxJumpDuration = 7f;
			this.jumpCooldown = 120;
			this.canStandOnWater = true;
			this.drawBubble = false;
		}

		// Token: 0x06004017 RID: 16407 RVA: 0x00637BB8 File Offset: 0x00635DB8
		public override Vector2 GetDrawOffset()
		{
			Vector2 drawOffset = base.GetDrawOffset();
			Point point = base.Center.ToTileCoordinates();
			if (WorldGen.AnyLiquidAt(point, 0))
			{
				return drawOffset;
			}
			for (int i = 0; i < 2; i++)
			{
				point.Y++;
				byte liquid = Framing.GetTileSafely(point).liquid;
				if (liquid != 0)
				{
					drawOffset.Y = (float)((byte.MaxValue - liquid) / 16);
					break;
				}
			}
			return drawOffset;
		}

		// Token: 0x04006D49 RID: 27977
		public new static WaterStriderLeashedCritter Prototype = new WaterStriderLeashedCritter();
	}
}
