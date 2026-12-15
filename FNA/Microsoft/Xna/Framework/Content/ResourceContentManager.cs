using System;
using System.IO;
using System.Resources;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200014A RID: 330
	public class ResourceContentManager : ContentManager
	{
		// Token: 0x060017CA RID: 6090 RVA: 0x0003CB0C File Offset: 0x0003AD0C
		public ResourceContentManager(IServiceProvider servicesProvider, ResourceManager resource) : base(servicesProvider)
		{
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			this.resource = resource;
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x0003CB2C File Offset: 0x0003AD2C
		protected override Stream OpenStream(string assetName)
		{
			object @object = this.resource.GetObject(assetName);
			if (@object == null)
			{
				throw new ContentLoadException("Resource not found");
			}
			byte[] array = @object as byte[];
			if (array == null)
			{
				throw new ContentLoadException("Resource is not in binary format");
			}
			return new MemoryStream(array, 0, array.Length, true, true);
		}

		// Token: 0x04000AE7 RID: 2791
		private ResourceManager resource;
	}
}
