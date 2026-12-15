using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics
{
	// Token: 0x02000449 RID: 1097
	public struct GemStaffShotDrawer
	{
		// Token: 0x06002A16 RID: 10774 RVA: 0x00589A68 File Offset: 0x00587C68
		public void Draw(Projectile proj, string gameShaderName, Color trailColor1, Color trailColor2, Color trailColor3, float intensity = 2f)
		{
			MiscShaderData miscShaderData = GameShaders.Misc[gameShaderName];
			this._trailColor1 = trailColor1;
			this._trailColor2 = trailColor2;
			this._trailColor3 = trailColor3;
			miscShaderData.UseSaturation(-2.8f);
			miscShaderData.UseOpacity(intensity);
			miscShaderData.Apply(null);
			GemStaffShotDrawer._vertexStrip.PrepareStripWithProceduralPadding(proj.oldPos, proj.oldRot, new VertexStrip.StripColorFunction(this.StripColors), new VertexStrip.StripHalfWidthFunction(this.StripWidth), -Main.screenPosition + proj.Size / 2f, false, true);
			GemStaffShotDrawer._vertexStrip.DrawTrail();
			Main.pixelShader.CurrentTechnique.Passes[0].Apply();
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x00589B44 File Offset: 0x00587D44
		private Color StripColors(float progressOnStrip)
		{
			Color value = Color.Lerp(this._trailColor1, this._trailColor2, progressOnStrip);
			return Color.Lerp(this._trailColor3, value, Utils.GetLerpValue(-0.2f, 0.5f, progressOnStrip, true)) * (1f - Utils.GetLerpValue(0f, 0.98f, progressOnStrip, false));
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x005892B3 File Offset: 0x005874B3
		private float StripWidth(float progressOnStrip)
		{
			return 16f;
		}

		// Token: 0x04005B3F RID: 23359
		private static VertexStrip _vertexStrip = new VertexStrip();

		// Token: 0x04005B40 RID: 23360
		private Color _trailColor1;

		// Token: 0x04005B41 RID: 23361
		private Color _trailColor2;

		// Token: 0x04005B42 RID: 23362
		private Color _trailColor3;
	}
}
