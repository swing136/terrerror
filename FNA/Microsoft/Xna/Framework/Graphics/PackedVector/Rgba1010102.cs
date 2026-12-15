using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000F3 RID: 243
	public struct Rgba1010102 : IPackedVector<uint>, IPackedVector, IEquatable<Rgba1010102>
	{
		// Token: 0x17000359 RID: 857
		// (get) Token: 0x0600168A RID: 5770 RVA: 0x0003773D File Offset: 0x0003593D
		// (set) Token: 0x0600168B RID: 5771 RVA: 0x00037745 File Offset: 0x00035945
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

		// Token: 0x0600168C RID: 5772 RVA: 0x0003774E File Offset: 0x0003594E
		public Rgba1010102(float x, float y, float z, float w)
		{
			this.packedValue = Rgba1010102.Pack(x, y, z, w);
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x00037760 File Offset: 0x00035960
		public Rgba1010102(Vector4 vector)
		{
			this.packedValue = Rgba1010102.Pack(vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x00037788 File Offset: 0x00035988
		public Vector4 ToVector4()
		{
			return new Vector4((this.packedValue & 1023U) / 1023f, (this.packedValue >> 10 & 1023U) / 1023f, (this.packedValue >> 20 & 1023U) / 1023f, (this.packedValue >> 30) / 3f);
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x000377ED File Offset: 0x000359ED
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = Rgba1010102.Pack(vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x00037812 File Offset: 0x00035A12
		public override bool Equals(object obj)
		{
			return obj is Rgba1010102 && this.Equals((Rgba1010102)obj);
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x0003782A File Offset: 0x00035A2A
		public bool Equals(Rgba1010102 other)
		{
			return this.packedValue == other.packedValue;
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x0003783A File Offset: 0x00035A3A
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x0003784C File Offset: 0x00035A4C
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x00037859 File Offset: 0x00035A59
		public static bool operator ==(Rgba1010102 lhs, Rgba1010102 rhs)
		{
			return lhs.packedValue == rhs.packedValue;
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x00037869 File Offset: 0x00035A69
		public static bool operator !=(Rgba1010102 lhs, Rgba1010102 rhs)
		{
			return lhs.packedValue != rhs.packedValue;
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x0003787C File Offset: 0x00035A7C
		private static uint Pack(float x, float y, float z, float w)
		{
			return (uint)Math.Round((double)(MathHelper.Clamp(x, 0f, 1f) * 1023f)) | (uint)Math.Round((double)(MathHelper.Clamp(y, 0f, 1f) * 1023f)) << 10 | (uint)Math.Round((double)(MathHelper.Clamp(z, 0f, 1f) * 1023f)) << 20 | (uint)Math.Round((double)(MathHelper.Clamp(w, 0f, 1f) * 3f)) << 30;
		}

		// Token: 0x04000A99 RID: 2713
		private uint packedValue;
	}
}
