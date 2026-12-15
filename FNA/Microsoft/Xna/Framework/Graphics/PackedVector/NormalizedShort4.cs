using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000F0 RID: 240
	public struct NormalizedShort4 : IPackedVector<ulong>, IPackedVector, IEquatable<NormalizedShort4>
	{
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x0003723B File Offset: 0x0003543B
		// (set) Token: 0x06001663 RID: 5731 RVA: 0x00037243 File Offset: 0x00035443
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

		// Token: 0x06001664 RID: 5732 RVA: 0x0003724C File Offset: 0x0003544C
		public NormalizedShort4(Vector4 vector)
		{
			this.packedValue = NormalizedShort4.Pack(vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x00037271 File Offset: 0x00035471
		public NormalizedShort4(float x, float y, float z, float w)
		{
			this.packedValue = NormalizedShort4.Pack(x, y, z, w);
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00037284 File Offset: 0x00035484
		public Vector4 ToVector4()
		{
			return new Vector4((float)((short)(this.packedValue & 65535UL)) / 32767f, (float)((short)(this.packedValue >> 16 & 65535UL)) / 32767f, (float)((short)(this.packedValue >> 32 & 65535UL)) / 32767f, (float)((short)(this.packedValue >> 48 & 65535UL)) / 32767f);
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x000372F3 File Offset: 0x000354F3
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = NormalizedShort4.Pack(vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x00037318 File Offset: 0x00035518
		public static bool operator !=(NormalizedShort4 a, NormalizedShort4 b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x00037325 File Offset: 0x00035525
		public static bool operator ==(NormalizedShort4 a, NormalizedShort4 b)
		{
			return a.Equals(b);
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x0003732F File Offset: 0x0003552F
		public override bool Equals(object obj)
		{
			return obj is NormalizedShort4 && this.Equals((NormalizedShort4)obj);
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x00037347 File Offset: 0x00035547
		public bool Equals(NormalizedShort4 other)
		{
			return this.packedValue.Equals(other.packedValue);
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x0003735A File Offset: 0x0003555A
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x00037367 File Offset: 0x00035567
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x0003737C File Offset: 0x0003557C
		private static ulong Pack(float x, float y, float z, float w)
		{
			ulong num = (ulong)MathHelper.Clamp((float)Math.Round((double)(x * 32767f)), -32767f, 32767f) & 65535UL;
			ulong num2 = ((ulong)MathHelper.Clamp((float)Math.Round((double)(y * 32767f)), -32767f, 32767f) & 65535UL) << 16;
			ulong num3 = ((ulong)MathHelper.Clamp((float)Math.Round((double)(z * 32767f)), -32767f, 32767f) & 65535UL) << 32;
			ulong num4 = ((ulong)MathHelper.Clamp((float)Math.Round((double)(w * 32767f)), -32767f, 32767f) & 65535UL) << 48;
			return num | num2 | num3 | num4;
		}

		// Token: 0x04000A96 RID: 2710
		private ulong packedValue;
	}
}
