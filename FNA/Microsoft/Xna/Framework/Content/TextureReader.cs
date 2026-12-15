using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000134 RID: 308
	internal class TextureReader : ContentTypeReader<Texture>
	{
		// Token: 0x06001783 RID: 6019 RVA: 0x0003B4A8 File Offset: 0x000396A8
		protected internal override Texture Read(ContentReader reader, Texture existingInstance)
		{
			return existingInstance;
		}
	}
}
