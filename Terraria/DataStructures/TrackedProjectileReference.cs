using System;
using System.IO;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA7 RID: 2727
	public struct TrackedProjectileReference
	{
		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06004FC6 RID: 20422 RVA: 0x006D6F83 File Offset: 0x006D5183
		// (set) Token: 0x06004FC7 RID: 20423 RVA: 0x006D6F8B File Offset: 0x006D518B
		public ProjectileKey Key { get; private set; }

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06004FC8 RID: 20424 RVA: 0x006D6F94 File Offset: 0x006D5194
		// (set) Token: 0x06004FC9 RID: 20425 RVA: 0x006D6F9C File Offset: 0x006D519C
		public int ProjectileType { get; private set; }

		// Token: 0x06004FCA RID: 20426 RVA: 0x006D6FA5 File Offset: 0x006D51A5
		public void Set(Projectile proj)
		{
			this.Key = proj.key;
			this.ProjectileType = proj.type;
		}

		// Token: 0x06004FCB RID: 20427 RVA: 0x006D6FBF File Offset: 0x006D51BF
		public void Clear()
		{
			this = default(TrackedProjectileReference);
		}

		// Token: 0x06004FCC RID: 20428 RVA: 0x006D6FC8 File Offset: 0x006D51C8
		public void Write(BinaryWriter writer)
		{
			writer.Write(this.Key);
			writer.Write((short)this.ProjectileType);
		}

		// Token: 0x06004FCD RID: 20429 RVA: 0x006D6FE8 File Offset: 0x006D51E8
		public bool IsTracking(Projectile proj)
		{
			return proj.key == this.Key;
		}

		// Token: 0x06004FCE RID: 20430 RVA: 0x006D7002 File Offset: 0x006D5202
		public void Read(BinaryReader reader)
		{
			this.Key = (ProjectileKey)reader.ReadInt32();
			this.ProjectileType = (int)reader.ReadInt16();
		}

		// Token: 0x06004FCF RID: 20431 RVA: 0x006D7024 File Offset: 0x006D5224
		public override bool Equals(object obj)
		{
			if (!(obj is TrackedProjectileReference))
			{
				return false;
			}
			TrackedProjectileReference other = (TrackedProjectileReference)obj;
			return this.Equals(other);
		}

		// Token: 0x06004FD0 RID: 20432 RVA: 0x006D7049 File Offset: 0x006D5249
		public bool Equals(TrackedProjectileReference other)
		{
			return this.Key == other.Key && this.ProjectileType == other.ProjectileType;
		}

		// Token: 0x06004FD1 RID: 20433 RVA: 0x006D7078 File Offset: 0x006D5278
		public override int GetHashCode()
		{
			return this.Key.GetHashCode();
		}

		// Token: 0x06004FD2 RID: 20434 RVA: 0x006D7099 File Offset: 0x006D5299
		public static bool operator ==(TrackedProjectileReference c1, TrackedProjectileReference c2)
		{
			return c1.Equals(c2);
		}

		// Token: 0x06004FD3 RID: 20435 RVA: 0x006D70A3 File Offset: 0x006D52A3
		public static bool operator !=(TrackedProjectileReference c1, TrackedProjectileReference c2)
		{
			return !c1.Equals(c2);
		}
	}
}
