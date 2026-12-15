using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Effects
{
	// Token: 0x02000489 RID: 1161
	public abstract class CustomSky : GameEffect
	{
		// Token: 0x06002CCC RID: 11468
		public abstract void Update(GameTime gameTime);

		// Token: 0x06002CCD RID: 11469
		public abstract void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth);

		// Token: 0x06002CCE RID: 11470
		public abstract bool IsActive();

		// Token: 0x06002CCF RID: 11471
		public abstract void Reset();

		// Token: 0x06002CD0 RID: 11472 RVA: 0x0020C069 File Offset: 0x0020A269
		public virtual Color OnTileColor(Color inColor)
		{
			return inColor;
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000484F3 File Offset: 0x000466F3
		public virtual float GetCloudAlpha()
		{
			return 1f;
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x0003AE5D File Offset: 0x0003905D
		public override bool IsVisible()
		{
			return true;
		}
	}
}
