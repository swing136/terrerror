using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics
{
	// Token: 0x02000459 RID: 1113
	public struct FlameLashDrawer
	{
		// Token: 0x06002B8A RID: 11146 RVA: 0x00595FB8 File Offset: 0x005941B8
		public void Draw(Projectile proj)
		{
			this.transitToDark = Utils.GetLerpValue(0f, 6f, proj.localAI[0], true);
			MiscShaderData miscShaderData = GameShaders.Misc["FlameLash"];
			miscShaderData.UseSaturation(-2f);
			miscShaderData.UseOpacity(MathHelper.Lerp(4f, 8f, this.transitToDark));
			miscShaderData.Apply(null);
			FlameLashDrawer._vertexStrip.PrepareStripWithProceduralPadding(proj.oldPos, proj.oldRot, new VertexStrip.StripColorFunction(this.StripColors), new VertexStrip.StripHalfWidthFunction(this.StripWidth), -Main.screenPosition + proj.Size / 2f, false, true);
			FlameLashDrawer._vertexStrip.DrawTrail();
			Main.pixelShader.CurrentTechnique.Passes[0].Apply();
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x005960B0 File Offset: 0x005942B0
		private Color StripColors(float progressOnStrip)
		{
			float lerpValue = Utils.GetLerpValue(0f - 0.1f * this.transitToDark, 0.7f - 0.2f * this.transitToDark, progressOnStrip, true);
			Color result = Color.Lerp(Color.Lerp(Color.White, Color.Orange, this.transitToDark * 0.5f), Color.Red, lerpValue) * (1f - Utils.GetLerpValue(0f, 0.98f, progressOnStrip, false));
			result.A /= 8;
			return result;
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x00596140 File Offset: 0x00594340
		private float StripWidth(float progressOnStrip)
		{
			float num = Utils.GetLerpValue(0f, 0.06f + this.transitToDark * 0.01f, progressOnStrip, true);
			num = 1f - (1f - num) * (1f - num);
			return MathHelper.Lerp(24f + this.transitToDark * 16f, 8f, Utils.GetLerpValue(0f, 1f, progressOnStrip, true)) * num;
		}

		// Token: 0x04005C31 RID: 23601
		private static VertexStrip _vertexStrip = new VertexStrip();

		// Token: 0x04005C32 RID: 23602
		private float transitToDark;
	}
}
