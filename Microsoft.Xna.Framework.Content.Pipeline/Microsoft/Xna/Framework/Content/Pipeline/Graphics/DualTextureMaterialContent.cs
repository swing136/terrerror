using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000D6 RID: 214
	public class DualTextureMaterialContent : MaterialContent
	{
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x0001A68C File Offset: 0x00019A8C
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x0001A6A4 File Offset: 0x00019AA4
		[ContentSerializerIgnore]
		public Vector3? DiffuseColor
		{
			get
			{
				return base.GetValueTypeProperty<Vector3>("DiffuseColor");
			}
			set
			{
				base.SetProperty<Vector3?>("DiffuseColor", value);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x0001A6C0 File Offset: 0x00019AC0
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x0001A6D8 File Offset: 0x00019AD8
		[ContentSerializerIgnore]
		public float? Alpha
		{
			get
			{
				return base.GetValueTypeProperty<float>("Alpha");
			}
			set
			{
				base.SetProperty<float?>("Alpha", value);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0001A6F4 File Offset: 0x00019AF4
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x0001A70C File Offset: 0x00019B0C
		[ContentSerializerIgnore]
		public bool? VertexColorEnabled
		{
			get
			{
				return base.GetValueTypeProperty<bool>("VertexColorEnabled");
			}
			set
			{
				base.SetProperty<bool?>("VertexColorEnabled", value);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0001A728 File Offset: 0x00019B28
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x0001A740 File Offset: 0x00019B40
		[ContentSerializerIgnore]
		public ExternalReference<TextureContent> Texture
		{
			get
			{
				return base.GetTexture("Texture");
			}
			set
			{
				base.SetTexture("Texture", value);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0001A75C File Offset: 0x00019B5C
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0001A774 File Offset: 0x00019B74
		[ContentSerializerIgnore]
		public ExternalReference<TextureContent> Texture2
		{
			get
			{
				return base.GetTexture("Texture2");
			}
			set
			{
				base.SetTexture("Texture2", value);
			}
		}

		// Token: 0x04000299 RID: 665
		public const string DiffuseColorKey = "DiffuseColor";

		// Token: 0x0400029A RID: 666
		public const string AlphaKey = "Alpha";

		// Token: 0x0400029B RID: 667
		public const string VertexColorEnabledKey = "VertexColorEnabled";

		// Token: 0x0400029C RID: 668
		public const string TextureKey = "Texture";

		// Token: 0x0400029D RID: 669
		public const string Texture2Key = "Texture2";
	}
}
