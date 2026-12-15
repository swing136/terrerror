using System;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x02000159 RID: 345
	[Serializable]
	public struct RendererDetail
	{
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x0003E7B2 File Offset: 0x0003C9B2
		// (set) Token: 0x06001846 RID: 6214 RVA: 0x0003E7BA File Offset: 0x0003C9BA
		public string FriendlyName { get; private set; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001847 RID: 6215 RVA: 0x0003E7C3 File Offset: 0x0003C9C3
		// (set) Token: 0x06001848 RID: 6216 RVA: 0x0003E7CB File Offset: 0x0003C9CB
		public string RendererId { get; private set; }

		// Token: 0x06001849 RID: 6217 RVA: 0x0003E7D4 File Offset: 0x0003C9D4
		internal RendererDetail(string name, string id)
		{
			this = default(RendererDetail);
			this.FriendlyName = name;
			this.RendererId = id;
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x0003E7EC File Offset: 0x0003C9EC
		public override bool Equals(object obj)
		{
			return obj is RendererDetail && this.RendererId.Equals(((RendererDetail)obj).RendererId);
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x0003E81C File Offset: 0x0003CA1C
		public override int GetHashCode()
		{
			return this.RendererId.GetHashCode();
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0003E829 File Offset: 0x0003CA29
		public override string ToString()
		{
			return this.FriendlyName;
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0003E831 File Offset: 0x0003CA31
		public static bool operator ==(RendererDetail left, RendererDetail right)
		{
			return left.RendererId.Equals(right.RendererId);
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x0003E846 File Offset: 0x0003CA46
		public static bool operator !=(RendererDetail left, RendererDetail right)
		{
			return !left.RendererId.Equals(right.RendererId);
		}
	}
}
