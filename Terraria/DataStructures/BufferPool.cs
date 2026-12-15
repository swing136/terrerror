using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD9 RID: 2777
	public static class BufferPool
	{
		// Token: 0x0600502D RID: 20525 RVA: 0x006D80EC File Offset: 0x006D62EC
		public static CachedBuffer Request(int size)
		{
			object obj = BufferPool.bufferLock;
			CachedBuffer result;
			lock (obj)
			{
				if (size <= 32)
				{
					if (BufferPool.SmallBufferQueue.Count == 0)
					{
						result = new CachedBuffer(new byte[32]);
					}
					else
					{
						result = BufferPool.SmallBufferQueue.Dequeue().Activate();
					}
				}
				else if (size <= 256)
				{
					if (BufferPool.MediumBufferQueue.Count == 0)
					{
						result = new CachedBuffer(new byte[256]);
					}
					else
					{
						result = BufferPool.MediumBufferQueue.Dequeue().Activate();
					}
				}
				else if (size <= 16384)
				{
					if (BufferPool.LargeBufferQueue.Count == 0)
					{
						result = new CachedBuffer(new byte[16384]);
					}
					else
					{
						result = BufferPool.LargeBufferQueue.Dequeue().Activate();
					}
				}
				else if (size <= 65536)
				{
					if (BufferPool.HugeBufferQueue.Count == 0)
					{
						result = new CachedBuffer(new byte[65536]);
					}
					else
					{
						result = BufferPool.HugeBufferQueue.Dequeue().Activate();
					}
				}
				else
				{
					result = new CachedBuffer(new byte[size]);
				}
			}
			return result;
		}

		// Token: 0x0600502E RID: 20526 RVA: 0x006D8218 File Offset: 0x006D6418
		public static CachedBuffer Request(byte[] data, int offset, int size)
		{
			CachedBuffer cachedBuffer = BufferPool.Request(size);
			Buffer.BlockCopy(data, offset, cachedBuffer.Data, 0, size);
			return cachedBuffer;
		}

		// Token: 0x0600502F RID: 20527 RVA: 0x006D823C File Offset: 0x006D643C
		public static void Recycle(CachedBuffer buffer)
		{
			int length = buffer.Length;
			object obj = BufferPool.bufferLock;
			lock (obj)
			{
				if (length <= 32)
				{
					BufferPool.SmallBufferQueue.Enqueue(buffer);
				}
				else if (length <= 256)
				{
					BufferPool.MediumBufferQueue.Enqueue(buffer);
				}
				else if (length <= 16384)
				{
					BufferPool.LargeBufferQueue.Enqueue(buffer);
				}
				else if (length <= 65536)
				{
					BufferPool.HugeBufferQueue.Enqueue(buffer);
				}
			}
		}

		// Token: 0x06005030 RID: 20528 RVA: 0x006D82CC File Offset: 0x006D64CC
		public static void PrintBufferSizes()
		{
			object obj = BufferPool.bufferLock;
			lock (obj)
			{
				Console.WriteLine("SmallBufferQueue.Count: " + BufferPool.SmallBufferQueue.Count);
				Console.WriteLine("MediumBufferQueue.Count: " + BufferPool.MediumBufferQueue.Count);
				Console.WriteLine("LargeBufferQueue.Count: " + BufferPool.LargeBufferQueue.Count);
				Console.WriteLine("HugeBufferQueue.Count: " + BufferPool.HugeBufferQueue.Count);
				Console.WriteLine("");
			}
		}

		// Token: 0x0400776B RID: 30571
		private const int SMALL_BUFFER_SIZE = 32;

		// Token: 0x0400776C RID: 30572
		private const int MEDIUM_BUFFER_SIZE = 256;

		// Token: 0x0400776D RID: 30573
		private const int LARGE_BUFFER_SIZE = 16384;

		// Token: 0x0400776E RID: 30574
		private const int HUGE_BUFFER_SIZE = 65536;

		// Token: 0x0400776F RID: 30575
		private static object bufferLock = new object();

		// Token: 0x04007770 RID: 30576
		private static Queue<CachedBuffer> SmallBufferQueue = new Queue<CachedBuffer>();

		// Token: 0x04007771 RID: 30577
		private static Queue<CachedBuffer> MediumBufferQueue = new Queue<CachedBuffer>();

		// Token: 0x04007772 RID: 30578
		private static Queue<CachedBuffer> LargeBufferQueue = new Queue<CachedBuffer>();

		// Token: 0x04007773 RID: 30579
		private static Queue<CachedBuffer> HugeBufferQueue = new Queue<CachedBuffer>();
	}
}
