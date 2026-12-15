using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000116 RID: 278
	internal class DualTextureEffectReader : ContentTypeReader<DualTextureEffect>
	{
		// Token: 0x0600173B RID: 5947 RVA: 0x00039DB0 File Offset: 0x00037FB0
		protected internal override DualTextureEffect Read(ContentReader input, DualTextureEffect existingInstance)
		{
			return new DualTextureEffect(input.ContentManager.GetGraphicsDevice())
			{
				Texture = (input.ReadExternalReference<Texture>() as Texture2D),
				Texture2 = (input.ReadExternalReference<Texture>() as Texture2D),
				DiffuseColor = input.ReadVector3(),
				Alpha = input.ReadSingle(),
				VertexColorEnabled = input.ReadBoolean()
			};
		}
	}
}
