using System;

namespace Microsoft.Xna.Framework.Graphics.PackedVector
{
	// Token: 0x020000ED RID: 237
	public struct NormalizedByte2 : IPackedVector<ushort>, IPackedVector, IEquatable<NormalizedByte2>
	{
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x00036D9A File Offset: 0x00034F9A
		// (set) Token: 0x0600163A RID: 5690 RVA: 0x00036DA2 File Offset: 0x00034FA2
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

		// Token: 0x0600163B RID: 5691 RVA: 0x00036DAB File Offset: 0x00034FAB
		public NormalizedByte2(Vector2 vector)
		{
			this.packedValue = NormalizedByte2.Pack(vector.X, vector.Y);
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x00036DC4 File Offset: 0x00034FC4
		public NormalizedByte2(float x, float y)
		{
			this.packedValue = NormalizedByte2.Pack(x, y);
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x00036DD3 File Offset: 0x00034FD3
		public Vector2 ToVector2()
		{
			return new Vector2((float)((sbyte)(this.packedValue & 255)) / 127f, (float)((sbyte)(this.packedValue >> 8 & 255)) / 127f);
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x00036E04 File Offset: 0x00035004
		void IPackedVector.PackFromVector4(Vector4 vector)
		{
			this.packedValue = NormalizedByte2.Pack(vector.X, vector.Y);
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00036E1D File Offset: 0x0003501D
		Vector4 IPackedVector.ToVector4()
		{
			return new Vector4(this.ToVector2(), 0f, 1f);
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x00036E34 File Offset: 0x00035034
		public static bool operator !=(NormalizedByte2 a, NormalizedByte2 b)
		{
			return a.packedValue != b.packedValue;
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x00036E47 File Offset: 0x00035047
		public static bool operator ==(NormalizedByte2 a, NormalizedByte2 b)
		{
			return a.packedValue == b.packedValue;
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x00036E57 File Offset: 0x00035057
		public override bool Equals(object obj)
		{
			return obj is NormalizedByte2 && this.Equals((NormalizedByte2)obj);
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x00036E6F File Offset: 0x0003506F
		public bool Equals(NormalizedByte2 other)
		{
			return this.packedValue == other.packedValue;
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x00036E7F File Offset: 0x0003507F
		public override int GetHashCode()
		{
			return this.packedValue.GetHashCode();
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x00036E8C File Offset: 0x0003508C
		public override string ToString()
		{
			return this.packedValue.ToString("X");
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x00036EA0 File Offset: 0x000350A0
		private static ushort Pack(float x, float y)
		{
			int num = (int)((ushort)Math.Round((double)(MathHelper.Clamp(x, -1f, 1f) * 127f)) & 255);
			int num2 = (int)((ushort)Math.Round((double)(MathHelper.Clamp(y, -1f, 1f) * 127f))) << 8 & 65280;
			return (ushort)(num | num2);
		}

		// Token: 0x04000A93 RID: 2707
		private ushort packedValue;
	}
}
