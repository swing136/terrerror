using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000107 RID: 263
	internal class AlphaTestEffectReader : ContentTypeReader<AlphaTestEffect>
	{
		// Token: 0x0600171A RID: 5914 RVA: 0x00039910 File Offset: 0x00037B10
		protected internal override AlphaTestEffect Read(ContentReader input, AlphaTestEffect existingInstance)
		{
			return new AlphaTestEffect(input.ContentManager.GetGraphicsDevice())
			{
				Texture = (input.ReadExternalReference<Texture>() as Texture2D),
				AlphaFunction = (CompareFunction)input.ReadInt32(),
				ReferenceAlpha = (int)input.ReadUInt32(),
				DiffuseColor = input.ReadVector3(),
				Alpha = input.ReadSingle(),
				VertexColorEnabled = input.ReadBoolean()
			};
		}
	}
}
