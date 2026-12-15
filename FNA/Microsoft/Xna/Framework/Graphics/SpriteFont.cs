using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000BB RID: 187
	public sealed class SpriteFont
	{
		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06001481 RID: 5249 RVA: 0x00032307 File Offset: 0x00030507
		// (set) Token: 0x06001482 RID: 5250 RVA: 0x0003230F File Offset: 0x0003050F
		public ReadOnlyCollection<char> Characters { get; private set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06001483 RID: 5251 RVA: 0x00032318 File Offset: 0x00030518
		// (set) Token: 0x06001484 RID: 5252 RVA: 0x00032320 File Offset: 0x00030520
		public char? DefaultCharacter { get; set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06001485 RID: 5253 RVA: 0x00032329 File Offset: 0x00030529
		// (set) Token: 0x06001486 RID: 5254 RVA: 0x00032331 File Offset: 0x00030531
		public int LineSpacing
		{
			get
			{
				return this.lineSpacing;
			}
			set
			{
				this.lineSpacing = value;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06001487 RID: 5255 RVA: 0x0003233A File Offset: 0x0003053A
		// (set) Token: 0x06001488 RID: 5256 RVA: 0x00032342 File Offset: 0x00030542
		public float Spacing
		{
			get
			{
				return this.spacing;
			}
			set
			{
				this.spacing = value;
			}
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x0003234C File Offset: 0x0003054C
		internal SpriteFont(Texture2D texture, List<Rectangle> glyphBounds, List<Rectangle> cropping, List<char> characters, int lineSpacing, float spacing, List<Vector3> kerningData, char? defaultCharacter)
		{
			this.Characters = new ReadOnlyCollection<char>(characters.ToArray());
			this.DefaultCharacter = defaultCharacter;
			this.LineSpacing = lineSpacing;
			this.Spacing = spacing;
			this.textureValue = texture;
			this.glyphData = glyphBounds;
			this.croppingData = cropping;
			this.kerning = kerningData;
			this.characterMap = characters;
			this.characterIndexMap = new Dictionary<char, int>(characters.Count);
			for (int i = 0; i < characters.Count; i++)
			{
				this.characterIndexMap[characters[i]] = i;
			}
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x000323E8 File Offset: 0x000305E8
		public Vector2 MeasureString(string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (text.Length == 0)
			{
				return Vector2.Zero;
			}
			Vector2 zero = Vector2.Zero;
			float num = 0f;
			float num2 = (float)this.LineSpacing;
			bool flag = true;
			foreach (char c in text)
			{
				if (c != '\r')
				{
					if (c == '\n')
					{
						zero.X = Math.Max(zero.X, num);
						zero.Y += (float)this.LineSpacing;
						num = 0f;
						num2 = (float)this.LineSpacing;
						flag = true;
					}
					else
					{
						int index;
						if (!this.characterIndexMap.TryGetValue(c, out index))
						{
							if (this.DefaultCharacter == null)
							{
								throw new ArgumentException("Text contains characters that cannot be resolved by this SpriteFont.", "text");
							}
							index = this.characterIndexMap[this.DefaultCharacter.Value];
						}
						Vector3 vector = this.kerning[index];
						if (flag)
						{
							num += Math.Abs(vector.X);
							flag = false;
						}
						else
						{
							num += this.Spacing + vector.X;
						}
						num += vector.Y + vector.Z;
						int height = this.croppingData[index].Height;
						if ((float)height > num2)
						{
							num2 = (float)height;
						}
					}
				}
			}
			zero.X = Math.Max(zero.X, num);
			zero.Y += num2;
			return zero;
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x00032570 File Offset: 0x00030770
		public Vector2 MeasureString(StringBuilder text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (text.Length == 0)
			{
				return Vector2.Zero;
			}
			Vector2 zero = Vector2.Zero;
			float num = 0f;
			float num2 = (float)this.LineSpacing;
			bool flag = true;
			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				if (c != '\r')
				{
					if (c == '\n')
					{
						zero.X = Math.Max(zero.X, num);
						zero.Y += (float)this.LineSpacing;
						num = 0f;
						num2 = (float)this.LineSpacing;
						flag = true;
					}
					else
					{
						int index;
						if (!this.characterIndexMap.TryGetValue(c, out index))
						{
							if (this.DefaultCharacter == null)
							{
								throw new ArgumentException("Text contains characters that cannot be resolved by this SpriteFont.", "text");
							}
							index = this.characterIndexMap[this.DefaultCharacter.Value];
						}
						Vector3 vector = this.kerning[index];
						if (flag)
						{
							num += Math.Abs(vector.X);
							flag = false;
						}
						else
						{
							num += this.Spacing + vector.X;
						}
						num += vector.Y + vector.Z;
						int height = this.croppingData[index].Height;
						if ((float)height > num2)
						{
							num2 = (float)height;
						}
					}
				}
			}
			zero.X = Math.Max(zero.X, num);
			zero.Y += num2;
			return zero;
		}

		// Token: 0x040009BF RID: 2495
		internal Texture2D textureValue;

		// Token: 0x040009C0 RID: 2496
		internal List<Rectangle> glyphData;

		// Token: 0x040009C1 RID: 2497
		internal List<Rectangle> croppingData;

		// Token: 0x040009C2 RID: 2498
		internal List<Vector3> kerning;

		// Token: 0x040009C3 RID: 2499
		internal List<char> characterMap;

		// Token: 0x040009C4 RID: 2500
		internal int lineSpacing;

		// Token: 0x040009C5 RID: 2501
		internal float spacing;

		// Token: 0x040009C6 RID: 2502
		internal Dictionary<char, int> characterIndexMap;
	}
}
