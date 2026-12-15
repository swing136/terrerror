using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000EA RID: 234
	public struct HalfVector4 : IPackedVector<ulong>, IPackedVector, IEquatable<HalfVector4>
	{
		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06001628 RID: 5672 RVA: 0x00036C62 File Offset: 0x00034E62
		// (set) Token: 0x06001629 RID: 5673 RVA: 0x00036C6A File Offset: 0x00034E6A
		[CLSCompliant(false)]
		public ulong PackedValue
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

		// Token: 0x0600162A RID: 5674 RVA: 0x00036C73 File Offset: 0x00034E73
		public HalfVector4(float x, float y, float z, float w)
		{
			this.packedValue = HalfVector4.Pack(x, y, z, w);
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x00036C85 File Offset: 0x00034E85
		public HalfVector4(Vector4 vector)
		{
			this.packedValue = HalfVector4.Pack(vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x00036CAA File Offset: 0x00034EAA
		public Vector4 ToVector4()
		{
			return new Vector4(HalfTypeHelper.Convert((ushort)this.packedValue), HalfTypeHelper.Convert((ushort)(this.packedValue >> 16)), HalfTypeHelper.Convert((ushort)(this.packedValue >> 32)), HalfTypeHelper.Convert((ushort)(this.packedValue >> 48)));
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x00036CEA File Offset: 0x00034EEA
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = HalfVector4.Pack(vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x00036D0F File Offset: 0x00034F0F
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x0600162F RID: 5679 RVA: 0x00036D21 File Offset: 0x00034F21
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x00036D2E File Offset: 0x00034F2E
		public override bool Equals(object obj)
		{
			return obj is HalfVector4 && this.Equals((HalfVector4)obj);
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x00036D46 File Offset: 0x00034F46
		public bool Equals(HalfVector4 other)
		{
			return this.packedValue.Equals(other.packedValue);
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x00036D59 File Offset: 0x00034F59
		public static bool operator ==(HalfVector4 a, HalfVector4 b)
		{
			return a.Equals(b);
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x00036D63 File Offset: 0x00034F63
		public static bool operator !=(HalfVector4 a, HalfVector4 b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x00036D70 File Offset: 0x00034F70
		private static ulong Pack(float x, float y, float z, float w)
		{
			return (ulong)HalfTypeHelper.Convert(x) | (ulong)HalfTypeHelper.Convert(y) << 16 | (ulong)HalfTypeHelper.Convert(z) << 32 | (ulong)HalfTypeHelper.Convert(w) << 48;
		}

		// Token: 0x04000A92 RID: 2706
		private ulong packedValue;
	}
}
