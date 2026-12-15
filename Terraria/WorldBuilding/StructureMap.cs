using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Terraria.ID;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001E0 RID: 480
	public class StructureMap
	{
		// Token: 0x06001DDE RID: 7646 RVA: 0x0052982C File Offset: 0x00527A2C
		public bool CanPlace(Rectangle area, int padding = 0)
		{
			return this.CanPlace(area, TileID.Sets.GeneralPlacementTiles, padding);
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x0052983C File Offset: 0x00527A3C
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

		// Token: 0x06001DE0 RID: 7648 RVA: 0x005299A4 File Offset: 0x00527BA4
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

		// Token: 0x06001DE1 RID: 7649 RVA: 0x00529AE8 File Offset: 0x00527CE8
		public void AddStructure(Rectangle area, int padding = 0)
		{
			object @lock = this._lock;
			lock (@lock)
			{
				area.Inflate(padding, padding);
				this._structures.Add(area);
			}
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x00529B38 File Offset: 0x00527D38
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

		// Token: 0x06001DE3 RID: 7651 RVA: 0x00529B94 File Offset: 0x00527D94
		public void Reset()
		{
			object @lock = this._lock;
			lock (@lock)
			{
				this._protectedStructures.Clear();
			}
		}

		// Token: 0x040018A9 RID: 6313
		[JsonProperty]
		private readonly List<Rectangle> _structures = new List<Rectangle>(2048);

		// Token: 0x040018AA RID: 6314
		[JsonProperty]
		private readonly List<Rectangle> _protectedStructures = new List<Rectangle>(2048);

		// Token: 0x040018AB RID: 6315
		private readonly object _lock = new object();
	}
}
