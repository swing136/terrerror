using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000D4 RID: 212
	public class BasicMaterialContent : MaterialContent
	{
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0001A3C0 File Offset: 0x000197C0
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x0001A3D8 File Offset: 0x000197D8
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

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0001A3F4 File Offset: 0x000197F4
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x0001A40C File Offset: 0x0001980C
		[ContentSerializerIgnore]
		public Vector3? SpecularColor
		{
			get
			{
				return base.GetValueTypeProperty<Vector3>("SpecularColor");
			}
			set
			{
				base.SetProperty<Vector3?>("SpecularColor", value);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0001A428 File Offset: 0x00019828
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x0001A440 File Offset: 0x00019840
		[ContentSerializerIgnore]
		public Vector3? EmissiveColor
		{
			get
			{
				return base.GetValueTypeProperty<Vector3>("EmissiveColor");
			}
			set
			{
				base.SetProperty<Vector3?>("EmissiveColor", value);
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0001A45C File Offset: 0x0001985C
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x0001A474 File Offset: 0x00019874
		[ContentSerializerIgnore]
		public float? SpecularPower
		{
			get
			{
				return base.GetValueTypeProperty<float>("SpecularPower");
			}
			set
			{
				base.SetProperty<float?>("SpecularPower", value);
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001A490 File Offset: 0x00019890
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x0001A4A8 File Offset: 0x000198A8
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

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001A4C4 File Offset: 0x000198C4
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0001A4DC File Offset: 0x000198DC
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

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0001A4F8 File Offset: 0x000198F8
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x0001A510 File Offset: 0x00019910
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

		// Token: 0x0400028C RID: 652
		public const string DiffuseColorKey = "DiffuseColor";

		// Token: 0x0400028D RID: 653
		public const string SpecularColorKey = "SpecularColor";

		// Token: 0x0400028E RID: 654
		public const string EmissiveColorKey = "EmissiveColor";

		// Token: 0x0400028F RID: 655
		public const string SpecularPowerKey = "SpecularPower";

		// Token: 0x04000290 RID: 656
		public const string AlphaKey = "Alpha";

		// Token: 0x04000291 RID: 657
		public const string VertexColorEnabledKey = "VertexColorEnabled";

		// Token: 0x04000292 RID: 658
		public const string TextureKey = "Texture";
	}
}
