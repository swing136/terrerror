using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.UI
{
	// Token: 0x020001E4 RID: 484
	public interface IInGameNotification
	{
		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06001C55 RID: 7253
		object CreationObject { get; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06001C56 RID: 7254
		bool ShouldBeRemoved { get; }

		// Token: 0x06001C57 RID: 7255
		void Update();

		// Token: 0x06001C58 RID: 7256
		void DrawInGame(SpriteBatch spriteBatch, Vector2 bottomAnchorPosition);

		// Token: 0x06001C59 RID: 7257
		void PushAnchor(ref Vector2 positionAnchorBottom);

		// Token: 0x06001C5A RID: 7258
		void DrawInNotificationsArea(SpriteBatch spriteBatch, Rectangle area, ref int gamepadPointLocalIndexTouse);
	}
}
