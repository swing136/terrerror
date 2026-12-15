using System;
using System.Runtime.InteropServices;
using Terraria.Testing;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA0 RID: 2720
	[StructLayout(LayoutKind.Explicit)]
	public struct ProjectileKey : IEquatable<ProjectileKey>
	{
		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06004F83 RID: 20355 RVA: 0x006D4B58 File Offset: 0x006D2D58
		public int Spawner
		{
			get
			{
				return (int)(this.bits & 255U);
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06004F84 RID: 20356 RVA: 0x006D4B66 File Offset: 0x006D2D66
		public int Index
		{
			get
			{
				return (int)(this.bits >> 8 & 1023U);
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06004F85 RID: 20357 RVA: 0x006D4B76 File Offset: 0x006D2D76
		public int Generation
		{
			get
			{
				return (int)(this.bits >> 18 & 16383U);
			}
		}

		// Token: 0x06004F86 RID: 20358 RVA: 0x006D4B87 File Offset: 0x006D2D87
		public override string ToString()
		{
			return string.Format("spawner:{0}, index:{1}, gen:{2}", this.Spawner, this.Index, this.Generation);
		}

		// Token: 0x06004F87 RID: 20359 RVA: 0x006D4BB4 File Offset: 0x006D2DB4
		private static uint Pack(int spawner, int index, int generation)
		{
			Invariant.Assert<int>(spawner >= 0 && spawner <= 255, "Index out of range 'spawner': {0}", spawner);
			Invariant.Assert<int>(index >= 0 && index <= 1000, "Index out of range 'index': {0}", index);
			return (uint)((spawner & 255) | (index & 1023) << 8 | (generation & 16383) << 18);
		}

		// Token: 0x06004F88 RID: 20360 RVA: 0x006D4C17 File Offset: 0x006D2E17
		private ProjectileKey(uint bits)
		{
			this = default(ProjectileKey);
			this.bits = bits;
		}

		// Token: 0x06004F89 RID: 20361 RVA: 0x006D4C27 File Offset: 0x006D2E27
		private ProjectileKey(float bits)
		{
			this = default(ProjectileKey);
			this.floatBits = bits;
		}

		// Token: 0x06004F8A RID: 20362 RVA: 0x006D4C37 File Offset: 0x006D2E37
		public ProjectileKey(int spawner, int index, int generation)
		{
			this = new ProjectileKey(ProjectileKey.Pack(spawner, index, generation));
		}

		// Token: 0x06004F8B RID: 20363 RVA: 0x006D4C47 File Offset: 0x006D2E47
		public static implicit operator uint(ProjectileKey p)
		{
			return p.bits;
		}

		// Token: 0x06004F8C RID: 20364 RVA: 0x006D4C47 File Offset: 0x006D2E47
		public static implicit operator int(ProjectileKey p)
		{
			return (int)p.bits;
		}

		// Token: 0x06004F8D RID: 20365 RVA: 0x006D4C4F File Offset: 0x006D2E4F
		public static implicit operator float(ProjectileKey p)
		{
			return p.floatBits;
		}

		// Token: 0x06004F8E RID: 20366 RVA: 0x006D4C57 File Offset: 0x006D2E57
		public static explicit operator ProjectileKey(int i)
		{
			return new ProjectileKey((uint)i);
		}

		// Token: 0x06004F8F RID: 20367 RVA: 0x006D4C57 File Offset: 0x006D2E57
		public static explicit operator ProjectileKey(uint u)
		{
			return new ProjectileKey(u);
		}

		// Token: 0x06004F90 RID: 20368 RVA: 0x006D4C5F File Offset: 0x006D2E5F
		public static explicit operator ProjectileKey(float f)
		{
			return new ProjectileKey(f);
		}

		// Token: 0x06004F91 RID: 20369 RVA: 0x006D4C67 File Offset: 0x006D2E67
		public bool Equals(ProjectileKey other)
		{
			return this == other;
		}

		// Token: 0x06004F92 RID: 20370 RVA: 0x006D4C7C File Offset: 0x006D2E7C
		public bool TryGet(out Projectile proj)
		{
			return Projectile.TryLookup(this, out proj);
		}

		// Token: 0x06004F93 RID: 20371 RVA: 0x006D4C8A File Offset: 0x006D2E8A
		public bool TryGetActive(out Projectile proj)
		{
			return Projectile.TryLookup(this, out proj) && proj.active;
		}

		// Token: 0x06004F94 RID: 20372 RVA: 0x006D4CA3 File Offset: 0x006D2EA3
		public bool TryGetActive(int expectedType, out Projectile proj)
		{
			if (!this.TryGetActive(out proj))
			{
				return false;
			}
			Invariant.Assert<int, int>(proj.type == expectedType, "Expected Type: {0}, got: {1}", expectedType, proj.type);
			return proj.type == expectedType;
		}

		// Token: 0x06004F95 RID: 20373 RVA: 0x006D4CD8 File Offset: 0x006D2ED8
		public bool TryGetActive(bool[] expectedTypes, out Projectile proj)
		{
			if (!this.TryGetActive(out proj))
			{
				return false;
			}
			Invariant.Assert<int>(proj.type >= 0 && expectedTypes[proj.type], "Expected Type invalid for bool array: {0}", proj.type);
			return proj.type >= 0 && expectedTypes[proj.type];
		}

		// Token: 0x040076FD RID: 30461
		[FieldOffset(0)]
		private readonly uint bits;

		// Token: 0x040076FE RID: 30462
		[FieldOffset(0)]
		private readonly float floatBits;
	}
}
