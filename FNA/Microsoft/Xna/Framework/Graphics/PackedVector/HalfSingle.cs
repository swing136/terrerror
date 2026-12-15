using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000E7 RID: 231
	public struct HalfSingle : IPackedVector<ushort>, IPackedVector, IEquatable<HalfSingle>
	{
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x000368F0 File Offset: 0x00034AF0
		// (set) Token: 0x0600160C RID: 5644 RVA: 0x000368F8 File Offset: 0x00034AF8
		[CLSCompliant(false)]
		public ushort PackedValue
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

		// Token: 0x0600160D RID: 5645 RVA: 0x00036901 File Offset: 0x00034B01
		public HalfSingle(float single)
		{
			this.packedValue = HalfTypeHelper.Convert(single);
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x0003690F File Offset: 0x00034B0F
		public float ToSingle()
		{
			return HalfTypeHelper.Convert(this.packedValue);
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x0003691C File Offset: 0x00034B1C
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = HalfTypeHelper.Convert(vector.X);
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x0003692F File Offset: 0x00034B2F
		Vector4 IPackedVector.ToVector4()
		{
			return new Vector4(this.ToSingle(), 0f, 0f, 1f);
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x0003694B File Offset: 0x00034B4B
		public override bool Equals(object obj)
		{
			return obj is HalfSingle && this.Equals((HalfSingle)obj);
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x00036963 File Offset: 0x00034B63
		public bool Equals(HalfSingle other)
		{
			return this.packedValue == other.packedValue;
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x00036973 File Offset: 0x00034B73
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00036985 File Offset: 0x00034B85
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x00036992 File Offset: 0x00034B92
		public static bool operator ==(HalfSingle lhs, HalfSingle rhs)
		{
			return lhs.packedValue == rhs.packedValue;
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x000369A2 File Offset: 0x00034BA2
		public static bool operator !=(HalfSingle lhs, HalfSingle rhs)
		{
			return lhs.packedValue != rhs.packedValue;
		}

		// Token: 0x04000A90 RID: 2704
		private ushort packedValue;
	}
}
