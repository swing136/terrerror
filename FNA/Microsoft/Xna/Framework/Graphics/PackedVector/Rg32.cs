using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000F1 RID: 241
	public struct Rg32 : IPackedVector<uint>, IPackedVector, IEquatable<Rg32>
	{
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x0600166F RID: 5743 RVA: 0x0003742F File Offset: 0x0003562F
		// (set) Token: 0x06001670 RID: 5744 RVA: 0x00037437 File Offset: 0x00035637
		[CLSCompliant(false)]
		public uint PackedValue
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

		// Token: 0x06001671 RID: 5745 RVA: 0x00037440 File Offset: 0x00035640
		public Rg32(float x, float y)
		{
			this.packedValue = Rg32.Pack(x, y);
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x0003744F File Offset: 0x0003564F
		public Rg32(Vector2 vector)
		{
			this.packedValue = Rg32.Pack(vector.X, vector.Y);
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x00037468 File Offset: 0x00035668
		public Vector2 ToVector2()
		{
			return new Vector2((this.packedValue & 65535U) / 65535f, (this.packedValue >> 16) / 65535f);
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x00037494 File Offset: 0x00035694
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = Rg32.Pack(vector.X, vector.Y);
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x000374AD File Offset: 0x000356AD
		Vector4 IPackedVector.ToVector4()
		{
			return new Vector4(this.ToVector2(), 0f, 1f);
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x000374C4 File Offset: 0x000356C4
		public override bool Equals(object obj)
		{
			return obj is Rg32 && this.Equals((Rg32)obj);
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x000374DC File Offset: 0x000356DC
		public bool Equals(Rg32 other)
		{
			return this.packedValue == other.packedValue;
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x000374EC File Offset: 0x000356EC
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x000374FE File Offset: 0x000356FE
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x0003750B File Offset: 0x0003570B
		public static bool operator ==(Rg32 lhs, Rg32 rhs)
		{
			return lhs.packedValue == rhs.packedValue;
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x0003751B File Offset: 0x0003571B
		public static bool operator !=(Rg32 lhs, Rg32 rhs)
		{
			return lhs.packedValue != rhs.packedValue;
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x0003752E File Offset: 0x0003572E
		private static uint Pack(float x, float y)
		{
			return (uint)Math.Round((double)(MathHelper.Clamp(x, 0f, 1f) * 65535f)) | (uint)Math.Round((double)(MathHelper.Clamp(y, 0f, 1f) * 65535f)) << 16;
		}

		// Token: 0x04000A97 RID: 2711
		private uint packedValue;
	}
}
