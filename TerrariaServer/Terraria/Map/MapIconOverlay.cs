using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Map
{
	// Token: 0x02000376 RID: 886
	public class MapIconOverlay
	{
		// Token: 0x06002747 RID: 10055 RVA: 0x0054294B File Offset: 0x00540B4B
		public MapIconOverlay AddLayer(IMapLayer layer)
		{
			this._layers.Add(layer);
			return this;
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x0054295C File Offset: 0x00540B5C
		public void Draw(Vector2 mapPosition, Vector2 mapOffset, Rectangle? clippingRect, float mapScale, float drawScale, int alpha, ref string text)
		{
			MapOverlayDrawContext mapOverlayDrawContext = new MapOverlayDrawContext(mapPosition, mapOffset, clippingRect, mapScale, drawScale, (float)alpha / 255f);
			foreach (IMapLayer mapLayer in this._layers)
			{
				mapLayer.Draw(ref mapOverlayDrawContext, ref text);
			}
		}

		// Token: 0x04001F37 RID: 7991
		private readonly List<IMapLayer> _layers = new List<IMapLayer>();
	}
}
