using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000BA RID: 186
	public class FontDescription : ContentItem
	{
		// Token: 0x060003E9 RID: 1001 RVA: 0x00016800 File Offset: 0x00015C00
		internal FontDescription()
		{
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00016820 File Offset: 0x00015C20
		public FontDescription(string fontName, float size, float spacing) : this(fontName, size, spacing, FontDescriptionStyle.Regular)
		{
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00016838 File Offset: 0x00015C38
		public FontDescription(string fontName, float size, float spacing, FontDescriptionStyle fontStyle)
		{
			this.FontName = fontName;
			this.Size = size;
			this.Style = fontStyle;
			this.Spacing = spacing;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00016874 File Offset: 0x00015C74
		public FontDescription(string fontName, float size, float spacing, FontDescriptionStyle fontStyle, bool useKerning)
		{
			this.FontName = fontName;
			this.Size = size;
			this.Style = fontStyle;
			this.Spacing = spacing;
			this.UseKerning = useKerning;
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x000168B8 File Offset: 0x00015CB8
		// (set) Token: 0x060003EE RID: 1006 RVA: 0x000168CC File Offset: 0x00015CCC
		[ContentSerializer(AllowNull = false)]
		public string FontName
		{
			get
			{
				return this.fontName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentNullException("value", Resources.FontDescriptionNameCannotBeNullOrEmpty);
				}
				this.fontName = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x000168F8 File Offset: 0x00015CF8
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x0001690C File Offset: 0x00015D0C
		public float Size
		{
			get
			{
				return this.size;
			}
			set
			{
				if (value <= 0f)
				{
					string message = string.Format(CultureInfo.CurrentCulture, Resources.FontDescriptionSizeMustBeGreaterThanZero, new object[]
					{
						value
					});
					throw new ArgumentOutOfRangeException("value", message);
				}
				this.size = value;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00016958 File Offset: 0x00015D58
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x0001696C File Offset: 0x00015D6C
		[ContentSerializer(Optional = true)]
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

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00016980 File Offset: 0x00015D80
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x00016994 File Offset: 0x00015D94
		[ContentSerializer(Optional = true)]
		public bool UseKerning
		{
			get
			{
				return this.useKerning;
			}
			set
			{
				this.useKerning = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x000169A8 File Offset: 0x00015DA8
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x000169BC File Offset: 0x00015DBC
		public FontDescriptionStyle Style
		{
			get
			{
				return this.style;
			}
			set
			{
				this.style = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x000169D0 File Offset: 0x00015DD0
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x000169E4 File Offset: 0x00015DE4
		[ContentSerializer(Optional = true)]
		public char? DefaultCharacter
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

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x000169F8 File Offset: 0x00015DF8
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x00016A90 File Offset: 0x00015E90
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
		[ContentSerializer(CollectionItemName = "CharacterRegion")]
		internal CharacterRegion[] CharacterRegions
		{
			get
			{
				List<CharacterRegion> list = new List<CharacterRegion>();
				List<char> list2 = new List<char>(this.Characters);
				if (list2.Count == 0)
				{
					return list.ToArray();
				}
				list2.Sort();
				char start = list2[0];
				char c = list2[0];
				for (int i = 1; i < list2.Count; i++)
				{
					if (list2[i] != c + '\u0001')
					{
						list.Add(new CharacterRegion(start, c));
						start = list2[i];
					}
					c = list2[i];
				}
				list.Add(new CharacterRegion(start, c));
				return list.ToArray();
			}
			set
			{
				for (int i = 0; i < value.Length; i++)
				{
					CharacterRegion characterRegion = value[i];
					if (characterRegion.End < characterRegion.Start)
					{
						string message = string.Format(CultureInfo.CurrentCulture, Resources.CharacterRegionStartGreaterThanEnd, new object[]
						{
							characterRegion.Start,
							(int)characterRegion.Start,
							characterRegion.End,
							(int)characterRegion.End
						});
						throw new ArgumentException(message);
					}
					for (char c = characterRegion.Start; c <= characterRegion.End; c += '\u0001')
					{
						this.Characters.Add(c);
					}
				}
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00016B40 File Offset: 0x00015F40
		[ContentSerializerIgnore]
		public ICollection<char> Characters
		{
			get
			{
				return this.characters;
			}
		}

		// Token: 0x04000250 RID: 592
		private string fontName;

		// Token: 0x04000251 RID: 593
		private float size;

		// Token: 0x04000252 RID: 594
		private float spacing;

		// Token: 0x04000253 RID: 595
		private bool useKerning;

		// Token: 0x04000254 RID: 596
		private FontDescriptionStyle style;

		// Token: 0x04000255 RID: 597
		private char? defaultCharacter;

		// Token: 0x04000256 RID: 598
		private CharacterCollection characters = new CharacterCollection();
	}
}
