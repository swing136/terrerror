using System;
using System.IO;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD6 RID: 2774
	public struct TrackedProjectileReference
	{
		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06005000 RID: 20480 RVA: 0x006D5A18 File Offset: 0x006D3C18
		// (set) Token: 0x06005001 RID: 20481 RVA: 0x006D5A20 File Offset: 0x006D3C20
		public ProjectileKey Key { get; private set; }

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06005002 RID: 20482 RVA: 0x006D5A29 File Offset: 0x006D3C29
		// (set) Token: 0x06005003 RID: 20483 RVA: 0x006D5A31 File Offset: 0x006D3C31
		public int ProjectileType { get; private set; }

		// Token: 0x06005004 RID: 20484 RVA: 0x006D5A3A File Offset: 0x006D3C3A
		public void Set(Projectile proj)
		{
			this.Key = proj.key;
			this.ProjectileType = proj.type;
		}

		// Token: 0x06005005 RID: 20485 RVA: 0x006D5A54 File Offset: 0x006D3C54
		public void Clear()
		{
			this = default(TrackedProjectileReference);
		}

		// Token: 0x06005006 RID: 20486 RVA: 0x006D5A5D File Offset: 0x006D3C5D
		public void Write(BinaryWriter writer)
		{
			writer.Write(this.Key);
			writer.Write((short)this.ProjectileType);
		}

		// Token: 0x06005007 RID: 20487 RVA: 0x006D5A7D File Offset: 0x006D3C7D
		public bool IsTracking(Projectile proj)
		{
			return proj.key == this.Key;
		}

		// Token: 0x06005008 RID: 20488 RVA: 0x006D5A97 File Offset: 0x006D3C97
		public void Read(BinaryReader reader)
		{
			this.Key = (ProjectileKey)reader.ReadInt32();
			this.ProjectileType = (int)reader.ReadInt16();
		}

		// Token: 0x06005009 RID: 20489 RVA: 0x006D5AB8 File Offset: 0x006D3CB8
		public override bool Equals(object obj)
		{
			if (!(obj is TrackedProjectileReference))
			{
				return false;
			}
			TrackedProjectileReference other = (TrackedProjectileReference)obj;
			return this.Equals(other);
		}

		// Token: 0x0600500A RID: 20490 RVA: 0x006D5ADD File Offset: 0x006D3CDD
		public bool Equals(TrackedProjectileReference other)
		{
			return this.Key == other.Key && this.ProjectileType == other.ProjectileType;
		}

		// Token: 0x0600500B RID: 20491 RVA: 0x006D5B0C File Offset: 0x006D3D0C
		public override int GetHashCode()
		{
			return this.Key.GetHashCode();
		}

		// Token: 0x0600500C RID: 20492 RVA: 0x006D5B2D File Offset: 0x006D3D2D
		public static bool operator ==(TrackedProjectileReference c1, TrackedProjectileReference c2)
		{
			return c1.Equals(c2);
		}

		// Token: 0x0600500D RID: 20493 RVA: 0x006D5B37 File Offset: 0x006D3D37
		public static bool operator !=(TrackedProjectileReference c1, TrackedProjectileReference c2)
		{
			return !c1.Equals(c2);
		}
	}
}
