using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.Graphics
{
	// Token: 0x02000442 RID: 1090
	public struct EmpressBladeDrawer
	{
		// Token: 0x060029FD RID: 10749 RVA: 0x00588EE4 File Offset: 0x005870E4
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

		// Token: 0x060029FE RID: 10750 RVA: 0x00588FCC File Offset: 0x005871CC
		private Color StripColors(float progressOnStrip)
		{
			Color result = Color.Lerp(this.ColorStart, this.ColorEnd, Utils.GetLerpValue(0f, 0.7f, progressOnStrip, true)) * (1f - Utils.GetLerpValue(0f, 0.98f, progressOnStrip, true));
			result.A /= 2;
			return result;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x00589029 File Offset: 0x00587229
		private float StripWidth(float progressOnStrip)
		{
			return 36f;
		}

		// Token: 0x04005B23 RID: 23331
		public const int TotalIllusions = 1;

		// Token: 0x04005B24 RID: 23332
		public const int FramesPerImportantTrail = 60;

		// Token: 0x04005B25 RID: 23333
		private static VertexStrip _vertexStrip = new VertexStrip();

		// Token: 0x04005B26 RID: 23334
		public Color ColorStart;

		// Token: 0x04005B27 RID: 23335
		public Color ColorEnd;
	}
}
