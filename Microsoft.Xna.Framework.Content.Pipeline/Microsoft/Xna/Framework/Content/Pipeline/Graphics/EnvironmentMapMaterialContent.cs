using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000D7 RID: 215
	public class EnvironmentMapMaterialContent : MaterialContent
	{
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0001A7A4 File Offset: 0x00019BA4
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0001A7BC File Offset: 0x00019BBC
		[ContentSerializerIgnore]
		public float? EnvironmentMapAmount
		{
			get
			{
				return base.GetValueTypeProperty<float>("EnvironmentMapAmount");
			}
			set
			{
				base.SetProperty<float?>("EnvironmentMapAmount", value);
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0001A7D8 File Offset: 0x00019BD8
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0001A7F0 File Offset: 0x00019BF0
		[ContentSerializerIgnore]
		public Vector3? EnvironmentMapSpecular
		{
			get
			{
				return base.GetValueTypeProperty<Vector3>("EnvironmentMapSpecular");
			}
			set
			{
				base.SetProperty<Vector3?>("EnvironmentMapSpecular", value);
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0001A80C File Offset: 0x00019C0C
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0001A824 File Offset: 0x00019C24
		[ContentSerializerIgnore]
		public float? FresnelFactor
		{
			get
			{
				return base.GetValueTypeProperty<float>("FresnelFactor");
			}
			set
			{
				base.SetProperty<float?>("FresnelFactor", value);
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001A840 File Offset: 0x00019C40
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0001A858 File Offset: 0x00019C58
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

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001A874 File Offset: 0x00019C74
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0001A88C File Offset: 0x00019C8C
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

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001A8A8 File Offset: 0x00019CA8
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0001A8C0 File Offset: 0x00019CC0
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

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001A8DC File Offset: 0x00019CDC
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x0001A8F4 File Offset: 0x00019CF4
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

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x0001A910 File Offset: 0x00019D10
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x0001A928 File Offset: 0x00019D28
		[ContentSerializerIgnore]
		public ExternalReference<TextureContent> EnvironmentMap
		{
			get
			{
				return base.GetTexture("EnvironmentMap");
			}
			set
			{
				base.SetTexture("EnvironmentMap", value);
			}
		}

		// Token: 0x0400029E RID: 670
		public const string EnvironmentMapAmountKey = "EnvironmentMapAmount";

		// Token: 0x0400029F RID: 671
		public const string EnvironmentMapSpecularKey = "EnvironmentMapSpecular";

		// Token: 0x040002A0 RID: 672
		public const string FresnelFactorKey = "FresnelFactor";

		// Token: 0x040002A1 RID: 673
		public const string DiffuseColorKey = "DiffuseColor";

		// Token: 0x040002A2 RID: 674
		public const string EmissiveColorKey = "EmissiveColor";

		// Token: 0x040002A3 RID: 675
		public const string AlphaKey = "Alpha";

		// Token: 0x040002A4 RID: 676
		public const string TextureKey = "Texture";

		// Token: 0x040002A5 RID: 677
		public const string EnvironmentMapKey = "EnvironmentMap";
	}
}
