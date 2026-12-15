using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008EF RID: 2287
	public interface IHorizonRenderer
	{
		// Token: 0x0600466E RID: 18030
		void DrawHorizon();

		// Token: 0x0600466F RID: 18031
		void ModifyHorizonLight(ref Color color);

		// Token: 0x06004670 RID: 18032
		void DrawSun(Vector2 sunPosition);

		// Token: 0x06004671 RID: 18033
		void CloudsStart();

		// Token: 0x06004672 RID: 18034
		void DrawCloud(float globalCloudAlpha, Cloud theCloud, int cloudPass, float cY);

		// Token: 0x06004673 RID: 18035
		void CloudsEnd();

		// Token: 0x06004674 RID: 18036
		void DrawSurfaceLayer(int layerIndex);

		// Token: 0x06004675 RID: 18037
		void DrawLensFlare();
	}
}
