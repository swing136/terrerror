using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000D8 RID: 216
	public class SkinnedMaterialContent : MaterialContent
	{
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0001A958 File Offset: 0x00019D58
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0001A970 File Offset: 0x00019D70
		[ContentSerializerIgnore]
		public int? WeightsPerVertex
		{
			get
			{
				return base.GetValueTypeProperty<int>("WeightsPerVertex");
			}
			set
			{
				base.SetProperty<int?>("WeightsPerVertex", value);
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0001A98C File Offset: 0x00019D8C
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x0001A9A4 File Offset: 0x00019DA4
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

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0001A9C0 File Offset: 0x00019DC0
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x0001A9D8 File Offset: 0x00019DD8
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

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0001A9F4 File Offset: 0x00019DF4
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x0001AA0C File Offset: 0x00019E0C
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

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x0001AA28 File Offset: 0x00019E28
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x0001AA40 File Offset: 0x00019E40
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

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x0001AA5C File Offset: 0x00019E5C
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x0001AA74 File Offset: 0x00019E74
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

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0001AA90 File Offset: 0x00019E90
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x0001AAA8 File Offset: 0x00019EA8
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

		// Token: 0x040002A6 RID: 678
		public const string WeightsPerVertexKey = "WeightsPerVertex";

		// Token: 0x040002A7 RID: 679
		public const string DiffuseColorKey = "DiffuseColor";

		// Token: 0x040002A8 RID: 680
		public const string SpecularColorKey = "SpecularColor";

		// Token: 0x040002A9 RID: 681
		public const string EmissiveColorKey = "EmissiveColor";

		// Token: 0x040002AA RID: 682
		public const string SpecularPowerKey = "SpecularPower";

		// Token: 0x040002AB RID: 683
		public const string AlphaKey = "Alpha";

		// Token: 0x040002AC RID: 684
		public const string TextureKey = "Texture";
	}
}
