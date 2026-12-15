using System;
using System.Collections.Generic;

namespace Terraria.Net
{
	// Token: 0x02000380 RID: 896
	public class LegacyNetBufferPool
	{
		// Token: 0x060028A9 RID: 10409 RVA: 0x0055CB54 File Offset: 0x0055AD54
		public static byte[] RequestBuffer(int size)
		{
			object obj = LegacyNetBufferPool.bufferLock;
			byte[] result;
			lock (obj)
			{
				if (size <= 256)
				{
					if (LegacyNetBufferPool._smallBufferQueue.Count == 0)
					{
						LegacyNetBufferPool._smallBufferCount++;
						result = new byte[256];
					}
					else
					{
						result = LegacyNetBufferPool._smallBufferQueue.Dequeue();
					}
				}
				else if (size <= 1024)
				{
					if (LegacyNetBufferPool._mediumBufferQueue.Count == 0)
					{
						LegacyNetBufferPool._mediumBufferCount++;
						result = new byte[1024];
					}
					else
					{
						result = LegacyNetBufferPool._mediumBufferQueue.Dequeue();
					}
				}
				else if (size <= 16384)
				{
					if (LegacyNetBufferPool._largeBufferQueue.Count == 0)
					{
						LegacyNetBufferPool._largeBufferCount++;
						result = new byte[16384];
					}
					else
					{
						result = LegacyNetBufferPool._largeBufferQueue.Dequeue();
					}
				}
				else
				{
					LegacyNetBufferPool._customBufferCount++;
					result = new byte[size];
				}
			}
			return result;
		}

		// Token: 0x060028AA RID: 10410 RVA: 0x0055CC58 File Offset: 0x0055AE58
		public static byte[] RequestBuffer(byte[] data, int offset, int size)
		{
			byte[] array = LegacyNetBufferPool.RequestBuffer(size);
			Buffer.BlockCopy(data, offset, array, 0, size);
			return array;
		}

		// Token: 0x060028AB RID: 10411 RVA: 0x0055CC78 File Offset: 0x0055AE78
		public static void ReturnBuffer(byte[] buffer)
		{
			int num = buffer.Length;
			object obj = LegacyNetBufferPool.bufferLock;
			lock (obj)
			{
				if (num <= 256)
				{
					LegacyNetBufferPool._smallBufferQueue.Enqueue(buffer);
				}
				else if (num <= 1024)
				{
					LegacyNetBufferPool._mediumBufferQueue.Enqueue(buffer);
				}
				else if (num <= 16384)
				{
					LegacyNetBufferPool._largeBufferQueue.Enqueue(buffer);
				}
			}
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x0055CCF4 File Offset: 0x0055AEF4
		public static void DisplayBufferSizes()
		{
			object obj = LegacyNetBufferPool.bufferLock;
			lock (obj)
			{
				Main.NewText(string.Concat(new object[]
				{
					"Small Buffers:  ",
					LegacyNetBufferPool._smallBufferQueue.Count,
					" queued of ",
					LegacyNetBufferPool._smallBufferCount
				}), byte.MaxValue, byte.MaxValue, byte.MaxValue);
				Main.NewText(string.Concat(new object[]
				{
					"Medium Buffers: ",
					LegacyNetBufferPool._mediumBufferQueue.Count,
					" queued of ",
					LegacyNetBufferPool._mediumBufferCount
				}), byte.MaxValue, byte.MaxValue, byte.MaxValue);
				Main.NewText(string.Concat(new object[]
				{
					"Large Buffers:  ",
					LegacyNetBufferPool._largeBufferQueue.Count,
					" queued of ",
					LegacyNetBufferPool._largeBufferCount
				}), byte.MaxValue, byte.MaxValue, byte.MaxValue);
				Main.NewText("Custom Buffers: 0 queued of " + LegacyNetBufferPool._customBufferCount, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x060028AD RID: 10413 RVA: 0x0055CE4C File Offset: 0x0055B04C
		public static void PrintBufferSizes()
		{
			object obj = LegacyNetBufferPool.bufferLock;
			lock (obj)
			{
				Console.WriteLine(string.Concat(new object[]
				{
					"Small Buffers:  ",
					LegacyNetBufferPool._smallBufferQueue.Count,
					" queued of ",
					LegacyNetBufferPool._smallBufferCount
				}));
				Console.WriteLine(string.Concat(new object[]
				{
					"Medium Buffers: ",
					LegacyNetBufferPool._mediumBufferQueue.Count,
					" queued of ",
					LegacyNetBufferPool._mediumBufferCount
				}));
				Console.WriteLine(string.Concat(new object[]
				{
					"Large Buffers:  ",
					LegacyNetBufferPool._largeBufferQueue.Count,
					" queued of ",
					LegacyNetBufferPool._largeBufferCount
				}));
				Console.WriteLine("Custom Buffers: 0 queued of " + LegacyNetBufferPool._customBufferCount);
				Console.WriteLine("");
			}
		}

		// Token: 0x0400204A RID: 8266
		private const int SMALL_BUFFER_SIZE = 256;

		// Token: 0x0400204B RID: 8267
		private const int MEDIUM_BUFFER_SIZE = 1024;

		// Token: 0x0400204C RID: 8268
		private const int LARGE_BUFFER_SIZE = 16384;

		// Token: 0x0400204D RID: 8269
		private static object bufferLock = new object();

		// Token: 0x0400204E RID: 8270
		private static Queue<byte[]> _smallBufferQueue = new Queue<byte[]>();

		// Token: 0x0400204F RID: 8271
		private static Queue<byte[]> _mediumBufferQueue = new Queue<byte[]>();

		// Token: 0x04002050 RID: 8272
		private static Queue<byte[]> _largeBufferQueue = new Queue<byte[]>();

		// Token: 0x04002051 RID: 8273
		private static int _smallBufferCount;

		// Token: 0x04002052 RID: 8274
		private static int _mediumBufferCount;

		// Token: 0x04002053 RID: 8275
		private static int _largeBufferCount;

		// Token: 0x04002054 RID: 8276
		private static int _customBufferCount;
	}
}
