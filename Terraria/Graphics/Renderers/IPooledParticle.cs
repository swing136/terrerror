using System;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004AF RID: 1199
	public interface IPooledParticle : IParticle
	{
		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06002D8D RID: 11661
		bool IsRestingInPool { get; }

		// Token: 0x06002D8E RID: 11662
		void RestInPool();

		// Token: 0x06002D8F RID: 11663
		void FetchFromPool();
	}
}
