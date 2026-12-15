using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.UI
{
	// Token: 0x02000795 RID: 1941
	public class WorldUIAnchor
	{
		// Token: 0x06003BE0 RID: 15328 RVA: 0x006088FE File Offset: 0x00606AFE
		public WorldUIAnchor()
		{
			this.type = WorldUIAnchor.AnchorType.None;
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x00608923 File Offset: 0x00606B23
		public WorldUIAnchor(Entity anchor)
		{
			this.type = WorldUIAnchor.AnchorType.Entity;
			this.entity = anchor;
		}

		// Token: 0x06003BE2 RID: 15330 RVA: 0x0060894F File Offset: 0x00606B4F
		public WorldUIAnchor(Vector2 anchor)
		{
			this.type = WorldUIAnchor.AnchorType.Pos;
			this.pos = anchor;
		}

		// Token: 0x06003BE3 RID: 15331 RVA: 0x0060897C File Offset: 0x00606B7C
		public WorldUIAnchor(int topLeftX, int topLeftY, int width, int height)
		{
			this.type = WorldUIAnchor.AnchorType.Tile;
			this.pos = new Vector2((float)topLeftX + (float)width / 2f, (float)topLeftY + (float)height / 2f) * 16f;
			this.size = new Vector2((float)width, (float)height) * 16f;
		}

		// Token: 0x06003BE4 RID: 15332 RVA: 0x006089F4 File Offset: 0x00606BF4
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

		// Token: 0x040068C9 RID: 26825
		public WorldUIAnchor.AnchorType type;

		// Token: 0x040068CA RID: 26826
		public Entity entity;

		// Token: 0x040068CB RID: 26827
		public Vector2 pos = Vector2.Zero;

		// Token: 0x040068CC RID: 26828
		public Vector2 size = Vector2.Zero;

		// Token: 0x02000796 RID: 1942
		public enum AnchorType
		{
			// Token: 0x040068CE RID: 26830
			Entity,
			// Token: 0x040068CF RID: 26831
			Tile,
			// Token: 0x040068D0 RID: 26832
			Pos,
			// Token: 0x040068D1 RID: 26833
			None
		}
	}
}
