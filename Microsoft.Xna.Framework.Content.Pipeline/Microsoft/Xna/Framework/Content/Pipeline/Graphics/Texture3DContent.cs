using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000E6 RID: 230
	public class Texture3DContent : TextureContent
	{
		// Token: 0x0600056B RID: 1387 RVA: 0x0001C2F8 File Offset: 0x0001B6F8
		public Texture3DContent() : base(new MipmapChainCollection(0, false))
		{
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0001C314 File Offset: 0x0001B714
		[ContentSerializer(ElementName = "Faces", CollectionItemName = "Face", AllowNull = false)]
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
		private MipmapChainCollection FacesSerializationHelper
		{
			get
			{
				return base.Faces;
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001C328 File Offset: 0x0001B728
		public override void Validate(GraphicsProfile? targetProfile)
		{
			base.Validate(false, false);
			int num = base.Faces[0][0].Width;
			int num2 = base.Faces[0][0].Height;
			int i = base.Faces.Count;
			int count = base.Faces[0].Count;
			if (targetProfile != null)
			{
				ProfileCapabilities instance = ProfileCapabilities.GetInstance(targetProfile.Value);
				if (instance.MaxVolumeExtent == 0)
				{
					instance.ThrowNotSupportedException(Resources.ProfileFeatureNotSupported, typeof(Texture3D).Name);
				}
				SurfaceFormat surfaceFormat;
				if (base.Faces[0][0].TryGetFormat(out surfaceFormat) && !instance.ValidVolumeFormats.Contains(surfaceFormat))
				{
					instance.ThrowNotSupportedException(Resources.ProfileFormatNotSupported, typeof(Texture3D).Name, surfaceFormat);
				}
				if (num > instance.MaxVolumeExtent || num2 > instance.MaxVolumeExtent || i > instance.MaxVolumeExtent)
				{
					instance.ThrowNotSupportedException(Resources.ProfileTooBig, typeof(Texture3D).Name, instance.MaxVolumeExtent, Texture3DContent.FormatTextureSize(num, num2, i));
				}
				int num3 = Math.Max(Math.Max(num, num2), i);
				int num4 = Math.Min(Math.Min(num, num2), i);
				int num5 = (num3 + num4 - 1) / num4;
				if (num5 > instance.MaxTextureAspectRatio)
				{
					instance.ThrowNotSupportedException(Resources.ProfileAspectRatio, typeof(Texture3D).Name, instance.MaxTextureAspectRatio, Texture3DContent.FormatTextureSize(num, num2, i));
				}
				if (!instance.NonPow2Volume && (!TextureContent.IsPowerOfTwo(num) || !TextureContent.IsPowerOfTwo(num2) || !TextureContent.IsPowerOfTwo(i)))
				{
					instance.ThrowNotSupportedException(Resources.ProfileNotPowerOfTwo, typeof(Texture3D).Name, Texture3DContent.FormatTextureSize(num, num2, i));
				}
				if (count > 1 && count < Texture3DContent.GetMipCount(num, num2, i))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ValidateTexturePartialMipChain, new object[]
					{
						Texture3DContent.FormatTextureSize(num, num2, i),
						count
					}), base.Identity);
				}
			}
			int num6 = 0;
			while (i > 0)
			{
				int num7 = i;
				num >>= 1;
				num2 >>= 1;
				i >>= 1;
				num6++;
				if (i == 0)
				{
					while (num > 0 || num2 > 0)
					{
						num6++;
						num >>= 1;
						num2 >>= 1;
					}
				}
				if (num6 > count)
				{
					num6 = count;
				}
				for (int j = i; j < num7; j++)
				{
					if (base.Faces[j].Count != num6)
					{
						throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ValidateVolumeWrongMipCount, new object[]
						{
							j,
							base.Faces[j].Count,
							num6
						}), base.Identity);
					}
				}
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001C610 File Offset: 0x0001BA10
		private static int GetMipCount(int width, int height, int depth)
		{
			int num = 0;
			while (width > 0 || height > 0 || depth > 0)
			{
				width >>= 1;
				height >>= 1;
				depth >>= 1;
				num++;
			}
			return num;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001C644 File Offset: 0x0001BA44
		private static string FormatTextureSize(int width, int height, int depth)
		{
			return string.Format(CultureInfo.CurrentCulture, "{0}x{1}x{2}", new object[]
			{
				width,
				height,
				depth
			});
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001C684 File Offset: 0x0001BA84
		public override void GenerateMipmaps(bool overwriteExistingMipmaps)
		{
			foreach (MipmapChain mipmapChain in base.Faces)
			{
				if (overwriteExistingMipmaps)
				{
					while (mipmapChain.Count > 1)
					{
						mipmapChain.RemoveAt(mipmapChain.Count - 1);
					}
				}
				else if (mipmapChain.Count > 1)
				{
					return;
				}
			}
			base.Validate(false, false);
			BitmapContent bitmapContent = base.Faces[0][0];
			int num = bitmapContent.Width;
			int num2 = bitmapContent.Height;
			int num3 = base.Faces.Count;
			int num4 = 0;
			while (num > 1 || num2 > 1 || num3 > 1)
			{
				int num5 = num3;
				num = Math.Max(num >> 1, 1);
				num2 = Math.Max(num2 >> 1, 1);
				num3 = Math.Max(num3 >> 1, 1);
				PixelBitmapContent<Vector4>[] array = new PixelBitmapContent<Vector4>[num5];
				for (int i = 0; i < num5; i++)
				{
					BitmapContent bitmapContent2 = TextureContent.ConvertBitmap(base.Faces[i][num4], typeof(PixelBitmapContent<Vector4>), num, num2);
					array[i] = (PixelBitmapContent<Vector4>)bitmapContent2;
				}
				int from = 0;
				for (int j = 0; j < num3; j++)
				{
					int num6 = (j + 1) * num5 / num3;
					base.Faces[j].Add(Texture3DContent.FilterVolumeMips(array, from, num6));
					from = num6;
				}
				num4++;
			}
			base.ConvertBitmapType(bitmapContent.GetType());
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001C81C File Offset: 0x0001BC1C
		private static BitmapContent FilterVolumeMips(PixelBitmapContent<Vector4>[] mips, int from, int to)
		{
			PixelBitmapContent<Vector4> pixelBitmapContent = mips[from];
			int num = to - from;
			if (num > 1)
			{
				for (int i = from + 1; i < to; i++)
				{
					PixelBitmapContent<Vector4> pixelBitmapContent2 = mips[i];
					for (int j = 0; j < pixelBitmapContent.Height; j++)
					{
						Vector4[] row = pixelBitmapContent2.GetRow(j);
						Vector4[] row2 = pixelBitmapContent.GetRow(j);
						for (int k = 0; k < pixelBitmapContent.Width; k++)
						{
							row2[k] += row[k];
						}
					}
				}
				for (int l = 0; l < pixelBitmapContent.Height; l++)
				{
					Vector4[] row3 = pixelBitmapContent.GetRow(l);
					for (int m = 0; m < pixelBitmapContent.Width; m++)
					{
						row3[m] /= (float)num;
					}
				}
			}
			return pixelBitmapContent;
		}
	}
}
