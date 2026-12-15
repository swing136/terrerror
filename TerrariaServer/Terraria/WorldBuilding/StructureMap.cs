using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Terraria.ID;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200017F RID: 383
	public class StructureMap
	{
		// Token: 0x06001989 RID: 6537 RVA: 0x004F5024 File Offset: 0x004F3224
		public bool CanPlace(Rectangle area, int padding = 0)
		{
			return this.CanPlace(area, TileID.Sets.GeneralPlacementTiles, padding);
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x004F5034 File Offset: 0x004F3234
		public bool CanPlace(Rectangle area, bool[] validTiles, int padding = 0)
		{
			object @lock = this._lock;
			bool result;
			lock (@lock)
			{
				if (area.X < 0 || area.Y < 0 || area.X + area.Width > Main.maxTilesX - 1 || area.Y + area.Height > Main.maxTilesY - 1)
				{
					result = false;
				}
				else
				{
					Rectangle rectangle = new Rectangle(area.X - padding, area.Y - padding, area.Width + padding * 2, area.Height + padding * 2);
					for (int i = 0; i < this._protectedStructures.Count; i++)
					{
						if (rectangle.Intersects(this._protectedStructures[i]))
						{
							return false;
						}
					}
					for (int j = rectangle.X; j < rectangle.X + rectangle.Width; j++)
					{
						for (int k = rectangle.Y; k < rectangle.Y + rectangle.Height; k++)
						{
							if (Main.tile[j, k].active())
							{
								ushort type = Main.tile[j, k].type;
								if (!validTiles[(int)type])
								{
									return false;
								}
							}
						}
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x004F519C File Offset: 0x004F339C
		public Rectangle GetBoundingBox()
		{
			object @lock = this._lock;
			Rectangle result;
			lock (@lock)
			{
				if (this._structures.Count == 0)
				{
					result = Rectangle.Empty;
				}
				else
				{
					Point point = new Point(this._structures.Min((Rectangle rect) => rect.Left), this._structures.Min((Rectangle rect) => rect.Top));
					Point point2 = new Point(this._structures.Max((Rectangle rect) => rect.Right), this._structures.Max((Rectangle rect) => rect.Bottom));
					result = new Rectangle(point.X, point.Y, point2.X - point.X, point2.Y - point.Y);
				}
			}
			return result;
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x004F52E0 File Offset: 0x004F34E0
		public void AddStructure(Rectangle area, int padding = 0)
		{
			object @lock = this._lock;
			lock (@lock)
			{
				area.Inflate(padding, padding);
				this._structures.Add(area);
			}
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x004F5330 File Offset: 0x004F3530
		public void AddProtectedStructure(Rectangle area, int padding = 0)
		{
			object @lock = this._lock;
			lock (@lock)
			{
				area.Inflate(padding, padding);
				this._structures.Add(area);
				this._protectedStructures.Add(area);
			}
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x004F538C File Offset: 0x004F358C
		public void Reset()
		{
			object @lock = this._lock;
			lock (@lock)
			{
				this._protectedStructures.Clear();
			}
		}

		// Token: 0x040015C9 RID: 5577
		[JsonProperty]
		private readonly List<Rectangle> _structures = new List<Rectangle>(2048);

		// Token: 0x040015CA RID: 5578
		[JsonProperty]
		private readonly List<Rectangle> _protectedStructures = new List<Rectangle>(2048);

		// Token: 0x040015CB RID: 5579
		private readonly object _lock = new object();
	}
}
