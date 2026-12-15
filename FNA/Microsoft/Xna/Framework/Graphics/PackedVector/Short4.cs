using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000F5 RID: 245
	public struct Short4 : IPackedVector<ulong>, IPackedVector, IEquatable<Short4>
	{
		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060016A5 RID: 5797 RVA: 0x00037A34 File Offset: 0x00035C34
		// (set) Token: 0x060016A6 RID: 5798 RVA: 0x00037A3C File Offset: 0x00035C3C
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

		// Token: 0x060016A7 RID: 5799 RVA: 0x00037A45 File Offset: 0x00035C45
		public Short4(Vector4 vector)
		{
			this.packedValue = Short4.Pack(vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x00037A6A File Offset: 0x00035C6A
		public Short4(float x, float y, float z, float w)
		{
			this.packedValue = Short4.Pack(x, y, z, w);
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x00037A7C File Offset: 0x00035C7C
		public Vector4 ToVector4()
		{
			return new Vector4((float)((short)(this.packedValue & 65535UL)), (float)((short)(this.packedValue >> 16 & 65535UL)), (float)((short)(this.packedValue >> 32 & 65535UL)), (float)((short)(this.packedValue >> 48)));
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x00037ACC File Offset: 0x00035CCC
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = Short4.Pack(vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x00037AF1 File Offset: 0x00035CF1
		public static bool operator !=(Short4 a, Short4 b)
		{
			return a.PackedValue != b.PackedValue;
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x00037B06 File Offset: 0x00035D06
		public static bool operator ==(Short4 a, Short4 b)
		{
			return a.PackedValue == b.PackedValue;
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x00037B18 File Offset: 0x00035D18
		public override bool Equals(object obj)
		{
			return obj is Short4 && this.Equals((Short4)obj);
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x00037B30 File Offset: 0x00035D30
		public bool Equals(Short4 other)
		{
			return this == other;
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x00037B3E File Offset: 0x00035D3E
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x00037B4B File Offset: 0x00035D4B
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x00037B60 File Offset: 0x00035D60
		private static ulong Pack(float x, float y, float z, float w)
		{
			return (ulong)(((long)Math.Round((double)MathHelper.Clamp(x, -32768f, 32767f)) & 65535L) | ((long)Math.Round((double)MathHelper.Clamp(y, -32768f, 32767f)) << 16 & (long)((ulong)-65536)) | ((long)Math.Round((double)MathHelper.Clamp(z, -32768f, 32767f)) << 32 & 281470681743360L) | (long)Math.Round((double)MathHelper.Clamp(w, -32768f, 32767f)) << 48);
		}

		// Token: 0x04000A9B RID: 2715
		private ulong packedValue;
	}
}
