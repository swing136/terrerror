using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Open.Nat
{
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class MappingException : Exception
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002C17 File Offset: 0x00000E17
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002C1F File Offset: 0x00000E1F
		public int ErrorCode { get; private set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002C28 File Offset: 0x00000E28
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002C30 File Offset: 0x00000E30
		public string ErrorText { get; private set; }

		// Token: 0x06000043 RID: 67 RVA: 0x00002C39 File Offset: 0x00000E39
		internal MappingException()
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002C41 File Offset: 0x00000E41
		internal MappingException(string message) : base(message)
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002C4A File Offset: 0x00000E4A
		internal MappingException(int errorCode, string errorText) : base(string.Format("Error {0}: {1}", errorCode, errorText))
		{
			this.ErrorCode = errorCode;
			this.ErrorText = errorText;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002C71 File Offset: 0x00000E71
		internal MappingException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002C7B File Offset: 0x00000E7B
		protected MappingException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002C85 File Offset: 0x00000E85
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.ErrorCode = info.GetInt32("errorCode");
			this.ErrorText = info.GetString("errorText");
			base.GetObjectData(info, context);
		}
	}
}
