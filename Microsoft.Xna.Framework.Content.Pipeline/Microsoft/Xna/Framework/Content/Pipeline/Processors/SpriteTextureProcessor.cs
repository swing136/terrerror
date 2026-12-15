using System;
using System.ComponentModel;
using System.Globalization;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000108 RID: 264
	[DesignTimeVisible(false)]
	[ContentProcessor]
	public class SpriteTextureProcessor : TextureProcessor
	{
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00021E38 File Offset: 0x00021238
		[Browsable(false)]
		public override bool ColorKeyEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00021E48 File Offset: 0x00021248
		[Browsable(false)]
		public override Color ColorKeyColor
		{
			get
			{
				return Color.Magenta;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00021E5C File Offset: 0x0002125C
		[Browsable(false)]
		public override TextureProcessorOutputFormat TextureFormat
		{
			get
			{
				return TextureProcessorOutputFormat.Color;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00021E6C File Offset: 0x0002126C
		[Browsable(false)]
		public override bool GenerateMipmaps
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x00021E7C File Offset: 0x0002127C
		[Browsable(false)]
		public override bool ResizeToPowerOfTwo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00021E8C File Offset: 0x0002128C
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
