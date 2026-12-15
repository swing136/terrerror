using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000E5 RID: 229
	public class Texture2DContent : TextureContent
	{
		// Token: 0x06000567 RID: 1383 RVA: 0x0001C114 File Offset: 0x0001B514
		public Texture2DContent() : base(new MipmapChainCollection(1, true))
		{
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0001C130 File Offset: 0x0001B530
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x0001C14C File Offset: 0x0001B54C
		[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
		public MipmapChain Mipmaps
		{
			get
			{
				return base.Faces[0];
			}
			set
			{
				base.Faces[0] = value;
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001C168 File Offset: 0x0001B568
		public override void Validate(GraphicsProfile? targetProfile)
		{
			base.Validate(true, targetProfile != null);
			if (targetProfile != null)
			{
				ProfileCapabilities instance = ProfileCapabilities.GetInstance(targetProfile.Value);
				BitmapContent bitmapContent = base.Faces[0][0];
				SurfaceFormat surfaceFormat;
				if (bitmapContent.TryGetFormat(out surfaceFormat) && !instance.ValidTextureFormats.Contains(surfaceFormat))
				{
					instance.ThrowNotSupportedException(Resources.ProfileFormatNotSupported, typeof(Texture2D).Name, surfaceFormat);
				}
				int width = bitmapContent.Width;
				int height = bitmapContent.Height;
				if (width > instance.MaxTextureSize || height > instance.MaxTextureSize)
				{
					instance.ThrowNotSupportedException(Resources.ProfileTooBig, typeof(Texture2D).Name, instance.MaxTextureSize, TextureContent.FormatTextureSize(bitmapContent));
				}
				int num = Math.Max(width, height);
				int num2 = Math.Min(width, height);
				int num3 = (num + num2 - 1) / num2;
				if (num3 > instance.MaxTextureAspectRatio)
				{
					instance.ThrowNotSupportedException(Resources.ProfileAspectRatio, typeof(Texture2D).Name, instance.MaxTextureAspectRatio, TextureContent.FormatTextureSize(bitmapContent));
				}
				if (!instance.NonPow2Unconditional && (!TextureContent.IsPowerOfTwo(width) || !TextureContent.IsPowerOfTwo(height)))
				{
					if (this.Mipmaps.Count > 1)
					{
						instance.ThrowNotSupportedException(Resources.ProfileNotPowerOfTwoMipped, typeof(Texture2D).Name, TextureContent.FormatTextureSize(bitmapContent));
					}
					if (bitmapContent is DxtBitmapContent)
					{
						instance.ThrowNotSupportedException(Resources.ProfileNotPowerOfTwoDXT, typeof(Texture2D).Name, TextureContent.FormatTextureSize(bitmapContent));
					}
				}
			}
		}
	}
}
