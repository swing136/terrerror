using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000D5 RID: 213
	public class VertexBuffer : GraphicsResource
	{
		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x00034B93 File Offset: 0x00032D93
		// (set) Token: 0x06001555 RID: 5461 RVA: 0x00034B9B File Offset: 0x00032D9B
		public BufferUsage BufferUsage { get; private set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x00034BA4 File Offset: 0x00032DA4
		// (set) Token: 0x06001557 RID: 5463 RVA: 0x00034BAC File Offset: 0x00032DAC
		public int VertexCount { get; private set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x00034BB5 File Offset: 0x00032DB5
		// (set) Token: 0x06001559 RID: 5465 RVA: 0x00034BBD File Offset: 0x00032DBD
		public VertexDeclaration VertexDeclaration { get; private set; }

		// Token: 0x0600155A RID: 5466 RVA: 0x00034BC6 File Offset: 0x00032DC6
		public VertexBuffer(GraphicsDevice graphicsDevice, VertexDeclaration vertexDeclaration, int vertexCount, BufferUsage bufferUsage) : this(graphicsDevice, vertexDeclaration, vertexCount, bufferUsage, false)
		{
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x00034BD4 File Offset: 0x00032DD4
		public VertexBuffer(GraphicsDevice graphicsDevice, Type type, int vertexCount, BufferUsage bufferUsage) : this(graphicsDevice, VertexDeclaration.FromType(type), vertexCount, bufferUsage, false)
		{
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x00034BE8 File Offset: 0x00032DE8
		protected VertexBuffer(GraphicsDevice graphicsDevice, VertexDeclaration vertexDeclaration, int vertexCount, BufferUsage bufferUsage, bool dynamic)
		{
			if (graphicsDevice == null)
			{
				throw new ArgumentNullException("graphicsDevice");
			}
			base.GraphicsDevice = graphicsDevice;
			this.VertexDeclaration = vertexDeclaration;
			this.VertexCount = vertexCount;
			this.BufferUsage = bufferUsage;
			if (vertexDeclaration.GraphicsDevice != graphicsDevice)
			{
				vertexDeclaration.GraphicsDevice = graphicsDevice;
			}
			this.buffer = FNA3D.FNA3D_GenVertexBuffer(base.GraphicsDevice.GLDevice, (dynamic > false) ? 1 : 0, bufferUsage, this.VertexCount * this.VertexDeclaration.VertexStride);
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x00034C68 File Offset: 0x00032E68
		protected override void Dispose(bool disposing)
		{
			if (!base.IsDisposed)
			{
				IntPtr value = Interlocked.Exchange(ref this.buffer, IntPtr.Zero);
				if (value != IntPtr.Zero)
				{
					FNA3D.FNA3D_AddDisposeVertexBuffer(base.GraphicsDevice.GLDevice, value);
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x00034CB3 File Offset: 0x00032EB3
		public void GetData<T>(T[] data) where T : struct
		{
			this.GetData<T>(0, data, 0, data.Length, MarshalHelper.SizeOf<T>());
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x00034CC6 File Offset: 0x00032EC6
		public void GetData<T>(T[] data, int startIndex, int elementCount) where T : struct
		{
			this.GetData<T>(0, data, startIndex, elementCount, MarshalHelper.SizeOf<T>());
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x00034CD8 File Offset: 0x00032ED8
		public void GetData<T>(int offsetInBytes, T[] data, int startIndex, int elementCount, int vertexStride) where T : struct
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (data.Length < startIndex + elementCount)
			{
				throw new ArgumentOutOfRangeException("elementCount", "This parameter must be a valid index within the array.");
			}
			if (this.BufferUsage == BufferUsage.WriteOnly)
			{
				throw new NotSupportedException("Calling GetData on a resource that was created with BufferUsage.WriteOnly is not supported.");
			}
			int num = MarshalHelper.SizeOf<T>();
			if (vertexStride == 0)
			{
				vertexStride = num;
			}
			else if (vertexStride < num)
			{
				throw new ArgumentOutOfRangeException("vertexStride", "The vertex stride is too small for the type of data requested. This is not allowed.");
			}
			if (elementCount > 1 && elementCount * vertexStride > this.VertexCount * this.VertexDeclaration.VertexStride)
			{
				throw new InvalidOperationException("The array is not the correct size for the amount of data requested.");
			}
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_GetVertexBufferData(base.GraphicsDevice.GLDevice, this.buffer, offsetInBytes, gchandle.AddrOfPinnedObject() + startIndex * num, elementCount, num, vertexStride);
			gchandle.Free();
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x00034DA7 File Offset: 0x00032FA7
		public void SetData<T>(T[] data) where T : struct
		{
			this.SetData<T>(0, data, 0, data.Length, MarshalHelper.SizeOf<T>());
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x00034DBA File Offset: 0x00032FBA
		public void SetData<T>(T[] data, int startIndex, int elementCount) where T : struct
		{
			this.SetData<T>(0, data, startIndex, elementCount, MarshalHelper.SizeOf<T>());
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x00034DCC File Offset: 0x00032FCC
		public void SetData<T>(int offsetInBytes, T[] data, int startIndex, int elementCount, int vertexStride) where T : struct
		{
			int num = MarshalHelper.SizeOf<T>();
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_SetVertexBufferData(base.GraphicsDevice.GLDevice, this.buffer, offsetInBytes, gchandle.AddrOfPinnedObject() + startIndex * num, elementCount, num, vertexStride, SetDataOptions.None);
			gchandle.Free();
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x00034E1A File Offset: 0x0003301A
		public void SetDataPointerEXT(int offsetInBytes, IntPtr data, int dataLength, SetDataOptions options)
		{
			FNA3D.FNA3D_SetVertexBufferData(base.GraphicsDevice.GLDevice, this.buffer, offsetInBytes, data, dataLength, 1, 1, options);
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x00034E3C File Offset: 0x0003303C
		[Conditional("DEBUG")]
		internal void ErrorCheck<T>(T[] data, int startIndex, int elementCount, int vertexStride) where T : struct
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (startIndex + elementCount > data.Length || elementCount <= 0)
			{
				throw new InvalidOperationException("The array specified in the data parameter is not the correct size for the amount of data requested.");
			}
			if (elementCount > 1 && elementCount * vertexStride > this.VertexCount * this.VertexDeclaration.VertexStride)
			{
				throw new InvalidOperationException("The vertex stride is larger than the vertex buffer.");
			}
			int num = MarshalHelper.SizeOf<T>();
			if (vertexStride == 0)
			{
				vertexStride = num;
			}
			if (vertexStride < num)
			{
				throw new ArgumentOutOfRangeException("The vertex stride must be greater than or equal to the size of the specified data (" + num.ToString() + ").");
			}
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x00034EC3 File Offset: 0x000330C3
		protected internal override void GraphicsDeviceResetting()
		{
		}

		// Token: 0x04000A53 RID: 2643
		internal IntPtr buffer;
	}
}
