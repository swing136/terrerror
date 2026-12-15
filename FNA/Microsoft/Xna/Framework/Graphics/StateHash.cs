using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000AB RID: 171
	internal struct StateHash : IEquatable<StateHash>
	{
		// Token: 0x060013FD RID: 5117 RVA: 0x0002ECB4 File Offset: 0x0002CEB4
		public StateHash(ulong a, ulong b)
		{
			this.a = a;
			this.b = b;
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x0002ECC4 File Offset: 0x0002CEC4
		public override string ToString()
		{
			return Convert.ToString((long)this.a, 2).PadLeft(64, '0') + "|" + Convert.ToString((long)this.b, 2).PadLeft(64, '0');
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x0002ECFA File Offset: 0x0002CEFA
		public bool Equals(StateHash hash)
		{
			return this.a == hash.a && this.b == hash.b;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0002ED1C File Offset: 0x0002CF1C
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != base.GetType())
			{
				return false;
			}
			StateHash stateHash = (StateHash)obj;
			return this.a == stateHash.a && this.b == stateHash.b;
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x0002ED70 File Offset: 0x0002CF70
		public override int GetHashCode()
		{
			int num = (int)(this.a ^ this.a >> 32);
			int num2 = (int)(this.b ^ this.b >> 32);
			return num + num2;
		}

		// Token: 0x0400091B RID: 2331
		private readonly ulong a;

		// Token: 0x0400091C RID: 2332
		private readonly ulong b;
	}
}
