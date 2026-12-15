using System;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200015A RID: 346
	[ContentTypeWriter]
	internal class TextureCubeWriter : BaseTextureWriter<TextureCubeContent, TextureCube>
	{
		// Token: 0x060007E3 RID: 2019 RVA: 0x000276CC File Offset: 0x00026ACC
		protected override void WriteTextureHeader(ContentWriter output, SurfaceFormat format, int width, int height, int depth, int mipLevels)
		{
			output.Write((int)format);
			output.Write(width);
			output.Write(mipLevels);
		}
	}
}
