using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000E4 RID: 228
	public abstract class TextureContent : ContentItem
	{
		// Token: 0x0600055E RID: 1374 RVA: 0x0001BA18 File Offset: 0x0001AE18
		protected TextureContent(MipmapChainCollection faces)
		{
			this.faces = faces;
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0001BA34 File Offset: 0x0001AE34
		[ContentSerializerIgnore]
		public MipmapChainCollection Faces
		{
			get
			{
				return this.faces;
			}
		}

		// Token: 0x06000560 RID: 1376
		public abstract void Validate(GraphicsProfile? targetProfile);

		// Token: 0x06000561 RID: 1377 RVA: 0x0001BA48 File Offset: 0x0001AE48
		internal void Validate(bool facesMustHaveSameMipCount, bool forbidPartialMipChains)
		{
			if (this.faces.Count == 0)
			{
				throw new InvalidContentException(Resources.ValidateTextureNoFaces, base.Identity);
			}
			for (int i = 0; i < this.faces.Count; i++)
			{
				MipmapChain mipmapChain = this.faces[i];
				if (mipmapChain.Count == 0)
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ValidateTextureNoMipmaps, new object[]
					{
						i
					}), base.Identity);
				}
				if (facesMustHaveSameMipCount && mipmapChain.Count != this.faces[0].Count)
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ValidateTextureWrongMipCount, new object[]
					{
						i,
						mipmapChain.Count,
						this.faces[0].Count
					}), base.Identity);
				}
				if (mipmapChain[0] is DxtBitmapContent && ((mipmapChain[0].Width & 3) != 0 || (mipmapChain[0].Height & 3) != 0))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ValidateTextureBadDxtSize, new object[]
					{
						i,
						mipmapChain[0].Width,
						mipmapChain[0].Height
					}), base.Identity);
				}
				int num = this.faces[0][0].Width;
				int num2 = this.faces[0][0].Height;
				for (int j = 0; j < mipmapChain.Count; j++)
				{
					BitmapContent bitmapContent = mipmapChain[j];
					if (bitmapContent.GetType() != this.faces[0][0].GetType())
					{
						throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ValidateTextureWrongType, new object[]
						{
							i,
							j,
							bitmapContent,
							this.faces[0][0]
						}), base.Identity);
					}
					if (facesMustHaveSameMipCount && num == 0 && num2 == 0)
					{
						throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ValidateTextureTooManyMipmaps, new object[]
						{
							i
						}), base.Identity);
					}
					num = Math.Max(num, 1);
					num2 = Math.Max(num2, 1);
					if (bitmapContent.Width != num || bitmapContent.Height != num2)
					{
						throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ValidateTextureWrongSize, new object[]
						{
							i,
							j,
							bitmapContent.Width,
							bitmapContent.Height,
							num,
							num2
						}), base.Identity);
					}
					num >>= 1;
					num2 >>= 1;
				}
				if (forbidPartialMipChains && mipmapChain.Count > 1 && (num > 0 || num2 > 0))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ValidateTexturePartialMipChain, new object[]
					{
						TextureContent.FormatTextureSize(mipmapChain[0]),
						mipmapChain.Count
					}), base.Identity);
				}
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001BDCC File Offset: 0x0001B1CC
		internal static bool IsPowerOfTwo(int x)
		{
			return (x & x - 1) == 0;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001BDE4 File Offset: 0x0001B1E4
		internal static string FormatTextureSize(BitmapContent bitmap)
		{
			return string.Format(CultureInfo.CurrentCulture, "{0}x{1}", new object[]
			{
				bitmap.Width,
				bitmap.Height
			});
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001BE24 File Offset: 0x0001B224
		public virtual void GenerateMipmaps(bool overwriteExistingMipmaps)
		{
			foreach (MipmapChain mipmapChain in this.faces)
			{
				if (mipmapChain.Count != 0)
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
						continue;
					}
					BitmapContent bitmapContent = mipmapChain[0];
					int num = bitmapContent.Width;
					int num2 = bitmapContent.Height;
					Type type = null;
					if (bitmapContent is DxtBitmapContent)
					{
						type = bitmapContent.GetType();
						bitmapContent = TextureContent.ConvertBitmap(bitmapContent, typeof(PixelBitmapContent<Color>), num, num2);
					}
					while (num > 1 || num2 > 1)
					{
						num = Math.Max(num >> 1, 1);
						num2 = Math.Max(num2 >> 1, 1);
						bitmapContent = TextureContent.ConvertBitmap(bitmapContent, bitmapContent.GetType(), num, num2);
						if (type == null)
						{
							mipmapChain.Add(bitmapContent);
						}
						else
						{
							mipmapChain.Add(TextureContent.ConvertBitmap(bitmapContent, type, num, num2));
						}
					}
				}
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0001BF44 File Offset: 0x0001B344
		public void ConvertBitmapType(Type newBitmapType)
		{
			if (newBitmapType == null)
			{
				throw new ArgumentNullException("newBitmapType");
			}
			if (!newBitmapType.IsSubclassOf(typeof(BitmapContent)))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ConvertBitmapTypeNotBitmapContent, new object[]
				{
					newBitmapType
				}));
			}
			if (newBitmapType.IsAbstract || newBitmapType.ContainsGenericParameters || newBitmapType.GetConstructor(new Type[]
			{
				typeof(int),
				typeof(int)
			}) == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ConvertBitmapTypeNotConstructable, new object[]
				{
					newBitmapType
				}));
			}
			foreach (MipmapChain mipmapChain in this.faces)
			{
				for (int i = 0; i < mipmapChain.Count; i++)
				{
					BitmapContent bitmapContent = mipmapChain[i];
					if (bitmapContent.GetType() != newBitmapType)
					{
						mipmapChain[i] = TextureContent.ConvertBitmap(bitmapContent, newBitmapType, bitmapContent.Width, bitmapContent.Height);
					}
				}
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001C08C File Offset: 0x0001B48C
		internal static BitmapContent ConvertBitmap(BitmapContent source, Type newType, int width, int height)
		{
			BitmapContent bitmapContent;
			try
			{
				bitmapContent = (BitmapContent)Activator.CreateInstance(newType, new object[]
				{
					width,
					height
				});
			}
			catch (TargetInvocationException ex)
			{
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ConvertBitmapException, new object[]
				{
					ex.InnerException.Message
				}));
			}
			BitmapContent.Copy(source, bitmapContent);
			return bitmapContent;
		}

		// Token: 0x040002BF RID: 703
		private MipmapChainCollection faces;
	}
}
