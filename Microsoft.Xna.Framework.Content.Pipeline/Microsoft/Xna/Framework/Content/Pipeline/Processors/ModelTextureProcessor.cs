using System;
using System.ComponentModel;
using System.Globalization;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000103 RID: 259
	[ContentProcessor]
	[DesignTimeVisible(false)]
	public class ModelTextureProcessor : TextureProcessor
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00021A68 File Offset: 0x00020E68
		[Browsable(false)]
		public override bool ColorKeyEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00021A78 File Offset: 0x00020E78
		[Browsable(false)]
		public override Color ColorKeyColor
		{
			get
			{
				return Color.Magenta;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00021A8C File Offset: 0x00020E8C
		[Browsable(false)]
		public override TextureProcessorOutputFormat TextureFormat
		{
			get
			{
				return TextureProcessorOutputFormat.DxtCompressed;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00021A9C File Offset: 0x00020E9C
		[Browsable(false)]
		public override bool GenerateMipmaps
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x00021AAC File Offset: 0x00020EAC
		[Browsable(false)]
		public override bool ResizeToPowerOfTwo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00021ABC File Offset: 0x00020EBC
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
			context.Logger.LogWarning(null, input.Identity, string.Format(CultureInfo.CurrentCulture, Resources.TextureProcessorObsolete, new object[]
			{
				base.GetType().Name
			}), new object[0]);
			return base.Process(input, context);
		}
	}
}
