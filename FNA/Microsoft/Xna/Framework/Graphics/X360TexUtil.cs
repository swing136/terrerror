using System;
using System.IO;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000E1 RID: 225
	internal static class X360TexUtil
	{
		// Token: 0x060015BD RID: 5565 RVA: 0x00035CDC File Offset: 0x00033EDC
		internal static byte[] SwapColor(byte[] imageData)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(imageData))
			{
				result = X360TexUtil.SwapColor(memoryStream, imageData.Length);
			}
			return result;
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00035D18 File Offset: 0x00033F18
		internal static byte[] SwapColor(Stream imageStream, int imageLength)
		{
			byte[] array = new byte[imageLength];
			using (BinaryReader binaryReader = new BinaryReader(imageStream))
			{
				for (int i = 0; i < imageLength; i += 4)
				{
					uint num = binaryReader.ReadUInt32();
					array[i] = (byte)(num >> 24 & 255U);
					array[i + 1] = (byte)(num >> 16 & 255U);
					array[i + 2] = (byte)(num >> 8 & 255U);
					array[i + 3] = (byte)(num & 255U);
				}
			}
			return array;
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x00035DA0 File Offset: 0x00033FA0
		internal static byte[] SwapDxt1(byte[] imageData, int width, int height)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(imageData))
			{
				result = X360TexUtil.SwapDxt1(memoryStream, imageData.Length, width, height);
			}
			return result;
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x00035DE0 File Offset: 0x00033FE0
		internal static byte[] SwapDxt1(Stream imageStream, int imageLength, int width, int height)
		{
			byte[] array = new byte[imageLength];
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					using (BinaryReader binaryReader = new BinaryReader(imageStream))
					{
						int num = (width + 3) / 4;
						int num2 = (height + 3) / 4;
						for (int i = 0; i < num2; i++)
						{
							for (int j = 0; j < num; j++)
							{
								X360TexUtil.SwapDxt1Block(binaryReader, binaryWriter);
							}
						}
					}
				}
			}
			return array;
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x00035E8C File Offset: 0x0003408C
		internal static byte[] SwapDxt3(byte[] imageData, int width, int height)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(imageData))
			{
				result = X360TexUtil.SwapDxt3(memoryStream, imageData.Length, width, height);
			}
			return result;
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x00035ECC File Offset: 0x000340CC
		internal static byte[] SwapDxt3(Stream imageStream, int imageLength, int width, int height)
		{
			byte[] array = new byte[imageLength];
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					using (BinaryReader binaryReader = new BinaryReader(imageStream))
					{
						int num = (width + 3) / 4;
						int num2 = (height + 3) / 4;
						for (int i = 0; i < num2; i++)
						{
							for (int j = 0; j < num; j++)
							{
								X360TexUtil.SwapDxt3Block(binaryReader, binaryWriter);
							}
						}
					}
				}
			}
			return array;
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x00035F78 File Offset: 0x00034178
		internal static byte[] SwapDxt5(byte[] imageData, int width, int height)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(imageData))
			{
				result = X360TexUtil.SwapDxt5(memoryStream, imageData.Length, width, height);
			}
			return result;
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x00035FB8 File Offset: 0x000341B8
		internal static byte[] SwapDxt5(Stream imageStream, int imageLength, int width, int height)
		{
			byte[] array = new byte[imageLength];
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					using (BinaryReader binaryReader = new BinaryReader(imageStream))
					{
						int num = (width + 3) / 4;
						int num2 = (height + 3) / 4;
						for (int i = 0; i < num2; i++)
						{
							for (int j = 0; j < num; j++)
							{
								X360TexUtil.SwapDxt5Block(binaryReader, binaryWriter);
							}
						}
					}
				}
			}
			return array;
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x00036064 File Offset: 0x00034264
		public static ushort SwapEndian(ushort data)
		{
			return (ushort)((data & 255) << 8) | (ushort)(data >> 8 & 255);
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x0003607C File Offset: 0x0003427C
		private static void SwapDxt1Block(BinaryReader imageReader, BinaryWriter imageWriter)
		{
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x000360D0 File Offset: 0x000342D0
		private static void SwapDxt3Block(BinaryReader imageReader, BinaryWriter imageWriter)
		{
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			X360TexUtil.SwapDxt1Block(imageReader, imageWriter);
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x00036128 File Offset: 0x00034328
		private static void SwapDxt5Block(BinaryReader imageReader, BinaryWriter imageWriter)
		{
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			imageWriter.Write(X360TexUtil.SwapEndian(imageReader.ReadUInt16()));
			X360TexUtil.SwapDxt1Block(imageReader, imageWriter);
		}
	}
}
