using System;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x0200058E RID: 1422
	public struct PlayerNPCHitSource : IEquatable<PlayerNPCHitSource>
	{
		// Token: 0x06003247 RID: 12871 RVA: 0x005CCAAF File Offset: 0x005CACAF
		public PlayerNPCHitSource(int itemType, int projType, string other)
		{
			this.ItemType = itemType;
			this.ProjType = projType;
			this.Other = other;
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06003248 RID: 12872 RVA: 0x005CCAC8 File Offset: 0x005CACC8
		public string Name
		{
			get
			{
				if (this.ItemType != 0)
				{
					Item item;
					if (ContentSamples.ItemsByType.TryGetValue(this.ItemType, out item))
					{
						return item.Name;
					}
					return "Item " + this.ItemType;
				}
				else
				{
					if (this.ProjType == 0)
					{
						return this.Other;
					}
					Projectile projectile;
					if (ContentSamples.ProjectilesByType.TryGetValue(this.ProjType, out projectile))
					{
						return projectile.Name;
					}
					return "Projectile " + this.ItemType;
				}
			}
		}

		// Token: 0x06003249 RID: 12873 RVA: 0x005CCB4D File Offset: 0x005CAD4D
		public static PlayerNPCHitSource FromItem(int itemType)
		{
			return new PlayerNPCHitSource(itemType, 0, null);
		}

		// Token: 0x0600324A RID: 12874 RVA: 0x005CCB57 File Offset: 0x005CAD57
		public static PlayerNPCHitSource FromProjectile(int projType)
		{
			return new PlayerNPCHitSource(0, projType, null);
		}

		// Token: 0x0600324B RID: 12875 RVA: 0x005CCB61 File Offset: 0x005CAD61
		public static PlayerNPCHitSource FromOther(string s)
		{
			return new PlayerNPCHitSource(0, 0, null);
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x005CCB6B File Offset: 0x005CAD6B
		public bool Equals(PlayerNPCHitSource other)
		{
			return this.ItemType == other.ItemType && this.ProjType == other.ProjType && this.Other == other.Other;
		}

		// Token: 0x0600324D RID: 12877 RVA: 0x005CCB9C File Offset: 0x005CAD9C
		public override int GetHashCode()
		{
			return ((17 * 31 + this.ItemType) * 31 + this.ProjType) * 31 + this.Other.GetHashCode();
		}

		// Token: 0x0600324E RID: 12878 RVA: 0x005CCBC3 File Offset: 0x005CADC3
		public override bool Equals(object other)
		{
			return other is PlayerNPCHitSource && this.Equals((PlayerNPCHitSource)other);
		}

		// Token: 0x0600324F RID: 12879 RVA: 0x005CCBDB File Offset: 0x005CADDB
		public static bool operator ==(PlayerNPCHitSource left, PlayerNPCHitSource right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003250 RID: 12880 RVA: 0x005CCBE5 File Offset: 0x005CADE5
		public static bool operator !=(PlayerNPCHitSource left, PlayerNPCHitSource right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0400618A RID: 24970
		public readonly int ItemType;

		// Token: 0x0400618B RID: 24971
		public readonly int ProjType;

		// Token: 0x0400618C RID: 24972
		public readonly string Other;
	}
}
