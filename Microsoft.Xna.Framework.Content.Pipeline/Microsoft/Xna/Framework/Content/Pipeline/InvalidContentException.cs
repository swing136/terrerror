using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001AF RID: 431
	[Serializable]
	public class InvalidContentException : Exception
	{
		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x0002D748 File Offset: 0x0002CB48
		// (set) Token: 0x06000948 RID: 2376 RVA: 0x0002D75C File Offset: 0x0002CB5C
		public ContentIdentity ContentIdentity
		{
			get
			{
				return this.contentIdentity;
			}
			set
			{
				this.contentIdentity = value;
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0002D770 File Offset: 0x0002CB70
		public InvalidContentException()
		{
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0002D784 File Offset: 0x0002CB84
		public InvalidContentException(string message) : base(message)
		{
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0002D798 File Offset: 0x0002CB98
		public InvalidContentException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0002D7B0 File Offset: 0x0002CBB0
		public InvalidContentException(string message, ContentIdentity contentIdentity) : base(message)
		{
			this.contentIdentity = contentIdentity;
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0002D7CC File Offset: 0x0002CBCC
		public InvalidContentException(string message, ContentIdentity contentIdentity, Exception innerException) : base(message, innerException)
		{
			this.contentIdentity = contentIdentity;
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0002D7E8 File Offset: 0x0002CBE8
		protected InvalidContentException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			this.contentIdentity = (ContentIdentity)serializationInfo.GetValue("ContentIdentity", typeof(ContentIdentity));
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0002D82C File Offset: 0x0002CC2C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("ContentIdentity", this.contentIdentity, typeof(ContentIdentity));
		}

		// Token: 0x040003DD RID: 989
		private ContentIdentity contentIdentity;
	}
}
