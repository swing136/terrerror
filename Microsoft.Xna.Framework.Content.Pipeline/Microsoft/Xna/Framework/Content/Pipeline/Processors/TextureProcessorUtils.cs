using System;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x0200010A RID: 266
	internal static class TextureProcessorUtils
	{
		// Token: 0x06000660 RID: 1632 RVA: 0x00021F10 File Offset: 0x00021310
		public static void ColorKey(TextureContent texture, Color colorKey)
		{
			foreach (MipmapChain mipmapChain in texture.Faces)
			{
				foreach (BitmapContent bitmapContent in mipmapChain)
				{
					PixelBitmapContent<Color> pixelBitmapContent;
					if ((pixelBitmapContent = (bitmapContent as PixelBitmapContent<Color>)) != null)
					{
						pixelBitmapContent.ReplaceColor(colorKey, Color.Transparent);
					}
					else
					{
						PixelBitmapContent<Vector4> pixelBitmapContent2;
						if ((pixelBitmapContent2 = (bitmapContent as PixelBitmapContent<Vector4>)) == null)
						{
							throw new NotSupportedException();
						}
						pixelBitmapContent2.ReplaceColor(colorKey.ToVector4(), Vector4.Zero);
					}
				}
			}
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00021FE0 File Offset: 0x000213E0
		public static void PremultiplyAlpha(TextureContent texture)
		{
			foreach (MipmapChain mipmapChain in texture.Faces)
			{
				foreach (BitmapContent bitmapContent in mipmapChain)
				{
					PixelBitmapContent<Color> pixelBitmapContent;
					if ((pixelBitmapContent = (bitmapContent as PixelBitmapContent<Color>)) != null)
					{
						for (int i = 0; i < pixelBitmapContent.Height; i++)
						{
							Color[] row = pixelBitmapContent.GetRow(i);
							for (int j = 0; j < row.Length; j++)
							{
								Color color = row[j];
								if (color.A < 255)
								{
									row[j] = Color.FromNonPremultiplied((int)color.R, (int)color.G, (int)color.B, (int)color.A);
								}
							}
						}
					}
					else
					{
						PixelBitmapContent<Vector4> pixelBitmapContent2;
						if ((pixelBitmapContent2 = (bitmapContent as PixelBitmapContent<Vector4>)) == null)
						{
							throw new NotSupportedException();
						}
						for (int k = 0; k < pixelBitmapContent2.Height; k++)
						{
							Vector4[] row2 = pixelBitmapContent2.GetRow(k);
							for (int l = 0; l < row2.Length; l++)
							{
								Vector4 vector = row2[l];
								if (vector.W < 1f)
								{
									vector.X *= vector.W;
									vector.Y *= vector.W;
									vector.Z *= vector.W;
									row2[l] = vector;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x000221C4 File Offset: 0x000215C4
		public static void ResizeToPowerOfTwo(TextureContent texture)
		{
			foreach (MipmapChain mipmapChain in texture.Faces)
			{
				for (int i = 0; i < mipmapChain.Count; i++)
				{
					BitmapContent bitmapContent = mipmapChain[i];
					int num = TextureProcessorUtils.RoundUpToPowerOfTwo(bitmapContent.Width);
					int num2 = TextureProcessorUtils.RoundUpToPowerOfTwo(bitmapContent.Height);
					if (num != bitmapContent.Width || num2 != bitmapContent.Height)
					{
						mipmapChain[i] = TextureContent.ConvertBitmap(bitmapContent, bitmapContent.GetType(), num, num2);
					}
				}
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00022274 File Offset: 0x00021674
		private static int RoundUpToPowerOfTwo(int value)
		{
			int i;
			for (i = 1; i < value; i <<= 1)
			{
			}
			return i;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00022290 File Offset: 0x00021690
		internal static void ChangeTextureToRequestedFormat(TextureContent texture, Type originalType, TextureProcessorOutputFormat textureFormat)
		{
			switch (textureFormat)
			{
			case TextureProcessorOutputFormat.NoChange:
				if (originalType != null)
				{
					texture.ConvertBitmapType(originalType);
					return;
				}
				break;
			case TextureProcessorOutputFormat.Color:
				texture.ConvertBitmapType(typeof(PixelBitmapContent<Color>));
				return;
			case TextureProcessorOutputFormat.DxtCompressed:
				TextureProcessorUtils.BestGuessCompress(texture);
				break;
			default:
				return;
			}
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x000222DC File Offset: 0x000216DC
		private static void BestGuessCompress(TextureContent texture)
		{
			texture.ConvertBitmapType(typeof(PixelBitmapContent<Color>));
			if (!(texture is Texture3DContent))
			{
				if (TextureProcessorUtils.HasFractionalAlpha(texture))
				{
					texture.ConvertBitmapType(typeof(Dxt5BitmapContent));
					return;
				}
				texture.ConvertBitmapType(typeof(Dxt1BitmapContent));
			}
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0002232C File Offset: 0x0002172C
		private static bool HasFractionalAlpha(TextureContent texture)
		{
			foreach (MipmapChain mipmapChain in texture.Faces)
			{
				foreach (BitmapContent bitmapContent in mipmapChain)
				{
					PixelBitmapContent<Color> pixelBitmapContent = (PixelBitmapContent<Color>)bitmapContent;
					for (int i = 0; i < pixelBitmapContent.Height; i++)
					{
						foreach (Color color in pixelBitmapContent.GetRow(i))
						{
							byte a = color.A;
							if (a != 255 && a != 0)
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00022424 File Offset: 0x00021824
		public static bool IsHighPrecisionFormat(Type bitmapType)
		{
			return typeof(PixelBitmapContent<float>).IsAssignableFrom(bitmapType) || typeof(PixelBitmapContent<Vector2>).IsAssignableFrom(bitmapType) || typeof(PixelBitmapContent<Vector4>).IsAssignableFrom(bitmapType) || typeof(PixelBitmapContent<HalfSingle>).IsAssignableFrom(bitmapType) || typeof(PixelBitmapContent<HalfVector2>).IsAssignableFrom(bitmapType) || typeof(PixelBitmapContent<HalfVector4>).IsAssignableFrom(bitmapType) || typeof(PixelBitmapContent<NormalizedByte2>).IsAssignableFrom(bitmapType) || typeof(PixelBitmapContent<NormalizedByte4>).IsAssignableFrom(bitmapType) || typeof(PixelBitmapContent<Rgba1010102>).IsAssignableFrom(bitmapType) || typeof(PixelBitmapContent<Rg32>).IsAssignableFrom(bitmapType) || typeof(PixelBitmapContent<Rgba64>).IsAssignableFrom(bitmapType);
		}
	}
}
