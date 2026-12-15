using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000E2 RID: 226
	public struct Alpha8 : IPackedVector<byte>, IPackedVector, IEquatable<Alpha8>
	{
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x00036180 File Offset: 0x00034380
		// (set) Token: 0x060015CA RID: 5578 RVA: 0x00036188 File Offset: 0x00034388
		[CLSCompliant(false)]
		public byte PackedValue
		{
			get
			{
				return this.packedValue;
			}
			set
			{
				this.packedValue = value;
			}
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x00036191 File Offset: 0x00034391
		public Alpha8(float alpha)
		{
			this.packedValue = Alpha8.Pack(alpha);
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x0003619F File Offset: 0x0003439F
		public float ToAlpha()
		{
			return (float)this.packedValue / 255f;
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x000361AF File Offset: 0x000343AF
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = Alpha8.Pack(vector.W);
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x000361C2 File Offset: 0x000343C2
		Vector4 IPackedVector.ToVector4()
		{
			return new Vector4(0f, 0f, 0f, (float)this.packedValue / 255f);
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x000361E6 File Offset: 0x000343E6
		public override bool Equals(object obj)
		{
			return obj is Alpha8 && this.Equals((Alpha8)obj);
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x000361FE File Offset: 0x000343FE
		public bool Equals(Alpha8 other)
		{
			return this.packedValue == other.packedValue;
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x0003620E File Offset: 0x0003440E
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x00036220 File Offset: 0x00034420
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x0003622D File Offset: 0x0003442D
		public static bool operator ==(Alpha8 lhs, Alpha8 rhs)
		{
			return lhs.packedValue == rhs.packedValue;
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x0003623D File Offset: 0x0003443D
		public static bool operator !=(Alpha8 lhs, Alpha8 rhs)
		{
			return lhs.packedValue != rhs.packedValue;
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x00036250 File Offset: 0x00034450
		private static byte Pack(float alpha)
		{
			return (byte)Math.Round((double)(MathHelper.Clamp(alpha, 0f, 1f) * 255f));
		}

		// Token: 0x04000A8B RID: 2699
		private byte packedValue;
	}
}
