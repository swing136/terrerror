using System;
using System.Runtime.InteropServices;
using Terraria.Testing;

namespace Terraria.DataStructures
{
	// Token: 0x02000A78 RID: 2680
	[StructLayout(LayoutKind.Explicit)]
	public struct ProjectileKey : IEquatable<ProjectileKey>
	{
		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06004F1E RID: 20254 RVA: 0x006D5307 File Offset: 0x006D3507
		public int Spawner
		{
			get
			{
				return (int)(this.bits & 255U);
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06004F1F RID: 20255 RVA: 0x006D5315 File Offset: 0x006D3515
		public int Index
		{
			get
			{
				return (int)(this.bits >> 8 & 1023U);
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06004F20 RID: 20256 RVA: 0x006D5325 File Offset: 0x006D3525
		public int Generation
		{
			get
			{
				return (int)(this.bits >> 18 & 16383U);
			}
		}

		// Token: 0x06004F21 RID: 20257 RVA: 0x006D5336 File Offset: 0x006D3536
		public override string ToString()
		{
			return string.Format("spawner:{0}, index:{1}, gen:{2}", this.Spawner, this.Index, this.Generation);
		}

		// Token: 0x06004F22 RID: 20258 RVA: 0x006D5364 File Offset: 0x006D3564
		private static uint Pack(int spawner, int index, int generation)
		{
			Invariant.Assert<int>(spawner >= 0 && spawner <= 255, "Index out of range 'spawner': {0}", spawner);
			Invariant.Assert<int>(index >= 0 && index <= 1000, "Index out of range 'index': {0}", index);
			return (uint)((spawner & 255) | (index & 1023) << 8 | (generation & 16383) << 18);
		}

		// Token: 0x06004F23 RID: 20259 RVA: 0x006D53C7 File Offset: 0x006D35C7
		private ProjectileKey(uint bits)
		{
			this = default(ProjectileKey);
			this.bits = bits;
		}

		// Token: 0x06004F24 RID: 20260 RVA: 0x006D53D7 File Offset: 0x006D35D7
		private ProjectileKey(float bits)
		{
			this = default(ProjectileKey);
			this.floatBits = bits;
		}

		// Token: 0x06004F25 RID: 20261 RVA: 0x006D53E7 File Offset: 0x006D35E7
		public ProjectileKey(int spawner, int index, int generation)
		{
			this = new ProjectileKey(ProjectileKey.Pack(spawner, index, generation));
		}

		// Token: 0x06004F26 RID: 20262 RVA: 0x006D53F7 File Offset: 0x006D35F7
		public static implicit operator uint(ProjectileKey p)
		{
			return p.bits;
		}

		// Token: 0x06004F27 RID: 20263 RVA: 0x006D53F7 File Offset: 0x006D35F7
		public static implicit operator int(ProjectileKey p)
		{
			return (int)p.bits;
		}

		// Token: 0x06004F28 RID: 20264 RVA: 0x006D53FF File Offset: 0x006D35FF
		public static implicit operator float(ProjectileKey p)
		{
			return p.floatBits;
		}

		// Token: 0x06004F29 RID: 20265 RVA: 0x006D5407 File Offset: 0x006D3607
		public static explicit operator ProjectileKey(int i)
		{
			return new ProjectileKey((uint)i);
		}

		// Token: 0x06004F2A RID: 20266 RVA: 0x006D5407 File Offset: 0x006D3607
		public static explicit operator ProjectileKey(uint u)
		{
			return new ProjectileKey(u);
		}

		// Token: 0x06004F2B RID: 20267 RVA: 0x006D540F File Offset: 0x006D360F
		public static explicit operator ProjectileKey(float f)
		{
			return new ProjectileKey(f);
		}

		// Token: 0x06004F2C RID: 20268 RVA: 0x006D5417 File Offset: 0x006D3617
		public bool Equals(ProjectileKey other)
		{
			return this == other;
		}

		// Token: 0x06004F2D RID: 20269 RVA: 0x006D542C File Offset: 0x006D362C
		public bool TryGet(out Projectile proj)
		{
			return Projectile.TryLookup(this, out proj);
		}

		// Token: 0x06004F2E RID: 20270 RVA: 0x006D543A File Offset: 0x006D363A
		public bool TryGetActive(out Projectile proj)
		{
			return Projectile.TryLookup(this, out proj) && proj.active;
		}

		// Token: 0x06004F2F RID: 20271 RVA: 0x006D5453 File Offset: 0x006D3653
		public bool TryGetActive(int expectedType, out Projectile proj)
		{
			if (!this.TryGetActive(out proj))
			{
				return false;
			}
			Invariant.Assert<int, int>(proj.type == expectedType, "Expected Type: {0}, got: {1}", expectedType, proj.type);
			return proj.type == expectedType;
		}

		// Token: 0x06004F30 RID: 20272 RVA: 0x006D5488 File Offset: 0x006D3688
		public bool TryGetActive(bool[] expectedTypes, out Projectile proj)
		{
			if (!this.TryGetActive(out proj))
			{
				return false;
			}
			Invariant.Assert<int>(proj.type >= 0 && expectedTypes[proj.type], "Expected Type invalid for bool array: {0}", proj.type);
			return proj.type >= 0 && expectedTypes[proj.type];
		}

		// Token: 0x04007682 RID: 30338
		[FieldOffset(0)]
		private readonly uint bits;

		// Token: 0x04007683 RID: 30339
		[FieldOffset(0)]
		private readonly float floatBits;
	}
}
