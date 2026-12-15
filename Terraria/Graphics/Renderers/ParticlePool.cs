using System;
using System.Collections.Generic;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004AC RID: 1196
	public class ParticlePool<T> where T : IPooledParticle
	{
		// Token: 0x06002D83 RID: 11651 RVA: 0x005A906C File Offset: 0x005A726C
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

		// Token: 0x06002D84 RID: 11652 RVA: 0x005A90A8 File Offset: 0x005A72A8
		public ParticlePool(int initialPoolSize, ParticlePool<T>.ParticleInstantiator instantiator)
		{
			this._particles = new List<T>(initialPoolSize);
			this._instantiator = instantiator;
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x005A90C4 File Offset: 0x005A72C4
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

		// Token: 0x04005E2B RID: 24107
		private ParticlePool<T>.ParticleInstantiator _instantiator;

		// Token: 0x04005E2C RID: 24108
		private List<T> _particles;

		// Token: 0x020004AD RID: 1197
		// (Invoke) Token: 0x06002D87 RID: 11655
		public delegate T ParticleInstantiator();
	}
}
