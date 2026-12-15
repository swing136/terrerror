using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000013 RID: 19
	internal abstract class CompilerIncludeHandler : IDisposable
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00001404 File Offset: 0x00000804
		public CompilerIncludeHandler()
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000141C File Offset: 0x0000081C
		private void !CompilerIncludeHandler()
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00001430 File Offset: 0x00000830
		private void ~CompilerIncludeHandler()
		{
		}

		// Token: 0x06000084 RID: 132
		public abstract Stream Open(string filename);

		// Token: 0x06000085 RID: 133 RVA: 0x0000153C File Offset: 0x0000093C
		internal unsafe int OpenInternal(sbyte* filename, void** ppData, uint* pBytes)
		{
			string filename2 = Marshal.PtrToStringAnsi((IntPtr)((void*)filename));
			byte* ptr = null;
			int result;
			try
			{
				Stream stream = this.Open(filename2);
				if (stream == null)
				{
					return -2147467259;
				}
				try
				{
					int num = (int)(stream.Length - stream.Position);
					byte[] array = new byte[num];
					stream.Read(array, 0, num);
					byte* ptr2 = <Module>.@new((uint)num);
					ptr = ptr2;
					if (ptr2 == null)
					{
						return -2147024882;
					}
					IntPtr destination = (IntPtr)((void*)ptr2);
					Marshal.Copy(array, 0, destination, num);
					*(int*)ppData = ptr2;
					*pBytes = (uint)num;
					return 0;
				}
				finally
				{
					stream.Close();
				}
			}
			catch (Exception)
			{
				if (ptr != null)
				{
					<Module>.delete((void*)ptr);
				}
				result = -2147467259;
			}
			return result;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00001444 File Offset: 0x00000844
		[HandleProcessCorruptedStateExceptions]
		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			if (!A_1)
			{
				try
				{
				}
				finally
				{
					base.Finalize();
				}
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00001B18 File Offset: 0x00000F18
		public sealed void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00001484 File Offset: 0x00000884
		protected override void Finalize()
		{
			this.Dispose(false);
		}
	}
}
