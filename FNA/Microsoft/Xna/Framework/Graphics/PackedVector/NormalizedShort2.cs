using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000EF RID: 239
	public struct NormalizedShort2 : IPackedVector<uint>, IPackedVector, IEquatable<NormalizedShort2>
	{
		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06001654 RID: 5716 RVA: 0x000370EA File Offset: 0x000352EA
		// (set) Token: 0x06001655 RID: 5717 RVA: 0x000370F2 File Offset: 0x000352F2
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

		// Token: 0x06001656 RID: 5718 RVA: 0x000370FB File Offset: 0x000352FB
		public NormalizedShort2(Vector2 vector)
		{
			this.packedValue = NormalizedShort2.Pack(vector.X, vector.Y);
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00037114 File Offset: 0x00035314
		public NormalizedShort2(float x, float y)
		{
			this.packedValue = NormalizedShort2.Pack(x, y);
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x00037123 File Offset: 0x00035323
		public Vector2 ToVector2()
		{
			return new Vector2((float)((short)(this.packedValue & 65535U)) / 32767f, (float)((short)(this.packedValue >> 16)) / 32767f);
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x0003714F File Offset: 0x0003534F
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = NormalizedShort2.Pack(vector.X, vector.Y);
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00037168 File Offset: 0x00035368
		Vector4 IPackedVector.ToVector4()
		{
			return new Vector4(this.ToVector2(), 0f, 1f);
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x0003717F File Offset: 0x0003537F
		public static bool operator !=(NormalizedShort2 a, NormalizedShort2 b)
		{
			return !a.Equals(b);
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x0003718C File Offset: 0x0003538C
		public static bool operator ==(NormalizedShort2 a, NormalizedShort2 b)
		{
			return a.Equals(b);
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00037196 File Offset: 0x00035396
		public override bool Equals(object obj)
		{
			return obj is NormalizedShort2 && this.Equals((NormalizedShort2)obj);
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x000371AE File Offset: 0x000353AE
		public bool Equals(NormalizedShort2 other)
		{
			return this.packedValue.Equals(other.packedValue);
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x000371C1 File Offset: 0x000353C1
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x000371CE File Offset: 0x000353CE
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x000371E0 File Offset: 0x000353E0
		private static uint Pack(float x, float y)
		{
			uint num = (uint)((int)MathHelper.Clamp((float)Math.Round((double)(x * 32767f)), -32767f, 32767f) & 65535);
			uint num2 = (uint)((uint)((int)MathHelper.Clamp((float)Math.Round((double)(y * 32767f)), -32767f, 32767f) & 65535) << 16);
			return num | num2;
		}

		// Token: 0x04000A95 RID: 2709
		private uint packedValue;
	}
}
