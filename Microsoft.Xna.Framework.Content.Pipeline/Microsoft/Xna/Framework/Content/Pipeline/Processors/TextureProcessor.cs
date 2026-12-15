using System;
using System.ComponentModel;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000102 RID: 258
	[LocalizedContentProcessor("TextureProcessorDisplayName")]
	public class TextureProcessor : ContentProcessor<TextureContent, TextureContent>
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x00021870 File Offset: 0x00020C70
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x00021884 File Offset: 0x00020C84
		[LocalizedDisplayName("TextureProcessorParameterGenerateMipmaps")]
		[DefaultValue(false)]
		[LocalizedDescription("TextureProcessorParameterGenerateMipmapsDescription")]
		public virtual bool GenerateMipmaps
		{
			get
			{
				return this.generateMipmaps;
			}
			set
			{
				this.generateMipmaps = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00021898 File Offset: 0x00020C98
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x000218AC File Offset: 0x00020CAC
		[LocalizedDescription("TextureProcessorParameterTextureFormatDescription")]
		[DefaultValue(TextureProcessorOutputFormat.Color)]
		[LocalizedDisplayName("TextureProcessorParameterTextureFormat")]
		public virtual TextureProcessorOutputFormat TextureFormat
		{
			get
			{
				return this.textureFormat;
			}
			set
			{
				this.textureFormat = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x000218C0 File Offset: 0x00020CC0
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x000218D4 File Offset: 0x00020CD4
		[LocalizedDisplayName("TextureProcessorParameterColorKeyEnabled")]
		[LocalizedDescription("TextureProcessorParameterColorKeyEnabledDescription")]
		[DefaultValue(true)]
		public virtual bool ColorKeyEnabled
		{
			get
			{
				return this.colorKeyEnabled;
			}
			set
			{
				this.colorKeyEnabled = value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x000218E8 File Offset: 0x00020CE8
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x000218FC File Offset: 0x00020CFC
		[LocalizedDescription("TextureProcessorParameterColorKeyColorDescription")]
		[LocalizedDisplayName("TextureProcessorParameterColorKeyColor")]
		[DefaultValue(typeof(Color), "255, 0, 255, 255")]
		public virtual Color ColorKeyColor
		{
			get
			{
				return this.colorKeyColor;
			}
			set
			{
				this.colorKeyColor = value;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x00021910 File Offset: 0x00020D10
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x00021924 File Offset: 0x00020D24
		[DefaultValue(false)]
		[LocalizedDescription("TextureProcessorParameterResizeToPowerOfTwoDescription")]
		[LocalizedDisplayName("TextureProcessorParameterResizeToPowerOfTwo")]
		public virtual bool ResizeToPowerOfTwo
		{
			get
			{
				return this.resizeToPowerOfTwo;
			}
			set
			{
				this.resizeToPowerOfTwo = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00021938 File Offset: 0x00020D38
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x0002194C File Offset: 0x00020D4C
		[DefaultValue(true)]
		[LocalizedDisplayName("TextureProcessorParameterPremultiplyAlpha")]
		[LocalizedDescription("TextureProcessorParameterPremultiplyAlphaDescription")]
		public virtual bool PremultiplyAlpha
		{
			get
			{
				return this.premultiplyAlpha;
			}
			set
			{
				this.premultiplyAlpha = value;
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00021960 File Offset: 0x00020D60
		public override TextureContent Process(TextureContent input, ContentProcessorContext context)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			bool flag = this.ColorKeyEnabled;
			bool flag2 = this.PremultiplyAlpha;
			Type type = null;
			if (flag || flag2)
			{
				input.Validate(null);
				type = input.Faces[0][0].GetType();
				Type typeFromHandle;
				if (TextureProcessorUtils.IsHighPrecisionFormat(type))
				{
					typeFromHandle = typeof(PixelBitmapContent<Vector4>);
				}
				else
				{
					typeFromHandle = typeof(PixelBitmapContent<Color>);
				}
				input.ConvertBitmapType(typeFromHandle);
			}
			if (flag)
			{
				TextureProcessorUtils.ColorKey(input, this.colorKeyColor);
			}
			if (flag2)
			{
				TextureProcessorUtils.PremultiplyAlpha(input);
			}
			if (this.ResizeToPowerOfTwo)
			{
				TextureProcessorUtils.ResizeToPowerOfTwo(input);
			}
			if (this.GenerateMipmaps)
			{
				input.GenerateMipmaps(false);
			}
			TextureProcessorUtils.ChangeTextureToRequestedFormat(input, type, this.TextureFormat);
			return input;
		}

		// Token: 0x0400031A RID: 794
		private bool generateMipmaps;

		// Token: 0x0400031B RID: 795
		private TextureProcessorOutputFormat textureFormat = TextureProcessorOutputFormat.Color;

		// Token: 0x0400031C RID: 796
		private bool colorKeyEnabled = true;

		// Token: 0x0400031D RID: 797
		private Color colorKeyColor = Color.Magenta;

		// Token: 0x0400031E RID: 798
		private bool resizeToPowerOfTwo;

		// Token: 0x0400031F RID: 799
		private bool premultiplyAlpha = true;
	}
}
