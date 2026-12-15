using System;

namespace ReLogic.Utilities
{
	// Token: 0x02000014 RID: 20
	public struct SlotId
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000069 RID: 105 RVA: 0x0000330C File Offset: 0x0000150C
		public bool IsValid
		{
			get
			{
				return (this.Value & 65535U) != 65535U;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003324 File Offset: 0x00001524
		internal bool IsActive
		{
			get
			{
				return (this.Value & 2147483648U) != 0U && this.IsValid;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600006B RID: 107 RVA: 0x0000333C File Offset: 0x0000153C
		internal uint Index
		{
			get
			{
				return this.Value & 65535U;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600006C RID: 108 RVA: 0x0000334A File Offset: 0x0000154A
		internal uint Key
		{
			get
			{
				return this.Value & 2147418112U;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003358 File Offset: 0x00001558
		internal SlotId ToInactive(uint freeHead)
		{
			return new SlotId(this.Key | freeHead);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003368 File Offset: 0x00001568
		internal SlotId ToActive(uint index)
		{
			uint num = 2147418112U & this.Key + 65536U;
			return new SlotId(2147483648U | num | index);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003396 File Offset: 0x00001596
		public SlotId(uint value)
		{
			this.Value = value;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000033A0 File Offset: 0x000015A0
		public override bool Equals(object obj)
		{
			return obj is SlotId && ((SlotId)obj).Value == this.Value;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000033D0 File Offset: 0x000015D0
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000033EB File Offset: 0x000015EB
		public static bool operator ==(SlotId lhs, SlotId rhs)
		{
			return lhs.Value == rhs.Value;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000033FD File Offset: 0x000015FD
		public static bool operator !=(SlotId lhs, SlotId rhs)
		{
			return lhs.Value != rhs.Value;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003412 File Offset: 0x00001612
		public float ToFloat()
		{
			return ReinterpretCast.UIntAsFloat(this.Value);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000341F File Offset: 0x0000161F
		public static SlotId FromFloat(float value)
		{
			return new SlotId(ReinterpretCast.FloatAsUInt(value));
		}

		// Token: 0x0400003B RID: 59
		private const uint KEY_INC = 65536U;

		// Token: 0x0400003C RID: 60
		private const uint INDEX_MASK = 65535U;

		// Token: 0x0400003D RID: 61
		private const uint ACTIVE_MASK = 2147483648U;

		// Token: 0x0400003E RID: 62
		private const uint KEY_MASK = 2147418112U;

		// Token: 0x0400003F RID: 63
		public static readonly SlotId Invalid = new SlotId(65535U);

		// Token: 0x04000040 RID: 64
		public readonly uint Value;
	}
}
