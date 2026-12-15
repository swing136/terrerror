using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics
{
	// Token: 0x02000458 RID: 1112
	public struct LightDiscDrawer
	{
		// Token: 0x06002B86 RID: 11142 RVA: 0x00595E94 File Offset: 0x00594094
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

		// Token: 0x06002B87 RID: 11143 RVA: 0x00595F60 File Offset: 0x00594160
		private Color StripColors(float progressOnStrip)
		{
			float num = 1f - progressOnStrip;
			Color result = new Color(48, 63, 150) * (num * num * num * num) * 0.5f;
			result.A = 0;
			return result;
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x00595FA3 File Offset: 0x005941A3
		private float StripWidth(float progressOnStrip)
		{
			return 16f;
		}

		// Token: 0x04005C30 RID: 23600
		private static VertexStrip _vertexStrip = new VertexStrip();
	}
}
