using System;
using System.IO;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200008F RID: 143
	internal class Resources
	{
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x00029828 File Offset: 0x00027A28
		public static byte[] AlphaTestEffect
		{
			get
			{
				if (Resources.alphaTestEffect == null)
				{
					Resources.alphaTestEffect = Resources.GetResource("AlphaTestEffect");
				}
				return Resources.alphaTestEffect;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060011DA RID: 4570 RVA: 0x00029845 File Offset: 0x00027A45
		public static byte[] BasicEffect
		{
			get
			{
				if (Resources.basicEffect == null)
				{
					Resources.basicEffect = Resources.GetResource("BasicEffect");
				}
				return Resources.basicEffect;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x00029862 File Offset: 0x00027A62
		public static byte[] DualTextureEffect
		{
			get
			{
				if (Resources.dualTextureEffect == null)
				{
					Resources.dualTextureEffect = Resources.GetResource("DualTextureEffect");
				}
				return Resources.dualTextureEffect;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x0002987F File Offset: 0x00027A7F
		public static byte[] EnvironmentMapEffect
		{
			get
			{
				if (Resources.environmentMapEffect == null)
				{
					Resources.environmentMapEffect = Resources.GetResource("EnvironmentMapEffect");
				}
				return Resources.environmentMapEffect;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x0002989C File Offset: 0x00027A9C
		public static byte[] SkinnedEffect
		{
			get
			{
				if (Resources.skinnedEffect == null)
				{
					Resources.skinnedEffect = Resources.GetResource("SkinnedEffect");
				}
				return Resources.skinnedEffect;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060011DE RID: 4574 RVA: 0x000298B9 File Offset: 0x00027AB9
		public static byte[] SpriteEffect
		{
			get
			{
				if (Resources.spriteEffect == null)
				{
					Resources.spriteEffect = Resources.GetResource("SpriteEffect");
				}
				return Resources.spriteEffect;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x000298D6 File Offset: 0x00027AD6
		public static byte[] YUVToRGBAEffect
		{
			get
			{
				if (Resources.yuvToRGBAEffect == null)
				{
					Resources.yuvToRGBAEffect = Resources.GetResource("YUVToRGBAEffect");
				}
				return Resources.yuvToRGBAEffect;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060011E0 RID: 4576 RVA: 0x000298F3 File Offset: 0x00027AF3
		public static byte[] YUVToRGBAEffectR
		{
			get
			{
				if (Resources.yuvToRGBAEffectR == null)
				{
					Resources.yuvToRGBAEffectR = Resources.GetResource("YUVToRGBAEffectR");
				}
				return Resources.yuvToRGBAEffectR;
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x00029910 File Offset: 0x00027B10
		private static byte[] GetResource(string name)
		{
			Stream manifestResourceStream = typeof(Resources).Assembly.GetManifestResourceStream("Microsoft.Xna.Framework.Graphics.Effect.Resources." + name + ".fxb");
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				manifestResourceStream.CopyTo(memoryStream);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x04000818 RID: 2072
		private static byte[] alphaTestEffect;

		// Token: 0x04000819 RID: 2073
		private static byte[] basicEffect;

		// Token: 0x0400081A RID: 2074
		private static byte[] dualTextureEffect;

		// Token: 0x0400081B RID: 2075
		private static byte[] environmentMapEffect;

		// Token: 0x0400081C RID: 2076
		private static byte[] skinnedEffect;

		// Token: 0x0400081D RID: 2077
		private static byte[] spriteEffect;

		// Token: 0x0400081E RID: 2078
		private static byte[] yuvToRGBAEffect;

		// Token: 0x0400081F RID: 2079
		private static byte[] yuvToRGBAEffectR;
	}
}
