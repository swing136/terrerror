using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008C5 RID: 2245
	public interface IHorizonRenderer
	{
		// Token: 0x06004582 RID: 17794
		void DrawHorizon();

		// Token: 0x06004583 RID: 17795
		void ModifyHorizonLight(ref Color color);

		// Token: 0x06004584 RID: 17796
		void DrawSun(Vector2 sunPosition);

		// Token: 0x06004585 RID: 17797
		void CloudsStart();

		// Token: 0x06004586 RID: 17798
		void DrawCloud(float globalCloudAlpha, Cloud theCloud, int cloudPass, float cY);

		// Token: 0x06004587 RID: 17799
		void CloudsEnd();

		// Token: 0x06004588 RID: 17800
		void DrawSurfaceLayer(int layerIndex);

		// Token: 0x06004589 RID: 17801
		void DrawLensFlare();
	}
}
