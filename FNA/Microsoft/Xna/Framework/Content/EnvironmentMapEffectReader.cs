using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200011A RID: 282
	internal class EnvironmentMapEffectReader : ContentTypeReader<EnvironmentMapEffect>
	{
		// Token: 0x06001744 RID: 5956 RVA: 0x0003A1B0 File Offset: 0x000383B0
		protected internal override EnvironmentMapEffect Read(ContentReader input, EnvironmentMapEffect existingInstance)
		{
			return new EnvironmentMapEffect(input.ContentManager.GetGraphicsDevice())
			{
				Texture = (input.ReadExternalReference<Texture>() as Texture2D),
				EnvironmentMap = input.ReadExternalReference<TextureCube>(),
				EnvironmentMapAmount = input.ReadSingle(),
				EnvironmentMapSpecular = input.ReadVector3(),
				FresnelFactor = input.ReadSingle(),
				DiffuseColor = input.ReadVector3(),
				EmissiveColor = input.ReadVector3(),
				Alpha = input.ReadSingle()
			};
		}
	}
}
