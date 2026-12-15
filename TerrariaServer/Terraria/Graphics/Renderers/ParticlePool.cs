using System;
using System.Collections.Generic;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x02000499 RID: 1177
	public class ParticlePool<T> where T : IPooledParticle
	{
		// Token: 0x06002C09 RID: 11273 RVA: 0x0059C578 File Offset: 0x0059A778
		public int CountParticlesInUse()
		{
			int num = 0;
			for (int i = 0; i < num; i++)
			{
				T t = this._particles[i];
				if (!t.IsRestingInPool)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x0059C5B4 File Offset: 0x0059A7B4
		public ParticlePool(int initialPoolSize, ParticlePool<T>.ParticleInstantiator instantiator)
		{
			this._particles = new List<T>(initialPoolSize);
			this._instantiator = instantiator;
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x0059C5D0 File Offset: 0x0059A7D0
		public T RequestParticle()
		{
			if (Main.NoPooling)
			{
				this._particles.RemoveAll((T p) => p.IsRestingInPool);
			}
			int count = this._particles.Count;
			for (int i = 0; i < count; i++)
			{
				T t = this._particles[i];
				if (t.IsRestingInPool)
				{
					t = this._particles[i];
					t.FetchFromPool();
					return this._particles[i];
				}
			}
			T t2 = this._instantiator();
			this._particles.Add(t2);
			t2.FetchFromPool();
			return t2;
		}

		// Token: 0x04005D26 RID: 23846
		private ParticlePool<T>.ParticleInstantiator _instantiator;

		// Token: 0x04005D27 RID: 23847
		private List<T> _particles;

		// Token: 0x0200049A RID: 1178
		// (Invoke) Token: 0x06002C0D RID: 11277
		public delegate T ParticleInstantiator();
	}
}
