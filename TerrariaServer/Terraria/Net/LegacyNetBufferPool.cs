using System;
using System.Collections.Generic;

namespace Terraria.Net
{
	// Token: 0x0200035B RID: 859
	public class LegacyNetBufferPool
	{
		// Token: 0x0600269D RID: 9885 RVA: 0x00540600 File Offset: 0x0053E800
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

		// Token: 0x0600269E RID: 9886 RVA: 0x00540704 File Offset: 0x0053E904
		public static byte[] RequestBuffer(byte[] data, int offset, int size)
		{
			byte[] array = LegacyNetBufferPool.RequestBuffer(size);
			Buffer.BlockCopy(data, offset, array, 0, size);
			return array;
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x00540724 File Offset: 0x0053E924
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

		// Token: 0x060026A0 RID: 9888 RVA: 0x005407A0 File Offset: 0x0053E9A0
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

		// Token: 0x060026A1 RID: 9889 RVA: 0x005408F8 File Offset: 0x0053EAF8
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

		// Token: 0x04001EE2 RID: 7906
		private const int SMALL_BUFFER_SIZE = 256;

		// Token: 0x04001EE3 RID: 7907
		private const int MEDIUM_BUFFER_SIZE = 1024;

		// Token: 0x04001EE4 RID: 7908
		private const int LARGE_BUFFER_SIZE = 16384;

		// Token: 0x04001EE5 RID: 7909
		private static object bufferLock = new object();

		// Token: 0x04001EE6 RID: 7910
		private static Queue<byte[]> _smallBufferQueue = new Queue<byte[]>();

		// Token: 0x04001EE7 RID: 7911
		private static Queue<byte[]> _mediumBufferQueue = new Queue<byte[]>();

		// Token: 0x04001EE8 RID: 7912
		private static Queue<byte[]> _largeBufferQueue = new Queue<byte[]>();

		// Token: 0x04001EE9 RID: 7913
		private static int _smallBufferCount;

		// Token: 0x04001EEA RID: 7914
		private static int _mediumBufferCount;

		// Token: 0x04001EEB RID: 7915
		private static int _largeBufferCount;

		// Token: 0x04001EEC RID: 7916
		private static int _customBufferCount;
	}
}
