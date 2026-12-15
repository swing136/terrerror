using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics
{
	// Token: 0x0200045D RID: 1117
	public struct GemStaffShotDrawer
	{
		// Token: 0x06002B97 RID: 11159 RVA: 0x00596758 File Offset: 0x00594958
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

		// Token: 0x06002B98 RID: 11160 RVA: 0x00596834 File Offset: 0x00594A34
		private Color StripColors(float progressOnStrip)
		{
			Color value = Color.Lerp(this._trailColor1, this._trailColor2, progressOnStrip);
			return Color.Lerp(this._trailColor3, value, Utils.GetLerpValue(-0.2f, 0.5f, progressOnStrip, true)) * (1f - Utils.GetLerpValue(0f, 0.98f, progressOnStrip, false));
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x00595FA3 File Offset: 0x005941A3
		private float StripWidth(float progressOnStrip)
		{
			return 16f;
		}

		// Token: 0x04005C46 RID: 23622
		private static VertexStrip _vertexStrip = new VertexStrip();

		// Token: 0x04005C47 RID: 23623
		private Color _trailColor1;

		// Token: 0x04005C48 RID: 23624
		private Color _trailColor2;

		// Token: 0x04005C49 RID: 23625
		private Color _trailColor3;
	}
}
