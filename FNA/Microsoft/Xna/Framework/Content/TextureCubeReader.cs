using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000133 RID: 307
	internal class TextureCubeReader : ContentTypeReader<TextureCube>
	{
		// Token: 0x06001781 RID: 6017 RVA: 0x0003B414 File Offset: 0x00039614
		protected internal override TextureCube Read(ContentReader reader, TextureCube existingInstance)
		{
			SurfaceFormat format = (SurfaceFormat)reader.ReadInt32();
			int size = reader.ReadInt32();
			int num = reader.ReadInt32();
			TextureCube textureCube;
			if (existingInstance == null)
			{
				textureCube = new TextureCube(reader.ContentManager.GetGraphicsDevice(), size, num > 1, format);
			}
			else
			{
				textureCube = existingInstance;
			}
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < num; j++)
				{
					int num2 = reader.ReadInt32();
					byte[] data = reader.ReadBytes(num2);
					textureCube.SetData<byte>((CubeMapFace)i, j, null, data, 0, num2);
				}
			}
			return textureCube;
		}
	}
}
