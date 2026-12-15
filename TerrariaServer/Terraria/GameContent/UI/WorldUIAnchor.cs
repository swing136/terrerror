using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.UI
{
	// Token: 0x020005D9 RID: 1497
	public class WorldUIAnchor
	{
		// Token: 0x0600342D RID: 13357 RVA: 0x005DD0AA File Offset: 0x005DB2AA
		public WorldUIAnchor()
		{
			this.type = WorldUIAnchor.AnchorType.None;
		}

		// Token: 0x0600342E RID: 13358 RVA: 0x005DD0CF File Offset: 0x005DB2CF
		public WorldUIAnchor(Entity anchor)
		{
			this.type = WorldUIAnchor.AnchorType.Entity;
			this.entity = anchor;
		}

		// Token: 0x0600342F RID: 13359 RVA: 0x005DD0FB File Offset: 0x005DB2FB
		public WorldUIAnchor(Vector2 anchor)
		{
			this.type = WorldUIAnchor.AnchorType.Pos;
			this.pos = anchor;
		}

		// Token: 0x06003430 RID: 13360 RVA: 0x005DD128 File Offset: 0x005DB328
		public WorldUIAnchor(int topLeftX, int topLeftY, int width, int height)
		{
			this.type = WorldUIAnchor.AnchorType.Tile;
			this.pos = new Vector2((float)topLeftX + (float)width / 2f, (float)topLeftY + (float)height / 2f) * 16f;
			this.size = new Vector2((float)width, (float)height) * 16f;
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x005DD1A0 File Offset: 0x005DB3A0
		public bool InRange(Vector2 target, float tileRangeX, float tileRangeY)
		{
			switch (this.type)
			{
			case WorldUIAnchor.AnchorType.Entity:
				return Math.Abs(target.X - this.entity.Center.X) <= tileRangeX * 16f + (float)this.entity.width / 2f && Math.Abs(target.Y - this.entity.Center.Y) <= tileRangeY * 16f + (float)this.entity.height / 2f;
			case WorldUIAnchor.AnchorType.Tile:
				return Math.Abs(target.X - this.pos.X) <= tileRangeX * 16f + this.size.X / 2f && Math.Abs(target.Y - this.pos.Y) <= tileRangeY * 16f + this.size.Y / 2f;
			case WorldUIAnchor.AnchorType.Pos:
				return Math.Abs(target.X - this.pos.X) <= tileRangeX * 16f && Math.Abs(target.Y - this.pos.Y) <= tileRangeY * 16f;
			default:
				return true;
			}
		}

		// Token: 0x04006482 RID: 25730
		public WorldUIAnchor.AnchorType type;

		// Token: 0x04006483 RID: 25731
		public Entity entity;

		// Token: 0x04006484 RID: 25732
		public Vector2 pos = Vector2.Zero;

		// Token: 0x04006485 RID: 25733
		public Vector2 size = Vector2.Zero;

		// Token: 0x020005DA RID: 1498
		public enum AnchorType
		{
			// Token: 0x04006487 RID: 25735
			Entity,
			// Token: 0x04006488 RID: 25736
			Tile,
			// Token: 0x04006489 RID: 25737
			Pos,
			// Token: 0x0400648A RID: 25738
			None
		}
	}
}
