using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics
{
	// Token: 0x02000456 RID: 1110
	public struct EmpressBladeDrawer
	{
		// Token: 0x06002B7E RID: 11134 RVA: 0x00595BD4 File Offset: 0x00593DD4
		public void Draw(Projectile proj)
		{
			float num = proj.ai[1];
			MiscShaderData miscShaderData = GameShaders.Misc["EmpressBlade"];
			int num2 = 1;
			int num3 = 0;
			int num4 = 0;
			float w = 0.6f;
			miscShaderData.UseShaderSpecificData(new Vector4((float)num2, (float)num3, (float)num4, w));
			miscShaderData.Apply(null);
			EmpressBladeDrawer._vertexStrip.PrepareStrip(proj.oldPos, proj.oldRot, new VertexStrip.StripColorFunction(this.StripColors), new VertexStrip.StripHalfWidthFunction(this.StripWidth), -Main.screenPosition + proj.Size / 2f, new int?(proj.oldPos.Length), true);
			EmpressBladeDrawer._vertexStrip.DrawTrail();
			Main.pixelShader.CurrentTechnique.Passes[0].Apply();
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x00595CBC File Offset: 0x00593EBC
		private Color StripColors(float progressOnStrip)
		{
			Color result = Color.Lerp(this.ColorStart, this.ColorEnd, Utils.GetLerpValue(0f, 0.7f, progressOnStrip, true)) * (1f - Utils.GetLerpValue(0f, 0.98f, progressOnStrip, true));
			result.A /= 2;
			return result;
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x00595D19 File Offset: 0x00593F19
		private float StripWidth(float progressOnStrip)
		{
			return 36f;
		}

		// Token: 0x04005C2A RID: 23594
		public const int TotalIllusions = 1;

		// Token: 0x04005C2B RID: 23595
		public const int FramesPerImportantTrail = 60;

		// Token: 0x04005C2C RID: 23596
		private static VertexStrip _vertexStrip = new VertexStrip();

		// Token: 0x04005C2D RID: 23597
		public Color ColorStart;

		// Token: 0x04005C2E RID: 23598
		public Color ColorEnd;
	}
}
