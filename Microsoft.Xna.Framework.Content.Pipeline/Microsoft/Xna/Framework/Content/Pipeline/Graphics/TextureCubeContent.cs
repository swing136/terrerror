using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000E7 RID: 231
	public class TextureCubeContent : TextureContent
	{
		// Token: 0x06000572 RID: 1394 RVA: 0x0001C8F8 File Offset: 0x0001BCF8
		public TextureCubeContent() : base(new MipmapChainCollection(6, true))
		{
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0001C914 File Offset: 0x0001BD14
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x0001C92C File Offset: 0x0001BD2C
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
		[ContentSerializer(ElementName = "Faces", CollectionItemName = "Face", AllowNull = false)]
		private List<MipmapChain> FacesSerializationHelper
		{
			get
			{
				return new List<MipmapChain>(base.Faces);
			}
			set
			{
				if (value.Count != base.Faces.Count)
				{
					throw new ArgumentOutOfRangeException("value.Count");
				}
				for (int i = 0; i < value.Count; i++)
				{
					base.Faces[i] = value[i];
				}
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001C97C File Offset: 0x0001BD7C
		public override void Validate(GraphicsProfile? targetProfile)
		{
			base.Validate(true, targetProfile != null);
			BitmapContent bitmapContent = base.Faces[0][0];
			if (bitmapContent.Width != bitmapContent.Height)
			{
				throw new InvalidContentException(Resources.ValidateCubemapNotSquare, base.Identity);
			}
			if (targetProfile != null)
			{
				ProfileCapabilities instance = ProfileCapabilities.GetInstance(targetProfile.Value);
				SurfaceFormat surfaceFormat;
				if (bitmapContent.TryGetFormat(out surfaceFormat) && !instance.ValidCubeFormats.Contains(surfaceFormat))
				{
					instance.ThrowNotSupportedException(Resources.ProfileFormatNotSupported, typeof(TextureCube).Name, surfaceFormat);
				}
				int width = bitmapContent.Width;
				if (width > instance.MaxCubeSize)
				{
					instance.ThrowNotSupportedException(Resources.ProfileTooBig, typeof(TextureCube).Name, instance.MaxCubeSize, width);
				}
				if (!instance.NonPow2Cube && !TextureContent.IsPowerOfTwo(width))
				{
					instance.ThrowNotSupportedException(Resources.ProfileNotPowerOfTwo, typeof(TextureCube).Name, width);
				}
			}
		}
	}
}
