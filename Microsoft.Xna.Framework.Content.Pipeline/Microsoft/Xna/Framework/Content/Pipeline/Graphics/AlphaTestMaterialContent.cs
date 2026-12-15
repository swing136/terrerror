using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000D5 RID: 213
	public class AlphaTestMaterialContent : MaterialContent
	{
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0001A540 File Offset: 0x00019940
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0001A558 File Offset: 0x00019958
		[ContentSerializerIgnore]
		public CompareFunction? AlphaFunction
		{
			get
			{
				return base.GetValueTypeProperty<CompareFunction>("AlphaFunction");
			}
			set
			{
				base.SetProperty<CompareFunction?>("AlphaFunction", value);
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x0001A574 File Offset: 0x00019974
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x0001A58C File Offset: 0x0001998C
		[ContentSerializerIgnore]
		public int? ReferenceAlpha
		{
			get
			{
				return base.GetValueTypeProperty<int>("ReferenceAlpha");
			}
			set
			{
				base.SetProperty<int?>("ReferenceAlpha", value);
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0001A5A8 File Offset: 0x000199A8
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0001A5C0 File Offset: 0x000199C0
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

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0001A5DC File Offset: 0x000199DC
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x0001A5F4 File Offset: 0x000199F4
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

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0001A610 File Offset: 0x00019A10
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0001A628 File Offset: 0x00019A28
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

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0001A644 File Offset: 0x00019A44
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0001A65C File Offset: 0x00019A5C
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

		// Token: 0x04000293 RID: 659
		public const string AlphaFunctionKey = "AlphaFunction";

		// Token: 0x04000294 RID: 660
		public const string ReferenceAlphaKey = "ReferenceAlpha";

		// Token: 0x04000295 RID: 661
		public const string DiffuseColorKey = "DiffuseColor";

		// Token: 0x04000296 RID: 662
		public const string AlphaKey = "Alpha";

		// Token: 0x04000297 RID: 663
		public const string VertexColorEnabledKey = "VertexColorEnabled";

		// Token: 0x04000298 RID: 664
		public const string TextureKey = "Texture";
	}
}
