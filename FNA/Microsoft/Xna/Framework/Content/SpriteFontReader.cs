using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200012F RID: 303
	internal class SpriteFontReader : ContentTypeReader<SpriteFont>
	{
		// Token: 0x06001779 RID: 6009 RVA: 0x0003B03B File Offset: 0x0003923B
		internal SpriteFontReader()
		{
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x0003B044 File Offset: 0x00039244
		protected internal override SpriteFont Read(ContentReader input, SpriteFont existingInstance)
		{
			if (existingInstance != null)
			{
				input.ReadObject<Texture2D>(existingInstance.textureValue);
				input.ReadObject<List<Rectangle>>();
				input.ReadObject<List<Rectangle>>();
				input.ReadObject<List<char>>();
				input.ReadInt32();
				input.ReadSingle();
				input.ReadObject<List<Vector3>>();
				if (input.ReadBoolean())
				{
					input.ReadChar();
				}
				return existingInstance;
			}
			Texture2D texture = input.ReadObject<Texture2D>();
			List<Rectangle> glyphBounds = input.ReadObject<List<Rectangle>>();
			List<Rectangle> cropping = input.ReadObject<List<Rectangle>>();
			List<char> characters = input.ReadObject<List<char>>();
			int lineSpacing = input.ReadInt32();
			float spacing = input.ReadSingle();
			List<Vector3> kerningData = input.ReadObject<List<Vector3>>();
			char? defaultCharacter = null;
			if (input.ReadBoolean())
			{
				defaultCharacter = new char?(input.ReadChar());
			}
			return new SpriteFont(texture, glyphBounds, cropping, characters, lineSpacing, spacing, kerningData, defaultCharacter);
		}
	}
}
