using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000D3 RID: 211
	public class MaterialContent : ContentItem
	{
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0001A298 File Offset: 0x00019698
		[ContentSerializer(Optional = true)]
		public TextureReferenceDictionary Textures
		{
			get
			{
				return this.textures;
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001A2AC File Offset: 0x000196AC
		protected void SetProperty<T>(string key, T value)
		{
			if (value == null)
			{
				base.OpaqueData.Remove(key);
				return;
			}
			base.OpaqueData[key] = value;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001A2E4 File Offset: 0x000196E4
		protected void SetTexture(string key, ExternalReference<TextureContent> value)
		{
			if (value == null)
			{
				this.Textures.Remove(key);
				return;
			}
			this.Textures[key] = value;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001A310 File Offset: 0x00019710
		protected T? GetValueTypeProperty<T>(string key) where T : struct
		{
			object obj;
			if (base.OpaqueData.TryGetValue(key, out obj) && obj is T)
			{
				return (T?)obj;
			}
			return null;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001A348 File Offset: 0x00019748
		protected T GetReferenceTypeProperty<T>(string key) where T : class
		{
			object obj;
			if (base.OpaqueData.TryGetValue(key, out obj) && obj is T)
			{
				return (T)((object)obj);
			}
			return default(T);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0001A380 File Offset: 0x00019780
		protected ExternalReference<TextureContent> GetTexture(string key)
		{
			ExternalReference<TextureContent> result;
			if (this.Textures.TryGetValue(key, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x0400028B RID: 651
		private TextureReferenceDictionary textures = new TextureReferenceDictionary();
	}
}
