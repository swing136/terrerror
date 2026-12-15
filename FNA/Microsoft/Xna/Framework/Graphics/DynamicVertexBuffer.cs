using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000D1 RID: 209
	public class DynamicVertexBuffer : VertexBuffer
	{
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001537 RID: 5431 RVA: 0x00034743 File Offset: 0x00032943
		public bool IsContentLost
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06001538 RID: 5432 RVA: 0x00034748 File Offset: 0x00032948
		// (remove) Token: 0x06001539 RID: 5433 RVA: 0x00034780 File Offset: 0x00032980
		public event EventHandler<EventArgs> ContentLost;

		// Token: 0x0600153A RID: 5434 RVA: 0x000347B5 File Offset: 0x000329B5
		public DynamicVertexBuffer(GraphicsDevice graphicsDevice, VertexDeclaration vertexDeclaration, int vertexCount, BufferUsage bufferUsage) : base(graphicsDevice, vertexDeclaration, vertexCount, bufferUsage, true)
		{
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x000347C3 File Offset: 0x000329C3
		public DynamicVertexBuffer(GraphicsDevice graphicsDevice, Type type, int vertexCount, BufferUsage bufferUsage) : base(graphicsDevice, VertexDeclaration.FromType(type), vertexCount, bufferUsage, true)
		{
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x000347D8 File Offset: 0x000329D8
		public void SetData<T>(int offsetInBytes, T[] data, int startIndex, int elementCount, int vertexStride, SetDataOptions options) where T : struct
		{
			int num = MarshalHelper.SizeOf<T>();
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_SetVertexBufferData(base.GraphicsDevice.GLDevice, this.buffer, offsetInBytes, gchandle.AddrOfPinnedObject() + startIndex * num, elementCount, num, vertexStride, options);
			gchandle.Free();
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x00034828 File Offset: 0x00032A28
		public void SetData<T>(T[] data, int startIndex, int elementCount, SetDataOptions options) where T : struct
		{
			int num = MarshalHelper.SizeOf<T>();
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_SetVertexBufferData(base.GraphicsDevice.GLDevice, this.buffer, 0, gchandle.AddrOfPinnedObject() + startIndex * num, elementCount, num, num, options);
			gchandle.Free();
		}
	}
}
