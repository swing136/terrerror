using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000054 RID: 84
	internal static class MeshInterop
	{
		// Token: 0x060000DE RID: 222 RVA: 0x00009DB4 File Offset: 0x000091B4
		public unsafe static void GenerateTangentFrame(IList<Vector3> positions, IList<int> indices, IList<Vector3> normals, IList<Vector2> textureCoordinates, float partialEdgeThreshold, float singularPointThreshold, float normalEdgeThreshold, out int[] newIndices, out int[] vertexReorderMap, out Vector3[] tangents, out Vector3[] binormals)
		{
			RefDevice refDevice = null;
			RefDevice refDevice2 = new RefDevice();
			try
			{
				refDevice = refDevice2;
				ID3DXMesh* ptr = null;
				ID3DXMesh* ptr2 = null;
				ID3DXBuffer* ptr3 = null;
				int num = indices.Count / 3;
				int count = positions.Count;
				try
				{
					int num2 = <Module>.D3DXCreateMesh(num, count, 100753, (_D3DVERTEXELEMENT9*)(&<Module>.?A0x8bfeb4e2.?elements@?1??GenerateTangentFrame@MeshInterop@Interop@Pipeline@Content@Framework@Xna@Microsoft@@SMXP$AAU?$IList@VVector3@Framework@Xna@Microsoft@@@Generic@Collections@System@@P$AAU?$IList@H@Generic@Collections@System@@0P$AAU?$IList@VVector2@Framework@Xna@Microsoft@@@Generic@Collections@System@@MMMA$CAP$01AH3A$CAP$01AVVector3@678@4@Z@4PAU_D3DVERTEXELEMENT9@@A), refDevice.D3DDevice(), &ptr);
					if (num2 < 0)
					{
						throw ExceptionHelper.GetExceptionFromResult(num2);
					}
					float* ptr4;
					int num3 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),System.Void**), ptr, 8192, ref ptr4, *(*(int*)ptr + 60));
					if (num3 < 0)
					{
						throw ExceptionHelper.GetExceptionFromResult(num3);
					}
					int i = 0;
					while (i < count)
					{
						Vector3 vector = positions[i];
						Vector3 vector2 = normals[i];
						Vector2 vector3 = textureCoordinates[i];
						*ptr4 = vector.X;
						ptr4[1] = vector.Y;
						ptr4[2] = vector.Z;
						ptr4[3] = vector2.X;
						ptr4[4] = vector2.Y;
						ptr4[5] = vector2.Z;
						ptr4[8] = 0f;
						ptr4[7] = 0f;
						ptr4[6] = 0f;
						ptr4[11] = 0f;
						ptr4[10] = 0f;
						ptr4[9] = 0f;
						ptr4[12] = vector3.X;
						ptr4[13] = vector3.Y;
						i++;
						ptr4 = <Module>.?A0x8bfeb4e2.?vbStride@?1??GenerateTangentFrame@MeshInterop@Interop@Pipeline@Content@Framework@Xna@Microsoft@@SMXP$AAU?$IList@VVector3@Framework@Xna@Microsoft@@@Generic@Collections@System@@P$AAU?$IList@H@Generic@Collections@System@@0P$AAU?$IList@VVector2@Framework@Xna@Microsoft@@@Generic@Collections@System@@MMMA$CAP$01AH3A$CAP$01AVVector3@678@4@Z@4HA + ptr4;
					}
					ID3DXMesh* ptr5 = ptr;
					object obj = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr5, *(*(int*)ptr5 + 64));
					int* ptr6 = null;
					int num4 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),System.Void**), ptr, 8192, ref ptr6, *(*(int*)ptr + 68));
					if (num4 < 0)
					{
						throw ExceptionHelper.GetExceptionFromResult(num4);
					}
					foreach (int num5 in indices)
					{
						*ptr6 = num5;
						ptr6++;
					}
					ID3DXMesh* ptr7 = ptr;
					object obj2 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr7, *(*(int*)ptr7 + 72));
					int num6 = <Module>.D3DXComputeTangentFrameEx(ptr, 5, 0, 6, 0, 7, 0, 3, 0, 0, null, partialEdgeThreshold, singularPointThreshold, normalEdgeThreshold, &ptr2, &ptr3);
					if (num6 < 0)
					{
						throw ExceptionHelper.GetExceptionFromResult(num6);
					}
					int num7 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),System.Void**), ptr2, 16, ref ptr6, *(*(int*)ptr2 + 68));
					if (num7 < 0)
					{
						throw ExceptionHelper.GetExceptionFromResult(num7);
					}
					newIndices = new int[indices.Count];
					IntPtr source = new IntPtr((void*)ptr6);
					Marshal.Copy(source, newIndices, 0, indices.Count);
					ID3DXMesh* ptr8 = ptr2;
					object obj3 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr8, *(*(int*)ptr8 + 72));
					int num8 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),System.Void**), ptr2, 16, ref ptr4, *(*(int*)ptr2 + 60));
					if (num8 < 0)
					{
						throw ExceptionHelper.GetExceptionFromResult(num8);
					}
					ID3DXMesh* ptr9 = ptr2;
					uint num9 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr9, *(*(int*)ptr9 + 20));
					binormals = new Vector3[num9];
					tangents = new Vector3[num9];
					uint num10 = 0U;
					while (num10 < num9)
					{
						binormals[(int)num10] = *(Vector3*)(<Module>.?A0x8bfeb4e2.?binormalOffset@?1??GenerateTangentFrame@MeshInterop@Interop@Pipeline@Content@Framework@Xna@Microsoft@@SMXP$AAU?$IList@VVector3@Framework@Xna@Microsoft@@@Generic@Collections@System@@P$AAU?$IList@H@Generic@Collections@System@@0P$AAU?$IList@VVector2@Framework@Xna@Microsoft@@@Generic@Collections@System@@MMMA$CAP$01AH3A$CAP$01AVVector3@678@4@Z@4HA + ptr4);
						tangents[(int)num10] = *(Vector3*)(<Module>.?A0x8bfeb4e2.?tangentOffset@?1??GenerateTangentFrame@MeshInterop@Interop@Pipeline@Content@Framework@Xna@Microsoft@@SMXP$AAU?$IList@VVector3@Framework@Xna@Microsoft@@@Generic@Collections@System@@P$AAU?$IList@H@Generic@Collections@System@@0P$AAU?$IList@VVector2@Framework@Xna@Microsoft@@@Generic@Collections@System@@MMMA$CAP$01AH3A$CAP$01AVVector3@678@4@Z@4HA + ptr4);
						num10 += 1U;
						ptr4 = <Module>.?A0x8bfeb4e2.?vbStride@?1??GenerateTangentFrame@MeshInterop@Interop@Pipeline@Content@Framework@Xna@Microsoft@@SMXP$AAU?$IList@VVector3@Framework@Xna@Microsoft@@@Generic@Collections@System@@P$AAU?$IList@H@Generic@Collections@System@@0P$AAU?$IList@VVector2@Framework@Xna@Microsoft@@@Generic@Collections@System@@MMMA$CAP$01AH3A$CAP$01AVVector3@678@4@Z@4HA + ptr4;
					}
					ID3DXMesh* ptr10 = ptr2;
					object obj4 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr10, *(*(int*)ptr10 + 64));
					vertexReorderMap = new int[num9];
					ID3DXBuffer* ptr11 = ptr3;
					IntPtr source2 = new IntPtr(calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr11, *(*(int*)ptr11 + 12)));
					Marshal.Copy(source2, vertexReorderMap, 0, num9);
				}
				finally
				{
					if (ptr != null)
					{
						ID3DXMesh* ptr12 = ptr;
						object obj5 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr12, *(*(int*)ptr12 + 8));
						ptr = null;
					}
					if (ptr2 != null)
					{
						ID3DXMesh* ptr13 = ptr2;
						object obj6 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr13, *(*(int*)ptr13 + 8));
						ptr2 = null;
					}
					if (ptr3 != null)
					{
						ID3DXBuffer* ptr14 = ptr3;
						object obj7 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr14, *(*(int*)ptr14 + 8));
						ptr3 = null;
					}
				}
			}
			catch
			{
				((IDisposable)refDevice).Dispose();
				throw;
			}
			((IDisposable)refDevice).Dispose();
			try
			{
			}
			catch
			{
				((IDisposable)refDevice).Dispose();
				throw;
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000A190 File Offset: 0x00009590
		public unsafe static void OptimizeForCache(IList<int> indices, int vertexCount, out int[] newIndices, out int[] vertexReorderMap)
		{
			uint* ptr = null;
			uint* ptr2 = null;
			uint* ptr3 = null;
			try
			{
				int num = indices.Count / 3;
				int[] array = new int[indices.Count];
				indices.CopyTo(array, 0);
				ref int int32& = ref array[0];
				try
				{
					uint* ptr4 = <Module>.@new((uint)((num > 1073741823) ? -1 : ((uint)num << 2)));
					ptr = ptr4;
					int num2 = <Module>.D3DXOptimizeFaces(ref int32&, (uint)num, (uint)vertexCount, 1, ptr4);
					if (num2 < 0)
					{
						throw ExceptionHelper.GetExceptionFromResult(num2);
					}
					newIndices = new int[indices.Count];
					for (int i = 0; i < num; i++)
					{
						int num3 = *(int*)(i * 4 / sizeof(uint) + ptr) * 3;
						int num4 = i * 3;
						newIndices[num4] = array[num3];
						newIndices[num4 + 1] = array[num3 + 1];
						newIndices[num4 + 2] = array[num3 + 2];
					}
					ref int int32&2 = ref newIndices[0];
					try
					{
						uint* ptr5 = <Module>.@new((uint)((vertexCount > 1073741823) ? -1 : ((uint)vertexCount << 2)));
						ptr2 = ptr5;
						int num5 = <Module>.D3DXOptimizeVertices(ref int32&2, (uint)num, (uint)vertexCount, 1, ptr5);
						if (num5 < 0)
						{
							throw ExceptionHelper.GetExceptionFromResult(num5);
						}
						int num6 = vertexCount;
						int num7 = vertexCount - 1;
						while (num7 >= 0 && *(int*)(num7 * 4 / sizeof(uint) + ptr2) >= vertexCount)
						{
							num6--;
							num7--;
						}
						vertexReorderMap = new int[num6];
						IntPtr source = new IntPtr((void*)ptr2);
						Marshal.Copy(source, vertexReorderMap, 0, num6);
						uint* ptr6 = <Module>.@new((uint)((vertexCount > 1073741823) ? -1 : ((uint)vertexCount << 2)));
						ptr3 = ptr6;
						initblk(ptr6, 0, vertexCount << 2);
						for (int j = 0; j < num6; j++)
						{
							*(int*)(*(int*)(j * 4 / sizeof(uint) + ptr2) * 4 / sizeof(uint) + ptr3) = j;
						}
						for (int k = 0; k < indices.Count; k++)
						{
							int[] array2 = newIndices;
							array2[k] = *(int*)(array2[k] * 4 / sizeof(uint) + ptr3);
						}
					}
					catch
					{
						throw;
					}
				}
				catch
				{
					throw;
				}
			}
			finally
			{
				if (ptr != null)
				{
					<Module>.delete((void*)ptr);
				}
				if (ptr2 != null)
				{
					<Module>.delete((void*)ptr2);
				}
				if (ptr3 != null)
				{
					<Module>.delete((void*)ptr3);
				}
			}
		}
	}
}
