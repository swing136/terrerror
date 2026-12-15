using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000E6 RID: 230
	public struct Byte4 : IPackedVector<uint>, IPackedVector, IEquatable<Byte4>
	{
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x00036757 File Offset: 0x00034957
		// (set) Token: 0x060015FF RID: 5631 RVA: 0x0003675F File Offset: 0x0003495F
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

		// Token: 0x06001600 RID: 5632 RVA: 0x00036768 File Offset: 0x00034968
		public Byte4(Vector4 vector)
		{
			this.packedValue = Byte4.Pack(vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x0003678D File Offset: 0x0003498D
		public Byte4(float x, float y, float z, float w)
		{
			this.packedValue = Byte4.Pack(x, y, z, w);
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x000367A0 File Offset: 0x000349A0
		public Vector4 ToVector4()
		{
			return new Vector4(this.packedValue & 255U, this.packedValue >> 8 & 255U, this.packedValue >> 16 & 255U, this.packedValue >> 24);
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x000367EC File Offset: 0x000349EC
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = Byte4.Pack(vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x00036811 File Offset: 0x00034A11
		public static bool operator !=(Byte4 a, Byte4 b)
		{
			return a.packedValue != b.packedValue;
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x00036824 File Offset: 0x00034A24
		public static bool operator ==(Byte4 a, Byte4 b)
		{
			return a.packedValue == b.packedValue;
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x00036834 File Offset: 0x00034A34
		public override bool Equals(object obj)
		{
			return obj is Byte4 && this.Equals((Byte4)obj);
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x0003684C File Offset: 0x00034A4C
		public bool Equals(Byte4 other)
		{
			return this == other;
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x0003685A File Offset: 0x00034A5A
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x00036867 File Offset: 0x00034A67
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x0003687C File Offset: 0x00034A7C
		private static uint Pack(float x, float y, float z, float w)
		{
			return (uint)Math.Round((double)MathHelper.Clamp(x, 0f, 255f)) | (uint)Math.Round((double)MathHelper.Clamp(y, 0f, 255f)) << 8 | (uint)Math.Round((double)MathHelper.Clamp(z, 0f, 255f)) << 16 | (uint)Math.Round((double)MathHelper.Clamp(w, 0f, 255f)) << 24;
		}

		// Token: 0x04000A8F RID: 2703
		private uint packedValue;
	}
}
