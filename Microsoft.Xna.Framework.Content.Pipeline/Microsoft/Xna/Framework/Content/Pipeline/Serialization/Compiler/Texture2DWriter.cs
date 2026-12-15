using System;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000158 RID: 344
	[ContentTypeWriter]
	internal class Texture2DWriter : BaseTextureWriter<Texture2DContent, Texture2D>
	{
		// Token: 0x060007DE RID: 2014 RVA: 0x00027584 File Offset: 0x00026984
		protected override void WriteTextureHeader(ContentWriter output, SurfaceFormat format, int width, int height, int depth, int mipLevels)
		{
			output.Write((int)format);
			output.Write(width);
			output.Write(height);
			output.Write(mipLevels);
		}
	}
}
