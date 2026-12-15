using System;
using System.Runtime.Serialization;

namespace <CrtImplementationDetails>
{
	// Token: 0x02000062 RID: 98
	[Serializable]
	internal class ModuleLoadException : Exception
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x0000B3BC File Offset: 0x0000A7BC
		protected ModuleLoadException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000B3A0 File Offset: 0x0000A7A0
		public ModuleLoadException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000B384 File Offset: 0x0000A784
		public ModuleLoadException(string message) : base(message)
		{
		}

		// Token: 0x04000115 RID: 277
		public const string Nested = "A nested exception occurred after the primary exception that caused the C++ module to fail to load.\n";
	}
}
