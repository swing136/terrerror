using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000E9 RID: 233
	public struct HalfVector2 : IPackedVector<uint>, IPackedVector, IEquatable<HalfVector2>
	{
		// Token: 0x17000350 RID: 848
		// (get) Token: 0x0600161A RID: 5658 RVA: 0x00036B4D File Offset: 0x00034D4D
		// (set) Token: 0x0600161B RID: 5659 RVA: 0x00036B55 File Offset: 0x00034D55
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

		// Token: 0x0600161C RID: 5660 RVA: 0x00036B5E File Offset: 0x00034D5E
		public HalfVector2(float x, float y)
		{
			this.packedValue = HalfVector2.PackHelper(x, y);
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00036B6D File Offset: 0x00034D6D
		public HalfVector2(Vector2 vector)
		{
			this.packedValue = HalfVector2.PackHelper(vector.X, vector.Y);
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00036B88 File Offset: 0x00034D88
		public Vector2 ToVector2()
		{
			Vector2 result;
			result.X = HalfTypeHelper.Convert((ushort)this.packedValue);
			result.Y = HalfTypeHelper.Convert((ushort)(this.packedValue >> 16));
			return result;
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x00036BBF File Offset: 0x00034DBF
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = HalfVector2.PackHelper(vector.X, vector.Y);
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x00036BD8 File Offset: 0x00034DD8
		Vector4 IPackedVector.ToVector4()
		{
			return new Vector4(this.ToVector2(), 0f, 1f);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x00036BEF File Offset: 0x00034DEF
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x00036C01 File Offset: 0x00034E01
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x00036C0E File Offset: 0x00034E0E
		public override bool Equals(object obj)
		{
			return obj is HalfVector2 && this.Equals((HalfVector2)obj);
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x00036C26 File Offset: 0x00034E26
		public bool Equals(HalfVector2 other)
		{
			return this.packedValue.Equals(other.packedValue);
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x00036C39 File Offset: 0x00034E39
		public static bool operator ==(HalfVector2 a, HalfVector2 b)
		{
			return a.Equals(b);
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00036C43 File Offset: 0x00034E43
		public static bool operator !=(HalfVector2 a, HalfVector2 b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x00036C50 File Offset: 0x00034E50
		private static uint PackHelper(float vectorX, float vectorY)
		{
			return (uint)((int)HalfTypeHelper.Convert(vectorX) | (int)HalfTypeHelper.Convert(vectorY) << 16);
		}

		// Token: 0x04000A91 RID: 2705
		private uint packedValue;
	}
}
