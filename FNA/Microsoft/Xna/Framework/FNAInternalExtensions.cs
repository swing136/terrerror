using System;
using System.IO;
using System.Reflection;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000037 RID: 55
	internal static class FNAInternalExtensions
	{
		// Token: 0x06000D52 RID: 3410 RVA: 0x0001AE18 File Offset: 0x00019018
		internal static bool TryGetBuffer(this MemoryStream stream, out byte[] buffer)
		{
			if (!(FNAInternalExtensions.f_MemoryStream_Public != null))
			{
				bool result;
				try
				{
					buffer = stream.GetBuffer();
					result = true;
				}
				catch (UnauthorizedAccessException)
				{
					buffer = null;
					result = false;
				}
				return result;
			}
			if ((bool)FNAInternalExtensions.f_MemoryStream_Public.GetValue(stream))
			{
				buffer = stream.GetBuffer();
				return true;
			}
			buffer = null;
			return false;
		}

		// Token: 0x040005BF RID: 1471
		private static readonly FieldInfo f_MemoryStream_Public = typeof(MemoryStream).GetField("_exposable", BindingFlags.Instance | BindingFlags.NonPublic) ?? typeof(MemoryStream).GetField("allowGetBuffer", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
