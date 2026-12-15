using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.LeashedEntities
{
	// Token: 0x02000927 RID: 2343
	internal class WaterStriderLeashedCritter : JumperLeashedCritter
	{
		// Token: 0x06004869 RID: 18537 RVA: 0x00690EC4 File Offset: 0x0068F0C4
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

		// Token: 0x0600486A RID: 18538 RVA: 0x00690F40 File Offset: 0x0068F140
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

		// Token: 0x040071DD RID: 29149
		public new static WaterStriderLeashedCritter Prototype = new WaterStriderLeashedCritter();
	}
}
