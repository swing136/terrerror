using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Text;

namespace ReLogic.Graphics
{
	// Token: 0x0200001F RID: 31
	public class DynamicSpriteFont : IFontMetrics
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00003B42 File Offset: 0x00001D42
		public float CharacterSpacing
		{
			get
			{
				return this._characterSpacing;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00003B4A File Offset: 0x00001D4A
		public int LineSpacing
		{
			get
			{
				return this._lineSpacing;
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003B52 File Offset: 0x00001D52
		public DynamicSpriteFont(float spacing, int lineSpacing, char defaultCharacter)
		{
			this._characterSpacing = spacing;
			this._lineSpacing = lineSpacing;
			this.DefaultCharacter = defaultCharacter;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003B7A File Offset: 0x00001D7A
		public bool IsCharacterSupported(char character)
		{
			return character == '\n' || character == '\r' || this._spriteCharacters.ContainsKey(character);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003B94 File Offset: 0x00001D94
		public bool AreCharactersSupported(IEnumerable<char> characters)
		{
			foreach (char character in characters)
			{
				if (!this.IsCharacterSupported(character))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00003BE8 File Offset: 0x00001DE8
		internal void SetPages(FontPage[] pages)
		{
			int num = 0;
			foreach (FontPage fontPage in pages)
			{
				num += fontPage.Characters.Count;
			}
			this._spriteCharacters = new Dictionary<char, DynamicSpriteFont.SpriteCharacterData>(num);
			foreach (FontPage fontPage2 in pages)
			{
				for (int k = 0; k < fontPage2.Characters.Count; k++)
				{
					this._spriteCharacters.Add(fontPage2.Characters[k], new DynamicSpriteFont.SpriteCharacterData(fontPage2.Texture, fontPage2.Glyphs[k], fontPage2.Padding[k], fontPage2.Kerning[k]));
					if (fontPage2.Characters[k] == this.DefaultCharacter)
					{
						this._defaultCharacterData = this._spriteCharacters[fontPage2.Characters[k]];
					}
				}
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00003CE0 File Offset: 0x00001EE0
		internal void InternalDraw(string text, SpriteBatch spriteBatch, Vector2 startPosition, Color color, float rotation, Vector2 origin, ref Vector2 scale, SpriteEffects spriteEffects, float depth)
		{
			Matrix matrix = Matrix.CreateTranslation(-origin.X * scale.X, -origin.Y * scale.Y, 0f) * Matrix.CreateRotationZ(rotation);
			Vector2 zero = Vector2.Zero;
			Vector2 one = Vector2.One;
			bool flag = true;
			float x = 0f;
			if (spriteEffects != SpriteEffects.None)
			{
				Vector2 vector = this.MeasureString(text);
				if (spriteEffects.HasFlag(SpriteEffects.FlipHorizontally))
				{
					x = vector.X * scale.X;
					one.X = -1f;
				}
				if (spriteEffects.HasFlag(SpriteEffects.FlipVertically))
				{
					zero.Y = (vector.Y - (float)this.LineSpacing) * scale.Y;
					one.Y = -1f;
				}
			}
			zero.X = x;
			foreach (char c in text)
			{
				char c2 = c;
				if (c2 != '\n')
				{
					if (c2 != '\r')
					{
						DynamicSpriteFont.SpriteCharacterData characterData = this.GetCharacterData(c);
						Vector3 kerning = characterData.Kerning;
						Rectangle padding = characterData.Padding;
						if (spriteEffects.HasFlag(SpriteEffects.FlipHorizontally))
						{
							padding.X -= padding.Width;
						}
						if (spriteEffects.HasFlag(SpriteEffects.FlipVertically))
						{
							padding.Y = this.LineSpacing - characterData.Glyph.Height - padding.Y;
						}
						if (flag)
						{
							kerning.X = Math.Max(kerning.X, 0f);
						}
						else
						{
							zero.X += this.CharacterSpacing * scale.X * one.X;
						}
						zero.X += kerning.X * scale.X * one.X;
						Vector2 vector2 = zero;
						vector2.X += (float)padding.X * scale.X;
						vector2.Y += (float)padding.Y * scale.Y;
						Vector2.Transform(ref vector2, ref matrix, out vector2);
						vector2 += startPosition;
						spriteBatch.Draw(characterData.Texture, vector2, new Rectangle?(characterData.Glyph), color, rotation, Vector2.Zero, scale, spriteEffects, depth);
						zero.X += (kerning.Y + kerning.Z) * scale.X * one.X;
						flag = false;
					}
				}
				else
				{
					zero.X = x;
					zero.Y += (float)this.LineSpacing * scale.Y * one.Y;
					flag = true;
				}
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003FC0 File Offset: 0x000021C0
		private DynamicSpriteFont.SpriteCharacterData GetCharacterData(char character)
		{
			DynamicSpriteFont.SpriteCharacterData defaultCharacterData;
			if (!this._spriteCharacters.TryGetValue(character, out defaultCharacterData))
			{
				defaultCharacterData = this._defaultCharacterData;
			}
			return defaultCharacterData;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003FE8 File Offset: 0x000021E8
		public Vector2 MeasureString(string text)
		{
			if (text.Length == 0)
			{
				return Vector2.Zero;
			}
			Vector2 zero = Vector2.Zero;
			zero.Y = (float)this.LineSpacing;
			float val = 0f;
			int num = 0;
			float num2 = 0f;
			bool flag = true;
			foreach (char c in text)
			{
				char c2 = c;
				if (c2 != '\n')
				{
					if (c2 != '\r')
					{
						DynamicSpriteFont.SpriteCharacterData characterData = this.GetCharacterData(c);
						Vector3 kerning = characterData.Kerning;
						if (flag)
						{
							kerning.X = Math.Max(kerning.X, 0f);
						}
						else
						{
							zero.X += this.CharacterSpacing + num2;
						}
						zero.X += kerning.X + kerning.Y;
						num2 = kerning.Z;
						zero.Y = Math.Max(zero.Y, (float)characterData.Padding.Height);
						flag = false;
					}
				}
				else
				{
					val = Math.Max(zero.X + Math.Max(num2, 0f), val);
					num2 = 0f;
					zero = Vector2.Zero;
					zero.Y = (float)this.LineSpacing;
					flag = true;
					num++;
				}
			}
			zero.X += Math.Max(num2, 0f);
			zero.Y += (float)(num * this.LineSpacing);
			zero.X = Math.Max(zero.X, val);
			return zero;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004176 File Offset: 0x00002376
		public string CreateWrappedText(string text, float maxWidth)
		{
			return this.CreateWrappedText(text, maxWidth, Thread.CurrentThread.CurrentCulture);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000418C File Offset: 0x0000238C
		public string CreateWrappedText(string text, float maxWidth, CultureInfo culture)
		{
			WrappedTextBuilder wrappedTextBuilder = new WrappedTextBuilder(this, maxWidth, culture);
			wrappedTextBuilder.Append(text);
			return wrappedTextBuilder.ToString();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000041B0 File Offset: 0x000023B0
		public GlyphMetrics GetCharacterMetrics(char character)
		{
			return this.GetCharacterData(character).ToGlyphMetric();
		}

		// Token: 0x04000051 RID: 81
		private Dictionary<char, DynamicSpriteFont.SpriteCharacterData> _spriteCharacters = new Dictionary<char, DynamicSpriteFont.SpriteCharacterData>();

		// Token: 0x04000052 RID: 82
		private DynamicSpriteFont.SpriteCharacterData _defaultCharacterData;

		// Token: 0x04000053 RID: 83
		public readonly char DefaultCharacter;

		// Token: 0x04000054 RID: 84
		private readonly float _characterSpacing;

		// Token: 0x04000055 RID: 85
		private readonly int _lineSpacing;

		// Token: 0x02000020 RID: 32
		private struct SpriteCharacterData
		{
			// Token: 0x060000B8 RID: 184 RVA: 0x000041CC File Offset: 0x000023CC
			public SpriteCharacterData(Texture2D texture, Rectangle glyph, Rectangle padding, Vector3 kerning)
			{
				this.Texture = texture;
				this.Glyph = glyph;
				this.Padding = padding;
				this.Kerning = kerning;
			}

			// Token: 0x060000B9 RID: 185 RVA: 0x000041EB File Offset: 0x000023EB
			public GlyphMetrics ToGlyphMetric()
			{
				return GlyphMetrics.FromKerningData(this.Kerning.X, this.Kerning.Y, this.Kerning.Z);
			}

			// Token: 0x04000056 RID: 86
			public readonly Texture2D Texture;

			// Token: 0x04000057 RID: 87
			public readonly Rectangle Glyph;

			// Token: 0x04000058 RID: 88
			public readonly Rectangle Padding;

			// Token: 0x04000059 RID: 89
			public readonly Vector3 Kerning;
		}
	}
}
