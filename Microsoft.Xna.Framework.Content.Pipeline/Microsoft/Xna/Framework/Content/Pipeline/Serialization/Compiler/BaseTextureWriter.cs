using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000157 RID: 343
	internal abstract class BaseTextureWriter<T, TRuntime> : BuiltinTypeWriter<T> where T : TextureContent
	{
		// Token: 0x060007D5 RID: 2005 RVA: 0x00027298 File Offset: 0x00026698
		protected internal override void Write(ContentWriter output, T value)
		{
			value.Validate(new GraphicsProfile?(output.TargetProfile));
			BitmapContent bitmapContent = value.Faces[0][0];
			SurfaceFormat format;
			if (!bitmapContent.TryGetFormat(out format))
			{
				string[] array = Array.ConvertAll<Type, string>(VectorConverter.GetSupportedSurfaceFormats(), (Type type) => type.Name);
				Array.Sort<string>(array);
				string text = string.Join(", ", array);
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.BadTextureType, new object[]
				{
					bitmapContent,
					text
				}), value.Identity);
			}
			this.WriteTextureHeader(output, format, bitmapContent.Width, bitmapContent.Height, value.Faces.Count, value.Faces[0].Count);
			this.WriteTextureData(output, value);
		}

		// Token: 0x060007D6 RID: 2006
		protected abstract void WriteTextureHeader(ContentWriter output, SurfaceFormat format, int width, int height, int depth, int mipLevels);

		// Token: 0x060007D7 RID: 2007 RVA: 0x00027394 File Offset: 0x00026794
		protected virtual void WriteTextureData(ContentWriter output, T texture)
		{
			foreach (MipmapChain mipmapChain in texture.Faces)
			{
				foreach (BitmapContent bitmapContent in mipmapChain)
				{
					byte[] pixelData = bitmapContent.GetPixelData();
					output.Write(pixelData.Length);
					BaseTextureWriter<T, TRuntime>.WriteBits(output, bitmapContent, pixelData);
				}
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00027444 File Offset: 0x00026844
		protected static void WriteBits(ContentWriter output, BitmapContent bitmap, byte[] pixelData)
		{
			switch (output.TargetPlatform)
			{
			case TargetPlatform.Windows:
			case TargetPlatform.WindowsPhone:
				output.Write(pixelData);
				return;
			case TargetPlatform.Xbox360:
				BaseTextureWriter<T, TRuntime>.WriteXboxBits(output, bitmap, pixelData);
				return;
			default:
				throw new NotSupportedException();
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00027484 File Offset: 0x00026884
		private static void WriteXboxBits(ContentWriter output, BitmapContent bitmap, byte[] pixelData)
		{
			int num;
			if (bitmap is DxtBitmapContent)
			{
				num = 2;
			}
			else
			{
				if (!(bitmap is PixelBitmapContent<Vector2>))
				{
					int num2 = pixelData.Length / (bitmap.Width * bitmap.Height);
					int num3 = num2;
					switch (num3)
					{
					case 1:
						num = 1;
						goto IL_67;
					case 2:
						num = 2;
						goto IL_67;
					case 3:
						goto IL_61;
					case 4:
						break;
					default:
						if (num3 == 8)
						{
							num = 8;
							goto IL_67;
						}
						if (num3 != 16)
						{
							goto IL_61;
						}
						break;
					}
					num = 4;
					goto IL_67;
					IL_61:
					throw new NotSupportedException();
				}
				num = 4;
			}
			IL_67:
			for (int i = 0; i < pixelData.Length; i += num)
			{
				for (int j = num - 1; j >= 0; j--)
				{
					output.Write(pixelData[i + j]);
				}
			}
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00027520 File Offset: 0x00026920
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(TRuntime), targetPlatform);
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x00027540 File Offset: 0x00026940
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(TRuntime).Assembly;
			}
		}
	}
}
