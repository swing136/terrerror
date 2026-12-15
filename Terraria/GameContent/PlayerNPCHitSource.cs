using System;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x020004F9 RID: 1273
	public struct PlayerNPCHitSource : IEquatable<PlayerNPCHitSource>
	{
		// Token: 0x06002EF9 RID: 12025 RVA: 0x005B2FB2 File Offset: 0x005B11B2
		public PlayerNPCHitSource(int itemType, int projType, string other)
		{
			this.ItemType = itemType;
			this.ProjType = projType;
			this.Other = other;
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06002EFA RID: 12026 RVA: 0x005B2FCC File Offset: 0x005B11CC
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

		// Token: 0x06002EFB RID: 12027 RVA: 0x005B3051 File Offset: 0x005B1251
		public static PlayerNPCHitSource FromItem(int itemType)
		{
			return new PlayerNPCHitSource(itemType, 0, null);
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x005B305B File Offset: 0x005B125B
		public static PlayerNPCHitSource FromProjectile(int projType)
		{
			return new PlayerNPCHitSource(0, projType, null);
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x005B3065 File Offset: 0x005B1265
		public static PlayerNPCHitSource FromOther(string s)
		{
			return new PlayerNPCHitSource(0, 0, null);
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x005B306F File Offset: 0x005B126F
		public bool Equals(PlayerNPCHitSource other)
		{
			return this.ItemType == other.ItemType && this.ProjType == other.ProjType && this.Other == other.Other;
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x005B30A0 File Offset: 0x005B12A0
		public override int GetHashCode()
		{
			return ((17 * 31 + this.ItemType) * 31 + this.ProjType) * 31 + this.Other.GetHashCode();
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x005B30C7 File Offset: 0x005B12C7
		public override bool Equals(object other)
		{
			return other is PlayerNPCHitSource && this.Equals((PlayerNPCHitSource)other);
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x005B30DF File Offset: 0x005B12DF
		public static bool operator ==(PlayerNPCHitSource left, PlayerNPCHitSource right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x005B30E9 File Offset: 0x005B12E9
		public static bool operator !=(PlayerNPCHitSource left, PlayerNPCHitSource right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04005FBE RID: 24510
		public readonly int ItemType;

		// Token: 0x04005FBF RID: 24511
		public readonly int ProjType;

		// Token: 0x04005FC0 RID: 24512
		public readonly string Other;
	}
}
