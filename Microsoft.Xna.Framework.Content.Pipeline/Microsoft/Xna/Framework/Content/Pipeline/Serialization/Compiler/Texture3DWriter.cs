using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000159 RID: 345
	[ContentTypeWriter]
	internal class Texture3DWriter : BaseTextureWriter<Texture3DContent, Texture3D>
	{
		// Token: 0x060007E0 RID: 2016 RVA: 0x000275C4 File Offset: 0x000269C4
		protected override void WriteTextureHeader(ContentWriter output, SurfaceFormat format, int width, int height, int depth, int mipLevels)
		{
			output.Write((int)format);
			output.Write(width);
			output.Write(height);
			output.Write(depth);
			output.Write(mipLevels);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x000275F8 File Offset: 0x000269F8
		protected override void WriteTextureData(ContentWriter output, Texture3DContent texture)
		{
			for (int i = 0; i < texture.Faces[0].Count; i++)
			{
				List<byte[]> list = new List<byte[]>();
				int num = 0;
				for (int j = 0; j < texture.Faces.Count; j++)
				{
					MipmapChain mipmapChain = texture.Faces[j];
					if (mipmapChain.Count > i)
					{
						byte[] pixelData = mipmapChain[i].GetPixelData();
						list.Add(pixelData);
						num += pixelData.Length;
					}
				}
				output.Write(num);
				for (int k = 0; k < list.Count; k++)
				{
					BaseTextureWriter<Texture3DContent, Texture3D>.WriteBits(output, texture.Faces[k][i], list[k]);
				}
			}
		}
	}
}
