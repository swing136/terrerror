using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000B7 RID: 183
	public sealed class SamplerStateCollection
	{
		// Token: 0x170002ED RID: 749
		public SamplerState this[int index]
		{
			get
			{
				return this.samplers[index];
			}
			set
			{
				this.samplers[index] = value;
				this.modifiedSamplers[index] = true;
			}
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x000306A8 File Offset: 0x0002E8A8
		internal SamplerStateCollection(int slots, bool[] modSamplers)
		{
			this.samplers = new SamplerState[slots];
			this.modifiedSamplers = modSamplers;
			for (int i = 0; i < this.samplers.Length; i++)
			{
				this.samplers[i] = SamplerState.LinearWrap;
			}
		}

		// Token: 0x04000990 RID: 2448
		private readonly SamplerState[] samplers;

		// Token: 0x04000991 RID: 2449
		private readonly bool[] modifiedSamplers;
	}
}
