using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Map
{
	// Token: 0x02000396 RID: 918
	public class MapIconOverlay
	{
		// Token: 0x06002940 RID: 10560 RVA: 0x0055EE7F File Offset: 0x0055D07F
		public MapIconOverlay AddLayer(IMapLayer layer)
		{
			this._layers.Add(layer);
			return this;
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x0055EE90 File Offset: 0x0055D090
		public void Draw(Vector2 mapPosition, Vector2 mapOffset, Rectangle? clippingRect, float mapScale, float drawScale, int alpha, ref string text)
		{
			MapOverlayDrawContext mapOverlayDrawContext = new MapOverlayDrawContext(mapPosition, mapOffset, clippingRect, mapScale, drawScale, (float)alpha / 255f);
			foreach (IMapLayer mapLayer in this._layers)
			{
				mapLayer.Draw(ref mapOverlayDrawContext, ref text);
			}
		}

		// Token: 0x04002095 RID: 8341
		private readonly List<IMapLayer> _layers = new List<IMapLayer>();
	}
}
