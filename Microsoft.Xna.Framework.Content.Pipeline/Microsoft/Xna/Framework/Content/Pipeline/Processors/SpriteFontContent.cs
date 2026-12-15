using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000117 RID: 279
	public sealed class SpriteFontContent
	{
		// Token: 0x060006D2 RID: 1746 RVA: 0x000233E8 File Offset: 0x000227E8
		internal SpriteFontContent()
		{
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00023434 File Offset: 0x00022834
		internal Texture2DContent Texture
		{
			get
			{
				return this.texture;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x00023448 File Offset: 0x00022848
		internal List<Rectangle> Glyphs
		{
			get
			{
				return this.glyphs;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x0002345C File Offset: 0x0002285C
		internal List<Rectangle> Cropping
		{
			get
			{
				return this.cropping;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00023470 File Offset: 0x00022870
		internal List<char> CharacterMap
		{
			get
			{
				return this.characterMap;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00023484 File Offset: 0x00022884
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00023498 File Offset: 0x00022898
		internal int LineSpacing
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

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x000234AC File Offset: 0x000228AC
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x000234C0 File Offset: 0x000228C0
		internal float Spacing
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

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x000234D4 File Offset: 0x000228D4
		internal List<Vector3> Kerning
		{
			get
			{
				return this.kerning;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x000234E8 File Offset: 0x000228E8
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x000234FC File Offset: 0x000228FC
		internal char? DefaultCharacter
		{
			get
			{
				return this.defaultCharacter;
			}
			set
			{
				this.defaultCharacter = value;
			}
		}

		// Token: 0x0400034D RID: 845
		[ContentSerializer(ElementName = "Texture", AllowNull = false)]
		private Texture2DContent texture = new Texture2DContent();

		// Token: 0x0400034E RID: 846
		[ContentSerializer(ElementName = "Glyphs", AllowNull = false)]
		private List<Rectangle> glyphs = new List<Rectangle>();

		// Token: 0x0400034F RID: 847
		[ContentSerializer(ElementName = "Cropping", AllowNull = false)]
		private List<Rectangle> cropping = new List<Rectangle>();

		// Token: 0x04000350 RID: 848
		[ContentSerializer(ElementName = "CharacterMap", AllowNull = false)]
		private List<char> characterMap = new List<char>();

		// Token: 0x04000351 RID: 849
		[ContentSerializer(ElementName = "LineSpacing", AllowNull = false)]
		private int lineSpacing;

		// Token: 0x04000352 RID: 850
		[ContentSerializer(ElementName = "Spacing", AllowNull = false)]
		private float spacing;

		// Token: 0x04000353 RID: 851
		[ContentSerializer(ElementName = "Kerning", AllowNull = false)]
		private List<Vector3> kerning = new List<Vector3>();

		// Token: 0x04000354 RID: 852
		[ContentSerializer(ElementName = "DefaultCharacter", AllowNull = true)]
		private char? defaultCharacter;
	}
}
