using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000F4 RID: 244
	public struct Short2 : IPackedVector<uint>, IPackedVector, IEquatable<Short2>
	{
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06001697 RID: 5783 RVA: 0x00037909 File Offset: 0x00035B09
		// (set) Token: 0x06001698 RID: 5784 RVA: 0x00037911 File Offset: 0x00035B11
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

		// Token: 0x06001699 RID: 5785 RVA: 0x0003791A File Offset: 0x00035B1A
		public Short2(Vector2 vector)
		{
			this.packedValue = Short2.Pack(vector.X, vector.Y);
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x00037933 File Offset: 0x00035B33
		public Short2(float x, float y)
		{
			this.packedValue = Short2.Pack(x, y);
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x00037942 File Offset: 0x00035B42
		public Vector2 ToVector2()
		{
			return new Vector2((float)((short)(this.packedValue & 65535U)), (float)((short)(this.packedValue >> 16)));
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x00037962 File Offset: 0x00035B62
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = Short2.Pack(vector.X, vector.Y);
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x0003797B File Offset: 0x00035B7B
		Vector4 IPackedVector.ToVector4()
		{
			return new Vector4(this.ToVector2(), 0f, 1f);
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x00037992 File Offset: 0x00035B92
		public static bool operator !=(Short2 a, Short2 b)
		{
			return a.packedValue != b.packedValue;
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x000379A5 File Offset: 0x00035BA5
		public static bool operator ==(Short2 a, Short2 b)
		{
			return a.packedValue == b.packedValue;
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x000379B5 File Offset: 0x00035BB5
		public override bool Equals(object obj)
		{
			return obj is Short2 && this.Equals((Short2)obj);
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x000379CD File Offset: 0x00035BCD
		public bool Equals(Short2 other)
		{
			return this == other;
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x000379DB File Offset: 0x00035BDB
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x000379E8 File Offset: 0x00035BE8
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x000379FA File Offset: 0x00035BFA
		private static uint Pack(float x, float y)
		{
			return (uint)(((int)Math.Round((double)MathHelper.Clamp(x, -32768f, 32767f)) & 65535) | (int)Math.Round((double)MathHelper.Clamp(y, -32768f, 32767f)) << 16);
		}

		// Token: 0x04000A9A RID: 2714
		private uint packedValue;
	}
}
