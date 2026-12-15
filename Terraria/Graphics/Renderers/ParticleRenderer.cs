using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004AB RID: 1195
	public class ParticleRenderer
	{
		// Token: 0x06002D7E RID: 11646 RVA: 0x005A8F08 File Offset: 0x005A7108
		public ParticleRenderer()
		{
			this.Settings = default(ParticleRendererSettings);
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x005A8F35 File Offset: 0x005A7135
		public void Add(IParticle particle)
		{
			this.Particles.Add(particle);
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x005A8F44 File Offset: 0x005A7144
		public void Clear()
		{
			for (int i = 0; i < this.Particles.Count; i++)
			{
				IPooledParticle pooledParticle = this.Particles[i] as IPooledParticle;
				if (pooledParticle != null)
				{
					pooledParticle.RestInPool();
				}
			}
			this.Particles.Clear();
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x005A8F90 File Offset: 0x005A7190
		public void Update()
		{
			for (int i = 0; i < this.Particles.Count; i++)
			{
				if (this.Particles[i].ShouldBeRemovedFromRenderer)
				{
					IPooledParticle pooledParticle = this.Particles[i] as IPooledParticle;
					if (pooledParticle != null)
					{
						pooledParticle.RestInPool();
					}
					this.Particles.RemoveAt(i);
					i--;
				}
				else
				{
					this.Particles[i].Update(ref this.Settings);
				}
			}
		}

		// Token: 0x06002D82 RID: 11650 RVA: 0x005A900C File Offset: 0x005A720C
		public void Draw(SpriteBatch spriteBatch)
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			for (int i = 0; i < this.Particles.Count; i++)
			{
				if (!this.Particles[i].ShouldBeRemovedFromRenderer)
				{
					this.Particles[i].Draw(ref this.Settings, spriteBatch);
				}
			}
			TimeLogger.Particles.AddTime(fromTimestamp);
		}

		// Token: 0x04005E29 RID: 24105
		public ParticleRendererSettings Settings;

		// Token: 0x04005E2A RID: 24106
		public List<IParticle> Particles = new List<IParticle>();
	}
}
