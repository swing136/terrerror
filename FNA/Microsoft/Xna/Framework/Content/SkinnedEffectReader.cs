using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200012C RID: 300
	internal class SkinnedEffectReader : ContentTypeReader<SkinnedEffect>
	{
		// Token: 0x0600176F RID: 5999 RVA: 0x0003AC7C File Offset: 0x00038E7C
		protected internal override SkinnedEffect Read(ContentReader input, SkinnedEffect existingInstance)
		{
			return new SkinnedEffect(input.ContentManager.GetGraphicsDevice())
			{
				Texture = (input.ReadExternalReference<Texture>() as Texture2D),
				WeightsPerVertex = input.ReadInt32(),
				DiffuseColor = input.ReadVector3(),
				EmissiveColor = input.ReadVector3(),
				SpecularColor = input.ReadVector3(),
				SpecularPower = input.ReadSingle(),
				Alpha = input.ReadSingle()
			};
		}
	}
}
