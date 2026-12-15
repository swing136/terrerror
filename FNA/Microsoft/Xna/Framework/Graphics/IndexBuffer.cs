using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000D2 RID: 210
	public class IndexBuffer : GraphicsResource
	{
		// Token: 0x1700032C RID: 812
		// (get) Token: 0x0600153E RID: 5438 RVA: 0x00034875 File Offset: 0x00032A75
		// (set) Token: 0x0600153F RID: 5439 RVA: 0x0003487D File Offset: 0x00032A7D
		public BufferUsage BufferUsage { get; private set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06001540 RID: 5440 RVA: 0x00034886 File Offset: 0x00032A86
		// (set) Token: 0x06001541 RID: 5441 RVA: 0x0003488E File Offset: 0x00032A8E
		public int IndexCount { get; private set; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06001542 RID: 5442 RVA: 0x00034897 File Offset: 0x00032A97
		// (set) Token: 0x06001543 RID: 5443 RVA: 0x0003489F File Offset: 0x00032A9F
		public IndexElementSize IndexElementSize { get; private set; }

		// Token: 0x06001544 RID: 5444 RVA: 0x000348A8 File Offset: 0x00032AA8
		public IndexBuffer(GraphicsDevice graphicsDevice, IndexElementSize indexElementSize, int indexCount, BufferUsage bufferUsage) : this(graphicsDevice, indexElementSize, indexCount, bufferUsage, false)
		{
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x000348B6 File Offset: 0x00032AB6
		public IndexBuffer(GraphicsDevice graphicsDevice, Type indexType, int indexCount, BufferUsage usage) : this(graphicsDevice, IndexBuffer.SizeForType(graphicsDevice, indexType), indexCount, usage, false)
		{
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x000348CA File Offset: 0x00032ACA
		protected IndexBuffer(GraphicsDevice graphicsDevice, Type indexType, int indexCount, BufferUsage usage, bool dynamic) : this(graphicsDevice, IndexBuffer.SizeForType(graphicsDevice, indexType), indexCount, usage, dynamic)
		{
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x000348E0 File Offset: 0x00032AE0
		protected IndexBuffer(GraphicsDevice graphicsDevice, IndexElementSize indexElementSize, int indexCount, BufferUsage usage, bool dynamic)
		{
			if (graphicsDevice == null)
			{
				throw new ArgumentNullException("graphicsDevice");
			}
			base.GraphicsDevice = graphicsDevice;
			this.IndexElementSize = indexElementSize;
			this.IndexCount = indexCount;
			this.BufferUsage = usage;
			int num = (indexElementSize == IndexElementSize.ThirtyTwoBits) ? 4 : 2;
			this.buffer = FNA3D.FNA3D_GenIndexBuffer(base.GraphicsDevice.GLDevice, (dynamic > false) ? 1 : 0, usage, this.IndexCount * num);
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x00034950 File Offset: 0x00032B50
		protected override void Dispose(bool disposing)
		{
			if (!base.IsDisposed)
			{
				IntPtr value = Interlocked.Exchange(ref this.buffer, IntPtr.Zero);
				if (value != IntPtr.Zero)
				{
					FNA3D.FNA3D_AddDisposeIndexBuffer(base.GraphicsDevice.GLDevice, value);
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x0003499B File Offset: 0x00032B9B
		public void GetData<T>(T[] data) where T : struct
		{
			this.GetData<T>(0, data, 0, data.Length);
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x000349A9 File Offset: 0x00032BA9
		public void GetData<T>(T[] data, int startIndex, int elementCount) where T : struct
		{
			this.GetData<T>(0, data, startIndex, elementCount);
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x000349B8 File Offset: 0x00032BB8
		public void GetData<T>(int offsetInBytes, T[] data, int startIndex, int elementCount) where T : struct
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (data.Length < startIndex + elementCount)
			{
				throw new InvalidOperationException("The array specified in the data parameter is not the correct size for the amount of data requested.");
			}
			if (this.BufferUsage == BufferUsage.WriteOnly)
			{
				throw new NotSupportedException("This IndexBuffer was created with a usage type of BufferUsage.WriteOnly. Calling GetData on a resource that was created with BufferUsage.WriteOnly is not supported.");
			}
			int num = MarshalHelper.SizeOf<T>();
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_GetIndexBufferData(base.GraphicsDevice.GLDevice, this.buffer, offsetInBytes, gchandle.AddrOfPinnedObject() + startIndex * num, elementCount * num);
			gchandle.Free();
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x00034A3C File Offset: 0x00032C3C
		public void SetData<T>(T[] data) where T : struct
		{
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_SetIndexBufferData(base.GraphicsDevice.GLDevice, this.buffer, 0, gchandle.AddrOfPinnedObject(), data.Length * MarshalHelper.SizeOf<T>(), SetDataOptions.None);
			gchandle.Free();
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x00034A80 File Offset: 0x00032C80
		public void SetData<T>(T[] data, int startIndex, int elementCount) where T : struct
		{
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_SetIndexBufferData(base.GraphicsDevice.GLDevice, this.buffer, 0, gchandle.AddrOfPinnedObject() + startIndex * MarshalHelper.SizeOf<T>(), elementCount * MarshalHelper.SizeOf<T>(), SetDataOptions.None);
			gchandle.Free();
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x00034AD0 File Offset: 0x00032CD0
		public void SetData<T>(int offsetInBytes, T[] data, int startIndex, int elementCount) where T : struct
		{
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_SetIndexBufferData(base.GraphicsDevice.GLDevice, this.buffer, offsetInBytes, gchandle.AddrOfPinnedObject() + startIndex * MarshalHelper.SizeOf<T>(), elementCount * MarshalHelper.SizeOf<T>(), SetDataOptions.None);
			gchandle.Free();
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x00034B1F File Offset: 0x00032D1F
		public void SetDataPointerEXT(int offsetInBytes, IntPtr data, int dataLength, SetDataOptions options)
		{
			FNA3D.FNA3D_SetIndexBufferData(base.GraphicsDevice.GLDevice, this.buffer, offsetInBytes, data, dataLength, options);
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x00034B3C File Offset: 0x00032D3C
		[Conditional("DEBUG")]
		internal void ErrorCheck<T>(T[] data, int startIndex, int elementCount) where T : struct
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (data.Length < startIndex + elementCount)
			{
				throw new InvalidOperationException("The array specified in the data parameter is not the correct size for the amount of data requested.");
			}
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x00034B5F File Offset: 0x00032D5F
		protected internal override void GraphicsDeviceResetting()
		{
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x00034B64 File Offset: 0x00032D64
		private static IndexElementSize SizeForType(GraphicsDevice graphicsDevice, Type type)
		{
			int num = Marshal.SizeOf(type);
			if (num == 2)
			{
				return IndexElementSize.SixteenBits;
			}
			if (num == 4)
			{
				return IndexElementSize.ThirtyTwoBits;
			}
			throw new ArgumentOutOfRangeException("type", "Index buffers can only be created for types that are sixteen or thirty two bits in length");
		}

		// Token: 0x04000A4C RID: 2636
		internal IntPtr buffer;
	}
}
