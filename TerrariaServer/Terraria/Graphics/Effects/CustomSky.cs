using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Effects
{
	// Token: 0x02000486 RID: 1158
	public abstract class CustomSky : GameEffect
	{
		// Token: 0x06002BB2 RID: 11186
		public abstract void Update(GameTime gameTime);

		// Token: 0x06002BB3 RID: 11187
		public abstract void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth);

		// Token: 0x06002BB4 RID: 11188
		public abstract bool IsActive();

		// Token: 0x06002BB5 RID: 11189
		public abstract void Reset();

		// Token: 0x06002BB6 RID: 11190 RVA: 0x001F2F6D File Offset: 0x001F116D
		public virtual Color OnTileColor(Color inColor)
		{
			return inColor;
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x0001705F File Offset: 0x0001525F
		public virtual float GetCloudAlpha()
		{
			return 1f;
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x0012871C File Offset: 0x0012691C
		public override bool IsVisible()
		{
			return true;
		}
	}
}
