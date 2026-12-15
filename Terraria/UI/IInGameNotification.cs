using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.UI
{
	// Token: 0x0200027C RID: 636
	public interface IInGameNotification
	{
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06002118 RID: 8472
		object CreationObject { get; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06002119 RID: 8473
		bool ShouldBeRemoved { get; }

		// Token: 0x0600211A RID: 8474
		void Update();

		// Token: 0x0600211B RID: 8475
		void DrawInGame(SpriteBatch spriteBatch, Vector2 bottomAnchorPosition);

		// Token: 0x0600211C RID: 8476
		void PushAnchor(ref Vector2 positionAnchorBottom);

		// Token: 0x0600211D RID: 8477
		void DrawInNotificationsArea(SpriteBatch spriteBatch, Rectangle area, ref int gamepadPointLocalIndexTouse);
	}
}
