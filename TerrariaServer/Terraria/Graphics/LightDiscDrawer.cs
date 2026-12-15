using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics
{
	// Token: 0x02000444 RID: 1092
	public struct LightDiscDrawer
	{
		// Token: 0x06002A05 RID: 10757 RVA: 0x005891A4 File Offset: 0x005873A4
		public void Draw(Projectile proj)
		{
			MiscShaderData miscShaderData = GameShaders.Misc["LightDisc"];
			miscShaderData.UseSaturation(-2.8f);
			miscShaderData.UseOpacity(2f);
			miscShaderData.Apply(null);
			LightDiscDrawer._vertexStrip.PrepareStripWithProceduralPadding(proj.oldPos, proj.oldRot, new VertexStrip.StripColorFunction(this.StripColors), new VertexStrip.StripHalfWidthFunction(this.StripWidth), -Main.screenPosition + proj.Size / 2f, false, true);
			LightDiscDrawer._vertexStrip.DrawTrail();
			Main.pixelShader.CurrentTechnique.Passes[0].Apply();
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x00589270 File Offset: 0x00587470
		private Color StripColors(float progressOnStrip)
		{
			float num = 1f - progressOnStrip;
			Color result = new Color(48, 63, 150) * (num * num * num * num) * 0.5f;
			result.A = 0;
			return result;
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x005892B3 File Offset: 0x005874B3
		private float StripWidth(float progressOnStrip)
		{
			return 16f;
		}

		// Token: 0x04005B29 RID: 23337
		private static VertexStrip _vertexStrip = new VertexStrip();
	}
}
