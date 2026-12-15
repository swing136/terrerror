using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000118 RID: 280
	internal class EffectReader : ContentTypeReader<Effect>
	{
		// Token: 0x0600173F RID: 5951 RVA: 0x0003A130 File Offset: 0x00038330
		protected internal override Effect Read(ContentReader input, Effect existingInstance)
		{
			int count = input.ReadInt32();
			return new Effect(input.ContentManager.GetGraphicsDevice(), input.ReadBytes(count))
			{
				Name = input.AssetName
			};
		}
	}
}
