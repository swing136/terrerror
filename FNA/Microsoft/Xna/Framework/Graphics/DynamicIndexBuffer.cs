using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000D0 RID: 208
	public class DynamicIndexBuffer : IndexBuffer
	{
		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x00034614 File Offset: 0x00032814
		public bool IsContentLost
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06001531 RID: 5425 RVA: 0x00034618 File Offset: 0x00032818
		// (remove) Token: 0x06001532 RID: 5426 RVA: 0x00034650 File Offset: 0x00032850
		public event EventHandler<EventArgs> ContentLost;

		// Token: 0x06001533 RID: 5427 RVA: 0x00034685 File Offset: 0x00032885
		public DynamicIndexBuffer(GraphicsDevice graphicsDevice, IndexElementSize indexElementSize, int indexCount, BufferUsage usage) : base(graphicsDevice, indexElementSize, indexCount, usage, true)
		{
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x00034693 File Offset: 0x00032893
		public DynamicIndexBuffer(GraphicsDevice graphicsDevice, Type indexType, int indexCount, BufferUsage usage) : base(graphicsDevice, indexType, indexCount, usage, true)
		{
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x000346A4 File Offset: 0x000328A4
		public void SetData<T>(int offsetInBytes, T[] data, int startIndex, int elementCount, SetDataOptions options) where T : struct
		{
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_SetIndexBufferData(base.GraphicsDevice.GLDevice, this.buffer, offsetInBytes, gchandle.AddrOfPinnedObject() + startIndex * MarshalHelper.SizeOf<T>(), elementCount * MarshalHelper.SizeOf<T>(), options);
			gchandle.Free();
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x000346F4 File Offset: 0x000328F4
		public void SetData<T>(T[] data, int startIndex, int elementCount, SetDataOptions options) where T : struct
		{
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_SetIndexBufferData(base.GraphicsDevice.GLDevice, this.buffer, 0, gchandle.AddrOfPinnedObject() + startIndex * MarshalHelper.SizeOf<T>(), elementCount * MarshalHelper.SizeOf<T>(), options);
			gchandle.Free();
		}
	}
}
