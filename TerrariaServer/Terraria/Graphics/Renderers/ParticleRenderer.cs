using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x02000498 RID: 1176
	public class ParticleRenderer
	{
		// Token: 0x06002C04 RID: 11268 RVA: 0x0059C414 File Offset: 0x0059A614
		public ParticleRenderer()
		{
			this.Settings = default(ParticleRendererSettings);
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x0059C441 File Offset: 0x0059A641
		public void Add(IParticle particle)
		{
			this.Particles.Add(particle);
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x0059C450 File Offset: 0x0059A650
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

		// Token: 0x06002C07 RID: 11271 RVA: 0x0059C49C File Offset: 0x0059A69C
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

		// Token: 0x06002C08 RID: 11272 RVA: 0x0059C518 File Offset: 0x0059A718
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

		// Token: 0x04005D24 RID: 23844
		public ParticleRendererSettings Settings;

		// Token: 0x04005D25 RID: 23845
		public List<IParticle> Particles = new List<IParticle>();
	}
}
