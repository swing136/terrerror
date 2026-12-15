using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x0200000F RID: 15
	internal class Compressor : IDisposable
	{
		// Token: 0x06000078 RID: 120 RVA: 0x000011D4 File Offset: 0x000005D4
		public unsafe Compressor(Stream outputStream)
		{
			if (!<Module>.?A0xfe415742.gImportedCompressionMethods)
			{
				<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0xfe415742.CreateCompressionContext), (sbyte*)(&<Module>.??_C@_0BJ@MEKNMIIB@CreateCompressionContext?$AA@));
				<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0xfe415742.DestroyCompressionContext), (sbyte*)(&<Module>.??_C@_0BK@BKGGEKLC@DestroyCompressionContext?$AA@));
				<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0xfe415742.Compress), (sbyte*)(&<Module>.??_C@_08MLCOAOMC@Compress?$AA@));
				<Module>.?A0xfe415742.gImportedCompressionMethods = true;
			}
			void* ptr = calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvCdecl)(), <Module>.?A0xfe415742.CreateCompressionContext);
			this.compressionContext = ptr;
			if (ptr == null)
			{
				throw new InvalidOperationException(Resources.CompressionError);
			}
			this.tempBuffer = new byte[65536];
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00001264 File Offset: 0x00000664
		private unsafe void !Compressor()
		{
			void* ptr = this.compressionContext;
			if (ptr != null)
			{
				calli(System.Void modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Void*), ptr, <Module>.?A0xfe415742.DestroyCompressionContext);
				this.compressionContext = null;
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00001264 File Offset: 0x00000664
		private unsafe void ~Compressor()
		{
			void* ptr = this.compressionContext;
			if (ptr != null)
			{
				calli(System.Void modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Void*), ptr, <Module>.?A0xfe415742.DestroyCompressionContext);
				this.compressionContext = null;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000013AC File Offset: 0x000007AC
		public void Compress(byte[] sourceData, int sourceLength)
		{
			this.CompressWorker(sourceData, sourceLength, false);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000013C8 File Offset: 0x000007C8
		public void FlushOutput()
		{
			this.CompressWorker(null, 0, true);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00001294 File Offset: 0x00000694
		private void CompressWorker(byte[] sourceData, int sourceLength, [MarshalAs(UnmanagedType.U1)] bool flushMode)
		{
			if (sourceLength == 0)
			{
				sourceData = new byte[1];
			}
			ref byte byte& = ref sourceData[0];
			ref byte byte&2 = ref this.tempBuffer[0];
			int num = 0;
			while (flushMode || num < sourceLength)
			{
				uint num2 = sourceLength - num;
				uint num3 = this.tempBuffer.Length;
				if (calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Void*,System.Void*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)*,System.Void*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)*), this.compressionContext, ref byte&2, ref num3, ref byte& + num, ref num2, <Module>.?A0xfe415742.Compress) < 0)
				{
					throw new InvalidOperationException(Resources.CompressionError);
				}
				if (num3 > 0)
				{
					this.outputStream.Write(this.tempBuffer, 0, num3);
					if (flushMode)
					{
						continue;
					}
				}
				else if (flushMode)
				{
					break;
				}
				num = num2 + num;
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000132C File Offset: 0x0000072C
		[HandleProcessCorruptedStateExceptions]
		protected unsafe virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			if (A_1)
			{
				void* ptr = this.compressionContext;
				if (ptr != null)
				{
					calli(System.Void modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Void*), ptr, <Module>.?A0xfe415742.DestroyCompressionContext);
					this.compressionContext = null;
				}
			}
			else
			{
				try
				{
					this.!Compressor();
				}
				finally
				{
					base.Finalize();
				}
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000013E4 File Offset: 0x000007E4
		public sealed void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00001390 File Offset: 0x00000790
		protected override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x04000076 RID: 118
		private Stream outputStream = outputStream;

		// Token: 0x04000077 RID: 119
		private unsafe void* compressionContext = null;

		// Token: 0x04000078 RID: 120
		private byte[] tempBuffer;
	}
}
