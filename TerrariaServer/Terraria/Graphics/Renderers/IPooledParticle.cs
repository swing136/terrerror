using System;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x0200049C RID: 1180
	public interface IPooledParticle : IParticle
	{
		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06002C13 RID: 11283
		bool IsRestingInPool { get; }

		// Token: 0x06002C14 RID: 11284
		void RestInPool();

		// Token: 0x06002C15 RID: 11285
		void FetchFromPool();
	}
}
