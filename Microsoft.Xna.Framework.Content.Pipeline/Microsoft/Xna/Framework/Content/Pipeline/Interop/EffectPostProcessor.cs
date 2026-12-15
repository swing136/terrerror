using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000045 RID: 69
	internal class EffectPostProcessor
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x00007290 File Offset: 0x00006690
		public EffectPostProcessor(byte[] pEffectCode, [MarshalAs(UnmanagedType.U1)] bool forXBox360)
		{
			if (pEffectCode == null)
			{
				throw new ArgumentNullException("pEffectCode");
			}
			this._forXBox360 = forXBox360;
			this._effectReader = new BinaryReader(new MemoryStream(pEffectCode));
			this.VertexShaderVersion = 0U;
			this.PixelShaderVersion = 0U;
			this.SeparateAlphaBlend = false;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000965C File Offset: 0x00008A5C
		[return: MarshalAs(UnmanagedType.U1)]
		public bool GetPostProcessedCode(out byte[] pPostProcessedCode, out string pPostProcessedErrorsAndWarnings)
		{
			pPostProcessedCode = null;
			pPostProcessedErrorsAndWarnings = string.Empty;
			bool result;
			try
			{
				this.Parse();
				this.PromoteSamplerStateAssignmentsToPasses();
				MemoryStream memoryStream = new MemoryStream((int)this._effectReader.BaseStream.Length);
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				this.WriteEffectFlags(binaryWriter);
				this._effectReader.BaseStream.Seek(0L, SeekOrigin.Begin);
				binaryWriter.Write(this._effectReader.ReadBytes((int)this._effectReader.BaseStream.Length));
				memoryStream.Seek(0L, SeekOrigin.Begin);
				pPostProcessedCode = new BinaryReader(memoryStream).ReadBytes((int)memoryStream.Length);
				return true;
			}
			catch (Exception ex)
			{
				pPostProcessedErrorsAndWarnings = ex.Message;
				result = false;
			}
			return result;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000093E8 File Offset: 0x000087E8
		private void Parse()
		{
			if (this.ReadDWORD() != 4278126849U)
			{
				throw new Exception(Resources.EffectPostProcessorInvalidEffectFormat);
			}
			this.LocalDataReader = new BinaryReader(new MemoryStream(this.ReadBytes((int)this.ReadDWORD())));
			uint count = this.ReadDWORD();
			uint count2 = this.ReadDWORD();
			uint num = this.ReadDWORD();
			uint num2 = this.ReadDWORD();
			this.Blocks = new EffectBlock[num];
			this.References = new EffectReference[num2];
			this.Parameters = this.ReadParameters(count);
			this.Techniques = this.ReadTechniques(count2);
			EffectParameter[] parameters = this.Parameters;
			int num3 = 0;
			if (0 < parameters.Length)
			{
				do
				{
					EffectParameter effectParameter = parameters[num3];
					effectParameter.BlockIndex = this.NextBlockIndex;
					uint num4 = this.NextBlockIndex + effectParameter.TypeHeader.BlockAdvance;
					this.NextBlockIndex = num4;
					EffectAnnotation[] annotations = effectParameter.Annotations;
					int num5 = 0;
					if (0 < annotations.Length)
					{
						uint num6 = num4;
						do
						{
							num6 = annotations[num5].TypeHeader.BlockAdvance + num6;
							this.NextBlockIndex = num6;
							num5++;
						}
						while (num5 < annotations.Length);
					}
					num3++;
				}
				while (num3 < parameters.Length);
			}
			EffectTechnique[] techniques = this.Techniques;
			int num7 = 0;
			if (0 < techniques.Length)
			{
				do
				{
					EffectTechnique effectTechnique = techniques[num7];
					EffectAnnotation[] annotations2 = effectTechnique.Annotations;
					int num8 = 0;
					if (0 < annotations2.Length)
					{
						uint num9 = this.NextBlockIndex;
						do
						{
							num9 = annotations2[num8].TypeHeader.BlockAdvance + num9;
							this.NextBlockIndex = num9;
							num8++;
						}
						while (num8 < annotations2.Length);
					}
					EffectPass[] passes = effectTechnique.Passes;
					int num10 = 0;
					if (0 < passes.Length)
					{
						do
						{
							EffectAnnotation[] annotations3 = passes[num10].Annotations;
							int num11 = 0;
							if (0 < annotations3.Length)
							{
								uint num12 = this.NextBlockIndex;
								do
								{
									num12 = annotations3[num11].TypeHeader.BlockAdvance + num12;
									this.NextBlockIndex = num12;
									num11++;
								}
								while (num11 < annotations3.Length);
							}
							num10++;
						}
						while (num10 < passes.Length);
					}
					num7++;
				}
				while (num7 < techniques.Length);
			}
			uint num13 = (uint)this._effectReader.ReadInt32();
			if (this._forXBox360)
			{
				num13 = (((num13 & 16711680U) | num13 >> 16) >> 8 | (num13 << 16 | (num13 & 65280U)) << 8);
			}
			uint num14 = (uint)this._effectReader.ReadInt32();
			if (this._forXBox360)
			{
				num14 = (((num14 & 16711680U) | num14 >> 16) >> 8 | (num14 << 16 | (num14 & 65280U)) << 8);
			}
			this.ObjectInitializers = this.ReadObjectInitializers(num13);
			this.AssignmentInitializers = this.ReadAssignmentInitializers(num14);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00008118 File Offset: 0x00007518
		private void PromoteSamplerStateAssignmentsToPasses()
		{
			AssignmentInitializer[] assignmentInitializers = this.AssignmentInitializers;
			int num = 0;
			if (0 < assignmentInitializers.Length)
			{
				do
				{
					AssignmentInitializer assignmentInitializer = assignmentInitializers[num];
					int techniqueIndex = assignmentInitializer.TechniqueIndex;
					if (techniqueIndex >= 0)
					{
						EffectTechnique[] techniques = this.Techniques;
						if (techniqueIndex < techniques.Length)
						{
							EffectPass[] passes = techniques[techniqueIndex].Passes;
							uint passOrParameterIndex = assignmentInitializer.PassOrParameterIndex;
							if (passOrParameterIndex < (uint)passes.Length)
							{
								EffectPass effectPass = passes[(int)passOrParameterIndex];
								ParameterType type = effectPass.Assignments[(int)assignmentInitializer.AssignmentIndex].TypeHeader.Type;
								int num2;
								if (type != ParameterType.VertexShader && type != ParameterType.VertexFragment)
								{
									num2 = 0;
								}
								else
								{
									num2 = 1;
								}
								bool flag = (byte)num2 != 0;
								int num3;
								if (type != ParameterType.PixelShader && type != ParameterType.PixelFragment)
								{
									num3 = 0;
								}
								else
								{
									num3 = 1;
								}
								bool flag2 = (byte)num3 != 0;
								if (flag || flag2)
								{
									AssignmentType assignmentType = assignmentInitializer.AssignmentType;
									if (assignmentType != AssignmentType.Trivial)
									{
										if (assignmentType != AssignmentType.Indexed)
										{
											if (assignmentType != AssignmentType.InlineShader)
											{
												goto IL_137;
											}
											InlineShaderAssignment inlineShaderAssignment = (InlineShaderAssignment)assignmentInitializer.Assignment;
											this.PromoteSamplerStateAssignmentsToPass(effectPass, inlineShaderAssignment.ShaderConstantTable, flag);
										}
										else
										{
											IndexedAssignment indexedAssignment = (IndexedAssignment)assignmentInitializer.Assignment;
											this.PromoteSamplerStateAssignmentsToPass(effectPass, indexedAssignment.ParameterName, flag);
										}
									}
									else
									{
										TrivialAssignment trivialAssignment = (TrivialAssignment)assignmentInitializer.Assignment;
										this.PromoteSamplerStateAssignmentsToPass(effectPass, trivialAssignment.ParameterName, flag);
									}
								}
							}
						}
					}
					num++;
				}
				while (num < assignmentInitializers.Length);
				return;
				IL_137:
				throw new NotSupportedException();
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00007754 File Offset: 0x00006B54
		private void PromoteSamplerStateAssignmentsToPass(EffectPass pass, ShaderConstantTable constantTable, [MarshalAs(UnmanagedType.U1)] bool isVertexShaderAssignment)
		{
			if (constantTable != null)
			{
				ShaderConstantInfo[] constants = constantTable.Constants;
				if (constants != null)
				{
					ShaderConstantInfo[] array = constants;
					int num = 0;
					if (0 < array.Length)
					{
						do
						{
							ShaderConstantInfo shaderConstantInfo = array[num];
							if (shaderConstantInfo.RegisterSet == RegisterSet.Sampler)
							{
								EffectParameter effectParameter = this.FindParameter(shaderConstantInfo.Name);
								if (effectParameter != null && this.IsSampler(effectParameter))
								{
									List<EffectAssignment> assignments = effectParameter.Assignments;
									if (assignments != null)
									{
										List<EffectAssignment>.Enumerator enumerator = assignments.GetEnumerator();
										if (enumerator.MoveNext())
										{
											do
											{
												EffectAssignment effectAssignment = new EffectAssignment(enumerator.Current);
												int num2 = this._forXBox360 ? 16 : 257;
												int num3 = isVertexShaderAssignment ? num2 : 0;
												effectAssignment.Index = (uint)((int)shaderConstantInfo.RegisterIndex + num3);
												pass.Assignments.Add(effectAssignment);
											}
											while (enumerator.MoveNext());
										}
									}
								}
							}
							num++;
						}
						while (num < array.Length);
					}
				}
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00007BC8 File Offset: 0x00006FC8
		private void PromoteSamplerStateAssignmentsToPass(EffectPass pass, string parameterName, [MarshalAs(UnmanagedType.U1)] bool isVertexShaderAssignment)
		{
			EffectParameter effectParameter = this.FindParameter(parameterName);
			if (effectParameter != null)
			{
				uint[] shaderReferences = effectParameter.ShaderReferences;
				if (shaderReferences != null)
				{
					uint[] array = shaderReferences;
					int num = 0;
					if (0 < array.Length)
					{
						do
						{
							uint num2 = array[num];
							ObjectInitializer[] objectInitializers = this.ObjectInitializers;
							int num3 = 0;
							int num4 = objectInitializers.Length;
							if (0 < num4)
							{
								ObjectInitializer objectInitializer;
								do
								{
									objectInitializer = objectInitializers[num3];
									if (objectInitializer.ReferenceIndex == num2)
									{
										goto IL_57;
									}
									num3++;
								}
								while (num3 < num4);
								goto IL_65;
								IL_57:
								this.PromoteSamplerStateAssignmentsToPass(pass, objectInitializer.ShaderConstantTable, isVertexShaderAssignment);
							}
							IL_65:
							num++;
						}
						while (num < array.Length);
					}
				}
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000072E4 File Offset: 0x000066E4
		private EffectParameter FindParameter(string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				EffectParameter[] parameters = this.Parameters;
				int num = 0;
				if (0 < parameters.Length)
				{
					do
					{
						EffectParameter effectParameter = parameters[num];
						if (effectParameter.TypeHeader.Name == name)
						{
							return effectParameter;
						}
						num++;
					}
					while (num < parameters.Length);
				}
			}
			return null;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00007334 File Offset: 0x00006734
		[return: MarshalAs(UnmanagedType.U1)]
		private bool IsSampler(EffectParameter parameter)
		{
			ParameterType type = parameter.TypeHeader.Type;
			int num;
			if (type != ParameterType.Sampler && type != ParameterType.Sampler1D && type != ParameterType.Sampler2D && type != ParameterType.Sampler3D && type != ParameterType.SamplerCUBE)
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00007380 File Offset: 0x00006780
		[return: MarshalAs(UnmanagedType.U1)]
		private bool IsShader(EffectParameter parameter)
		{
			ParameterType type = parameter.TypeHeader.Type;
			int num;
			if (type != ParameterType.PixelShader && type != ParameterType.VertexShader)
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000079D4 File Offset: 0x00006DD4
		private void ValidateRenderStateValue(string name, EffectAssignment assignment)
		{
			EffectStateValues effectStateValues = default(EffectStateValues);
			if (this.FindEffectStateValues(name, out effectStateValues))
			{
				if (effectStateValues.IsSeparateAlphaBlend)
				{
					this.SeparateAlphaBlend = true;
				}
				if (!assignment.IsExpression)
				{
					long position = this.LocalDataReader.BaseStream.Position;
					this.LocalDataReader.BaseStream.Seek((long)((ulong)assignment.DataOffset), SeekOrigin.Begin);
					uint value = this.ReadDWORD(this.LocalDataReader);
					this.LocalDataReader.BaseStream.Seek(position, SeekOrigin.Begin);
					uint[] array;
					if (this._forXBox360)
					{
						array = effectStateValues.XBox360Values;
					}
					else
					{
						array = effectStateValues.WindowsValues;
					}
					if (array != null && Array.IndexOf<uint>(array, value) < 0)
					{
						object[] args = new object[]
						{
							name
						};
						throw new Exception(string.Format(CultureInfo.CurrentCulture, Resources.EffectPostProcessorInvalidStateValue, args));
					}
				}
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000075B0 File Offset: 0x000069B0
		private void RecordShaderVersion(uint shaderVersion)
		{
			uint num = shaderVersion & -65536;
			shaderVersion &= 65535;
			if (num != -131072)
			{
				if (num == -65536 && shaderVersion > this.PixelShaderVersion)
				{
					this.PixelShaderVersion = shaderVersion;
				}
			}
			else if (shaderVersion > this.VertexShaderVersion)
			{
				this.VertexShaderVersion = shaderVersion;
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00007608 File Offset: 0x00006A08
		private static void MergeConstantTableWithDefConstants(ShaderConstantTable constantTable, ref int floatConstants, ref int intConstants, ref int boolConstants)
		{
			if (constantTable != null)
			{
				ShaderConstantInfo[] constants = constantTable.Constants;
				if (constants != null)
				{
					ShaderConstantInfo[] array = constants;
					int num = 0;
					if (0 < array.Length)
					{
						do
						{
							ShaderConstantInfo shaderConstantInfo = array[num];
							RegisterSet registerSet = shaderConstantInfo.RegisterSet;
							if (registerSet != RegisterSet.Bool)
							{
								if (registerSet != RegisterSet.Int4)
								{
									if (registerSet == RegisterSet.Float4)
									{
										floatConstants = Math.Max(floatConstants, (int)(shaderConstantInfo.RegisterCount + shaderConstantInfo.RegisterIndex));
									}
								}
								else
								{
									intConstants = Math.Max(intConstants, (int)(shaderConstantInfo.RegisterCount + shaderConstantInfo.RegisterIndex));
								}
							}
							else
							{
								boolConstants = Math.Max(boolConstants, (int)(shaderConstantInfo.RegisterCount + shaderConstantInfo.RegisterIndex));
							}
							num++;
						}
						while (num < array.Length);
					}
				}
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00007AAC File Offset: 0x00006EAC
		private static void ValidateShaderSize(uint shaderVersion, int aluOpCount, int texOpCount, int floatConstants, int intConstants, int boolConstants)
		{
			uint num = shaderVersion & -65536;
			shaderVersion &= 65535;
			int num2 = int.MaxValue;
			int num3 = int.MaxValue;
			int num4 = int.MaxValue;
			int num5;
			if (num != -131072)
			{
				if (num != -65536)
				{
					return;
				}
				if (shaderVersion <= 512)
				{
					num3 = 64;
					num4 = 32;
					num5 = 32;
				}
				else if (shaderVersion < 768)
				{
					num2 = 96;
					num5 = 32;
				}
				else
				{
					num2 = 512;
					num5 = 224;
				}
			}
			else
			{
				num2 = ((shaderVersion < 768) ? 256 : 512);
				num5 = 256;
			}
			int num6 = aluOpCount + texOpCount;
			if (num6 > num2)
			{
				throw EffectPostProcessor.CreateShaderSizeException(num, shaderVersion, num2, num6, Resources.ShaderSizeOps);
			}
			if (aluOpCount > num3)
			{
				throw EffectPostProcessor.CreateShaderSizeException(num, shaderVersion, num3, aluOpCount, Resources.ShaderSizeAluOps);
			}
			if (texOpCount > num4)
			{
				throw EffectPostProcessor.CreateShaderSizeException(num, shaderVersion, num4, texOpCount, Resources.ShaderSizeTexOps);
			}
			if (floatConstants > num5)
			{
				throw EffectPostProcessor.CreateShaderSizeException(num, shaderVersion, num5, floatConstants, Resources.ShaderSizeFloatConstants);
			}
			if (intConstants > 16)
			{
				throw EffectPostProcessor.CreateShaderSizeException(num, shaderVersion, 16, intConstants, Resources.ShaderSizeIntConstants);
			}
			if (boolConstants > 16)
			{
				throw EffectPostProcessor.CreateShaderSizeException(num, shaderVersion, 16, boolConstants, Resources.ShaderSizeBoolConstants);
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000076A4 File Offset: 0x00006AA4
		private static Exception CreateShaderSizeException(uint shaderType, uint shaderVersion, int limit, int value, string valueName)
		{
			string text;
			if (shaderType == -131072)
			{
				text = "vs_";
			}
			else
			{
				text = "ps_";
			}
			if (shaderVersion == 513)
			{
				text += "2_x";
			}
			else
			{
				object[] args = new object[]
				{
					shaderVersion >> 8,
					shaderVersion & 255
				};
				text += string.Format(CultureInfo.CurrentCulture, "{0}_{1}", args);
			}
			object[] args2 = new object[]
			{
				valueName,
				value,
				text,
				limit
			};
			return new Exception(string.Format(CultureInfo.CurrentCulture, Resources.ShaderSizeError, args2));
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000086F8 File Offset: 0x00007AF8
		private EffectParameter[] ReadParameters(uint count)
		{
			EffectParameter[] array = new EffectParameter[count];
			uint num = 0U;
			if (0U < count)
			{
				do
				{
					uint num2 = (uint)this._effectReader.ReadInt32();
					if (this._forXBox360)
					{
						num2 = (((num2 & 16711680U) | num2 >> 16) >> 8 | (num2 << 16 | (num2 & 65280U)) << 8);
					}
					uint data = this.ReadDWORD();
					uint flags = this.ReadDWORD();
					EffectParameter effectParameter = new EffectParameter(num2, data, flags);
					effectParameter.TypeHeader = this.ReadSTypeHeader(effectParameter.TypeOffset);
					uint count2 = this.ReadDWORD();
					effectParameter.Annotations = this.ReadAnnotations(count2);
					STypeHeader typeHeader = effectParameter.TypeHeader;
					ParameterType type = typeHeader.Type;
					int num3;
					if (type != ParameterType.Sampler && type != ParameterType.Sampler1D && type != ParameterType.Sampler2D && type != ParameterType.Sampler3D && type != ParameterType.SamplerCUBE)
					{
						num3 = 0;
					}
					else
					{
						num3 = 1;
					}
					if ((byte)num3 != 0)
					{
						long position = this.LocalDataReader.BaseStream.Position;
						this.LocalDataReader.BaseStream.Seek((long)((ulong)effectParameter.DataOffset), SeekOrigin.Begin);
						uint num4 = (uint)this.LocalDataReader.ReadInt32();
						if (this._forXBox360)
						{
							num4 = (((num4 & 16711680U) | num4 >> 16) >> 8 | (num4 << 16 | (num4 & 65280U)) << 8);
						}
						effectParameter.Assignments = this.ReadAssignments(num4, this.LocalDataReader);
						this.LocalDataReader.BaseStream.Seek(position, SeekOrigin.Begin);
					}
					else
					{
						int num5;
						if (type != ParameterType.PixelShader && type != ParameterType.VertexShader)
						{
							num5 = 0;
						}
						else
						{
							num5 = 1;
						}
						if ((byte)num5 != 0)
						{
							uint num6 = typeHeader.ElementCount;
							if (num6 == 0U)
							{
								num6 = 1U;
							}
							effectParameter.ShaderReferences = new uint[num6];
							long position2 = this.LocalDataReader.BaseStream.Position;
							this.LocalDataReader.BaseStream.Seek((long)((ulong)effectParameter.DataOffset), SeekOrigin.Begin);
							uint num7 = 0U;
							if (0U < num6)
							{
								do
								{
									uint num8 = this.ReadDWORD(this.LocalDataReader);
									effectParameter.ShaderReferences[(int)num7] = num8;
									EffectReference[] references = this.References;
									if (num8 < (uint)references.Length)
									{
										references[(int)num8].IsShader = true;
									}
									num7 += 1U;
								}
								while (num7 < num6);
							}
							this.LocalDataReader.BaseStream.Seek(position2, SeekOrigin.Begin);
						}
					}
					array[(int)num] = effectParameter;
					num += 1U;
				}
				while (num < count);
			}
			return array;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00008268 File Offset: 0x00007668
		private EffectAnnotation[] ReadAnnotations(uint count)
		{
			EffectAnnotation[] array = new EffectAnnotation[count];
			uint num = 0U;
			if (0U < count)
			{
				do
				{
					uint num2 = (uint)this._effectReader.ReadInt32();
					if (this._forXBox360)
					{
						num2 = (((num2 & 16711680U) | num2 >> 16) >> 8 | ((num2 & 65280U) | num2 << 16) << 8);
					}
					uint data = this.ReadDWORD();
					EffectAnnotation effectAnnotation = new EffectAnnotation(num2, data);
					effectAnnotation.TypeHeader = this.ReadSTypeHeader(effectAnnotation.TypeOffset);
					array[(int)num] = effectAnnotation;
					num += 1U;
				}
				while (num < count);
			}
			return array;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00008FFC File Offset: 0x000083FC
		private EffectTechnique[] ReadTechniques(uint count)
		{
			EffectTechnique[] array = new EffectTechnique[count];
			uint num = 0U;
			if (0U < count)
			{
				do
				{
					uint num2 = (uint)this._effectReader.ReadInt32();
					if (this._forXBox360)
					{
						num2 = (((num2 & 16711680U) | num2 >> 16) >> 8 | ((num2 & 65280U) | num2 << 16) << 8);
					}
					EffectTechnique effectTechnique = new EffectTechnique(num2);
					uint count2 = this.ReadDWORD();
					uint count3 = this.ReadDWORD();
					effectTechnique.Annotations = this.ReadAnnotations(count2);
					effectTechnique.Passes = this.ReadPasses(count3);
					effectTechnique.Name = this.ReadLocalDataString(effectTechnique.NameOffset);
					array[(int)num] = effectTechnique;
					num += 1U;
				}
				while (num < count);
			}
			return array;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00008938 File Offset: 0x00007D38
		private EffectPass[] ReadPasses(uint count)
		{
			EffectPass[] array = new EffectPass[count];
			uint num = 0U;
			if (0U < count)
			{
				do
				{
					uint num2 = (uint)this._effectReader.ReadInt32();
					if (this._forXBox360)
					{
						num2 = (((num2 & 16711680U) | num2 >> 16) >> 8 | ((num2 & 65280U) | num2 << 16) << 8);
					}
					EffectPass effectPass = new EffectPass(num2);
					uint count2 = this.ReadDWORD();
					uint count3 = this.ReadDWORD();
					effectPass.Annotations = this.ReadAnnotations(count2);
					effectPass.Assignments = this.ReadAssignments(count3, this._effectReader);
					effectPass.Name = this.ReadLocalDataString(effectPass.NameOffset);
					effectPass.BlockIndex = this.NextBlockIndex;
					this.NextBlockIndex += 1U;
					this.Blocks[(int)effectPass.BlockIndex].Assignments = effectPass.Assignments;
					array[(int)num] = effectPass;
					num += 1U;
				}
				while (num < count);
			}
			return array;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000082EC File Offset: 0x000076EC
		private List<EffectAssignment> ReadAssignments(uint count, BinaryReader reader)
		{
			List<EffectAssignment> list = new List<EffectAssignment>((int)count);
			if (0U < count)
			{
				uint num = count;
				do
				{
					uint num2 = (uint)reader.ReadInt32();
					if (this._forXBox360)
					{
						num2 = (((num2 & 16711680U) | num2 >> 16) >> 8 | ((num2 & 65280U) | num2 << 16) << 8);
					}
					uint num3 = (uint)reader.ReadInt32();
					if (this._forXBox360)
					{
						num3 = (((num3 & 16711680U) | num3 >> 16) >> 8 | (num3 << 16 | (num3 & 65280U)) << 8);
					}
					uint type = this.ReadDWORD(reader);
					uint data = this.ReadDWORD(reader);
					EffectAssignment effectAssignment = new EffectAssignment(num2, num3, type, data);
					effectAssignment.TypeHeader = this.ReadSTypeHeader(effectAssignment.TypeOffset);
					list.Add(effectAssignment);
					num -= 1U;
				}
				while (num > 0U);
			}
			return list;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000090A8 File Offset: 0x000084A8
		private ObjectInitializer[] ReadObjectInitializers(uint count)
		{
			ObjectInitializer[] array = new ObjectInitializer[count];
			uint num = 0U;
			if (0U < count)
			{
				do
				{
					uint num2 = (uint)this._effectReader.ReadInt32();
					if (this._forXBox360)
					{
						num2 = (((num2 & 16711680U) | num2 >> 16) >> 8 | ((num2 & 65280U) | num2 << 16) << 8);
					}
					uint count2 = this.ReadDWORD();
					ObjectInitializer objectInitializer = new ObjectInitializer(num2, this.ReadBytes((int)count2));
					array[(int)num] = objectInitializer;
					EffectReference[] references = this.References;
					if (num2 < (uint)references.Length && references[(int)num2].IsShader)
					{
						objectInitializer.ShaderConstantTable = this.ParseShader(objectInitializer.ObjectData);
					}
					num += 1U;
				}
				while (num < count);
			}
			return array;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000091B4 File Offset: 0x000085B4
		private AssignmentInitializer[] ReadAssignmentInitializers(uint count)
		{
			AssignmentInitializer[] array = new AssignmentInitializer[count];
			uint num = 0U;
			if (0U < count)
			{
				for (;;)
				{
					uint num2 = (uint)this._effectReader.ReadInt32();
					if (this._forXBox360)
					{
						num2 = (((num2 & 16711680U) | num2 >> 16) >> 8 | (num2 << 16 | (num2 & 65280U)) << 8);
					}
					uint num3 = this.ReadDWORD();
					uint num4 = this.ReadDWORD();
					uint num5 = this.ReadDWORD();
					uint num6 = this.ReadDWORD();
					AssignmentType assignmentType = AssignmentType.Expression;
					object assignment = null;
					ParameterType parameterType = ParameterType.Void;
					uint num7;
					if (num2 == 4294967295U)
					{
						EffectParameter[] parameters = this.Parameters;
						if (parameters.Length <= (int)num3)
						{
							goto IL_1E9;
						}
						EffectParameter effectParameter = parameters[(int)num3];
						parameterType = effectParameter.TypeHeader.Type;
						num7 = effectParameter.BlockIndex + num4;
					}
					else
					{
						EffectTechnique[] techniques = this.Techniques;
						if (techniques.Length <= (int)num2)
						{
							goto IL_1F4;
						}
						EffectPass[] passes = techniques[(int)num2].Passes;
						if (passes.Length <= (int)num3)
						{
							goto IL_1FF;
						}
						num7 = passes[(int)num3].BlockIndex;
					}
					EffectBlock[] blocks = this.Blocks;
					if (blocks.Length <= (int)num7)
					{
						goto IL_20A;
					}
					EffectBlock effectBlock = blocks[(int)num7];
					List<EffectAssignment> assignments = effectBlock.Assignments;
					EffectAssignment effectAssignment;
					if (assignments != null && assignments.Count > (int)num5)
					{
						effectAssignment = assignments[(int)num5];
					}
					else
					{
						effectAssignment = null;
					}
					if (effectAssignment != null)
					{
						effectAssignment.IsExpression = true;
					}
					if (effectBlock.IsShader || parameterType == ParameterType.VertexShader || parameterType == ParameterType.PixelShader)
					{
						goto IL_172;
					}
					ParameterType parameterType2;
					if (effectAssignment == null)
					{
						parameterType2 = parameterType;
					}
					else
					{
						parameterType2 = effectAssignment.TypeHeader.Type;
					}
					if (parameterType2 == ParameterType.VertexShader || parameterType2 == ParameterType.PixelShader)
					{
						goto IL_172;
					}
					if (parameterType2 == ParameterType.Texture || parameterType2 == ParameterType.Sampler)
					{
						if (num6 != 1U)
						{
							goto IL_215;
						}
						assignmentType = AssignmentType.Trivial;
					}
					IL_186:
					switch (assignmentType)
					{
					case AssignmentType.Trivial:
						assignment = this.ReadTrivialAssignment();
						break;
					case AssignmentType.Indexed:
						assignment = this.ReadIndexedAssignment();
						break;
					case AssignmentType.InlineShader:
						assignment = this.ReadInlineShaderAssignment();
						break;
					case AssignmentType.Expression:
						assignment = this.ReadExpressionAssignment();
						break;
					}
					AssignmentInitializer assignmentInitializer = new AssignmentInitializer((int)num2, num3, num4, num5, assignmentType, assignment);
					array[(int)num] = assignmentInitializer;
					num += 1U;
					if (num >= count)
					{
						break;
					}
					continue;
					IL_172:
					if (num6 == 0U)
					{
						assignmentType = AssignmentType.InlineShader;
						goto IL_186;
					}
					assignmentType = ((num6 == 1U) ? AssignmentType.Trivial : AssignmentType.Indexed);
					goto IL_186;
				}
				return array;
				IL_1E9:
				throw new Exception(Resources.EffectPostProcessorInvalidEffectFormat);
				IL_1F4:
				throw new Exception(Resources.EffectPostProcessorInvalidEffectFormat);
				IL_1FF:
				throw new Exception(Resources.EffectPostProcessorInvalidEffectFormat);
				IL_20A:
				throw new Exception(Resources.EffectPostProcessorInvalidEffectFormat);
				IL_215:
				throw new Exception(Resources.EffectPostProcessorInvalidEffectFormat);
			}
			return array;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00007C48 File Offset: 0x00007048
		private TrivialAssignment ReadTrivialAssignment()
		{
			return new TrivialAssignment(this.ReadString(this._effectReader));
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000083B0 File Offset: 0x000077B0
		private IndexedAssignment ReadIndexedAssignment()
		{
			uint num = this.ReadDWORD();
			long position = this._effectReader.BaseStream.Position;
			string parameterName = this.ReadString(this._effectReader);
			long position2 = this._effectReader.BaseStream.Position;
			return new IndexedAssignment(parameterName, this.ReadBytes((int)(num - (uint)((int)(position2 - position)))));
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00009154 File Offset: 0x00008554
		private InlineShaderAssignment ReadInlineShaderAssignment()
		{
			this.Blocks[(int)this.NextBlockIndex].IsShader = true;
			this.NextBlockIndex += 1U;
			uint count = this.ReadDWORD();
			InlineShaderAssignment inlineShaderAssignment = new InlineShaderAssignment(this.ReadBytes((int)count));
			inlineShaderAssignment.ShaderConstantTable = this.ParseShader(inlineShaderAssignment.ShaderBytecode);
			return inlineShaderAssignment;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00008408 File Offset: 0x00007808
		private ExpressionAssignment ReadExpressionAssignment()
		{
			uint count = this.ReadDWORD();
			return new ExpressionAssignment(this.ReadBytes((int)count));
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00008A20 File Offset: 0x00007E20
		private ShaderConstantTable ParseShader(byte[] shaderBytecode)
		{
			BinaryReader binaryReader = new BinaryReader(new MemoryStream(shaderBytecode));
			ShaderConstantTable shaderConstantTable = null;
			if (this._forXBox360)
			{
				if ((this.ReadDWORD(binaryReader) & 4294967040U) == 271192320U)
				{
					this.ReadDWORD(binaryReader);
					this.ReadDWORD(binaryReader);
					this.ReadDWORD(binaryReader);
					uint num = this.ReadDWORD(binaryReader);
					if (num >= 20U)
					{
						binaryReader.BaseStream.Seek((long)((ulong)(num - 16U)), SeekOrigin.Current);
						shaderConstantTable = this.ReadShaderConstantTable(binaryReader);
					}
				}
			}
			else
			{
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				uint num7 = this.ReadDWORD(binaryReader);
				uint num8 = this.ReadDWORD(binaryReader);
				uint num9 = num8 & 65535;
				uint num10 = num8 & 268435456;
				if (num9 != 65535)
				{
					for (;;)
					{
						if ((num8 & 1073741824) != null && num2 != 0)
						{
							num2--;
						}
						int num11 = num2;
						if (num9 > 65534)
						{
							goto IL_345;
						}
						if (num9 != 65534)
						{
							switch (num9)
							{
							case 0U:
							case 1U:
							case 2U:
							case 3U:
							case 4U:
							case 5U:
							case 6U:
							case 7U:
							case 8U:
							case 9U:
							case 10U:
							case 11U:
							case 12U:
							case 13U:
							case 16U:
							case 17U:
							case 25U:
							case 26U:
							case 27U:
							case 28U:
							case 29U:
							case 35U:
							case 38U:
							case 39U:
							case 40U:
							case 41U:
							case 42U:
							case 43U:
							case 44U:
							case 45U:
							case 46U:
							case 78U:
							case 79U:
							case 80U:
							case 87U:
							case 88U:
							case 89U:
							case 90U:
							case 91U:
							case 92U:
							case 94U:
							case 96U:
								num2++;
								goto IL_345;
							case 14U:
							case 15U:
								num2 = (((num7 & 65535) == 257) ? 10 : 1) + num2;
								goto IL_345;
							case 18U:
							case 24U:
							case 33U:
								num2 += 2;
								goto IL_345;
							case 19U:
								num2 = (((num7 & 65535) == 257) ? 3 : 1) + num2;
								goto IL_345;
							case 20U:
							case 22U:
								num2 += 4;
								goto IL_345;
							case 21U:
							case 23U:
							case 32U:
							case 34U:
							case 36U:
								num2 += 3;
								goto IL_345;
							case 30U:
							case 47U:
							case 48U:
							case 49U:
							case 50U:
							case 51U:
							case 52U:
							case 53U:
							case 54U:
							case 55U:
							case 56U:
							case 57U:
							case 58U:
							case 59U:
							case 60U:
							case 61U:
							case 62U:
							case 63U:
							case 75U:
							case 81U:
								goto IL_345;
							case 31U:
								this.ReadDWORD(binaryReader);
								goto IL_345;
							case 37U:
							{
								int num12;
								if (-131072 == (num7 & -65536) && (num7 & 65535) >= 768)
								{
									num12 = 2;
								}
								else
								{
									num12 = 8;
								}
								num2 = num12 + num2;
								goto IL_345;
							}
							case 64U:
							case 65U:
							case 66U:
							case 67U:
							case 68U:
							case 69U:
							case 70U:
							case 71U:
							case 72U:
							case 73U:
							case 74U:
							case 76U:
							case 77U:
							case 82U:
							case 83U:
							case 84U:
							case 85U:
							case 86U:
							case 93U:
							case 95U:
								num3++;
								goto IL_345;
							default:
								goto IL_345;
							}
						}
						else
						{
							uint num13 = num8 >> 16;
							if (num13 != null)
							{
								if (this.ReadDWORD(binaryReader) == 1111577667U)
								{
									shaderConstantTable = this.ReadShaderConstantTable(binaryReader);
								}
								binaryReader.BaseStream.Seek((long)(num13 * 4 - 4), SeekOrigin.Current);
							}
							num8 = this.ReadDWORD(binaryReader);
						}
						IL_586:
						num9 = (num8 & 65535);
						num10 = (num8 & 268435456);
						if (num9 == 65535)
						{
							break;
						}
						continue;
						IL_345:
						num8 = this.ReadDWORD(binaryReader);
						if (num9 != null && num9 != 25 && num9 != 26 && num9 != 27 && num9 != 28 && num9 != 29 && num9 != 30 && num9 != 38 && num9 != 39 && num9 != 40 && num9 != 41 && num9 != 42 && num9 != 43 && num9 != 44 && num9 != 45 && num9 != 65533 && (num8 & -2147483648) != null)
						{
							if (num9 == 81 || num9 == 48 || num9 == 47)
							{
								int num14 = num8 & 2047;
								switch (((num8 >> 20 & 1792) | (num8 & 6144)) >> 8)
								{
								case 2U:
									num4 = Math.Max(num4, num14 + 1);
									break;
								case 7U:
									num5 = Math.Max(num5, num14 + 1);
									break;
								case 11U:
									num4 = Math.Max(num4, num14 + 2049);
									break;
								case 12U:
									num4 = Math.Max(num4, num14 + 4097);
									break;
								case 13U:
									num4 = Math.Max(num4, num14 + 6145);
									break;
								case 14U:
									num6 = Math.Max(num6, num14 + 1);
									break;
								}
							}
							num8 = this.ReadDWORD(binaryReader);
						}
						if (num10 != null && (num8 & -2147483648) != null)
						{
							num8 = this.ReadDWORD(binaryReader);
						}
						if (-65536 == (num7 & -65536) && (num7 & 65535) < 512 && num2 > num11)
						{
							num2 = num11 + 1;
						}
						if (num9 != 47)
						{
							if (num9 == 48 || num9 == 81)
							{
								uint num15 = 4U;
								do
								{
									num8 = this.ReadDWORD(binaryReader);
									num15 -= 1U;
								}
								while (num15 > 0U);
							}
						}
						else
						{
							num8 = this.ReadDWORD(binaryReader);
						}
						if ((num8 & -2147483648) == null)
						{
							goto IL_586;
						}
						for (;;)
						{
							if ((num8 & 8192) != null && (num7 & 65535) >= 512)
							{
								binaryReader.ReadInt32();
							}
							uint num16 = (uint)binaryReader.ReadInt32();
							if (this._forXBox360)
							{
								num16 = (((num16 & 16711680U) | num16 >> 16) >> 8 | (num16 << 16 | (num16 & 65280U)) << 8);
							}
							num8 = num16;
							if ((num16 & 2147483648U) == 0U)
							{
								goto IL_586;
							}
						}
					}
				}
				EffectPostProcessor.MergeConstantTableWithDefConstants(shaderConstantTable, ref num4, ref num5, ref num6);
				EffectPostProcessor.ValidateShaderSize(num7, num2, num3, num4, num5, num6);
				this.RecordShaderVersion(num7);
			}
			return shaderConstantTable;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00008430 File Offset: 0x00007830
		private ShaderConstantTable ReadShaderConstantTable(BinaryReader reader)
		{
			long position = reader.BaseStream.Position;
			uint num = (uint)reader.ReadInt32();
			if (this._forXBox360)
			{
				num = (((num & 16711680U) | num >> 16) >> 8 | (num << 16 | (num & 65280U)) << 8);
			}
			uint num2 = (uint)reader.ReadInt32();
			if (this._forXBox360)
			{
				num2 = (((num2 & 16711680U) | num2 >> 16) >> 8 | (num2 << 16 | (num2 & 65280U)) << 8);
			}
			uint num3 = (uint)reader.ReadInt32();
			if (this._forXBox360)
			{
				num3 = (((num3 & 16711680U) | num3 >> 16) >> 8 | (num3 << 16 | (num3 & 65280U)) << 8);
			}
			uint constantCount = this.ReadDWORD(reader);
			uint constantOffset = this.ReadDWORD(reader);
			uint flags = this.ReadDWORD(reader);
			uint targetOffset = this.ReadDWORD(reader);
			ShaderConstantTable shaderConstantTable = new ShaderConstantTable(num, num2, num3, constantCount, constantOffset, flags, targetOffset);
			shaderConstantTable.Creator = this.ReadSimpleString(reader, (uint)((int)((ulong)shaderConstantTable.CreatorOffset + (ulong)position)));
			shaderConstantTable.Target = this.ReadSimpleString(reader, (uint)((int)((ulong)shaderConstantTable.TargetOffset + (ulong)position)));
			uint constantCount2 = shaderConstantTable.ConstantCount;
			ShaderConstantInfo[] array = new ShaderConstantInfo[constantCount2];
			shaderConstantTable.Constants = array;
			reader.BaseStream.Seek((long)((ulong)shaderConstantTable.ConstantOffset + (ulong)position), SeekOrigin.Begin);
			uint num4 = 0U;
			if (0U < constantCount2)
			{
				uint constantCount3 = shaderConstantTable.ConstantCount;
				do
				{
					array[(int)num4] = this.ReadShaderConstantInfo(reader, (ulong)position);
					num4 += 1U;
				}
				while (num4 < constantCount3);
			}
			reader.BaseStream.Seek(position, SeekOrigin.Begin);
			return shaderConstantTable;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00007C6C File Offset: 0x0000706C
		private ShaderConstantInfo ReadShaderConstantInfo(BinaryReader reader, ulong tableOffset)
		{
			uint num = (uint)reader.ReadInt32();
			if (this._forXBox360)
			{
				num = (((num & 16711680U) | num >> 16) >> 8 | (num << 16 | (num & 65280U)) << 8);
			}
			ushort num2 = (ushort)reader.ReadInt16();
			if (this._forXBox360)
			{
				num2 = (ushort)((uint)((ushort)(num2 << 8)) | (uint)num2 >> 8);
			}
			RegisterSet registerSet = (RegisterSet)num2;
			ushort num3 = (ushort)reader.ReadInt16();
			if (this._forXBox360)
			{
				num3 = (ushort)((uint)((ushort)(num3 << 8)) | (uint)num3 >> 8);
			}
			ushort num4 = (ushort)reader.ReadInt16();
			if (this._forXBox360)
			{
				num4 = (ushort)((uint)((ushort)(num4 << 8)) | (uint)num4 >> 8);
			}
			ushort num5 = (ushort)reader.ReadInt16();
			if (this._forXBox360)
			{
				num5 = (ushort)((uint)((ushort)(num5 << 8)) | (uint)num5 >> 8);
			}
			uint typeInfoOffset = this.ReadDWORD(reader);
			uint defaultValue = this.ReadDWORD(reader);
			ShaderConstantInfo shaderConstantInfo = new ShaderConstantInfo(num, registerSet, num3, num4, num5, typeInfoOffset, defaultValue);
			long position = reader.BaseStream.Position;
			shaderConstantInfo.Name = this.ReadSimpleString(reader, (uint)((ulong)shaderConstantInfo.NameOffset + tableOffset));
			reader.BaseStream.Seek(position, SeekOrigin.Begin);
			return shaderConstantInfo;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00007D74 File Offset: 0x00007174
		private STypeHeader ReadSTypeHeader(uint offset)
		{
			long position = this.LocalDataReader.BaseStream.Position;
			this.LocalDataReader.BaseStream.Seek((long)((ulong)offset), SeekOrigin.Begin);
			uint num = (uint)this.LocalDataReader.ReadInt32();
			if (this._forXBox360)
			{
				num = (((num & 16711680U) | num >> 16) >> 8 | ((num & 65280U) | num << 16) << 8);
			}
			uint num2 = (uint)this.LocalDataReader.ReadInt32();
			if (this._forXBox360)
			{
				num2 = (((num2 & 16711680U) | num2 >> 16) >> 8 | ((num2 & 65280U) | num2 << 16) << 8);
			}
			uint num3 = (uint)this.LocalDataReader.ReadInt32();
			if (this._forXBox360)
			{
				num3 = (((num3 & 16711680U) | num3 >> 16) >> 8 | (num3 << 16 | (num3 & 65280U)) << 8);
			}
			uint num4 = (uint)this.LocalDataReader.ReadInt32();
			if (this._forXBox360)
			{
				num4 = (((num4 & 16711680U) | num4 >> 16) >> 8 | (num4 << 16 | (num4 & 65280U)) << 8);
			}
			uint elementCount = this.ReadDWORD(this.LocalDataReader);
			STypeHeader stypeHeader = new STypeHeader((ParameterType)num, (ParameterClass)num2, num3, num4, elementCount);
			stypeHeader.Name = this.ReadLocalDataString(stypeHeader.NameOffset);
			stypeHeader.Semantic = this.ReadLocalDataString(stypeHeader.SemanticOffset);
			stypeHeader.BlockAdvance = 0U;
			if (stypeHeader.Class == ParameterClass.Object)
			{
				ParameterType type = stypeHeader.Type;
				if (type - ParameterType.Sampler <= 6)
				{
					uint elementCount2 = stypeHeader.ElementCount;
					uint blockAdvance;
					if (elementCount2 == 0U)
					{
						blockAdvance = 1U;
					}
					else
					{
						blockAdvance = elementCount2;
					}
					stypeHeader.BlockAdvance = blockAdvance;
				}
			}
			this.LocalDataReader.BaseStream.Seek(position, SeekOrigin.Begin);
			return stypeHeader;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00007834 File Offset: 0x00006C34
		private uint ReadDWORD(BinaryReader reader)
		{
			uint num = (uint)reader.ReadInt32();
			if (this._forXBox360)
			{
				num = (((num & 16711680U) | num >> 16) >> 8 | ((num & 65280U) | num << 16) << 8);
			}
			return num;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00007F0C File Offset: 0x0000730C
		private uint ReadDWORD()
		{
			uint num = (uint)this._effectReader.ReadInt32();
			if (this._forXBox360)
			{
				num = (((num & 16711680U) | num >> 16) >> 8 | ((num & 65280U) | num << 16) << 8);
			}
			return num;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00007874 File Offset: 0x00006C74
		private ushort ReadWORD(BinaryReader reader)
		{
			ushort num = (ushort)reader.ReadInt16();
			if (this._forXBox360)
			{
				num = (ushort)((uint)((ushort)(num << 8)) | (uint)num >> 8);
			}
			return num;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000078A0 File Offset: 0x00006CA0
		private byte[] ReadBytes(int count)
		{
			byte[] result = this._effectReader.ReadBytes(count);
			BinaryReader effectReader = this._effectReader;
			int num = (int)(effectReader.BaseStream.Position % 4L);
			if (num > 0)
			{
				effectReader.BaseStream.Seek((long)(4 - num), SeekOrigin.Current);
			}
			return result;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000078EC File Offset: 0x00006CEC
		private string ReadString(BinaryReader reader)
		{
			uint num = (uint)reader.ReadInt32();
			if (this._forXBox360)
			{
				num = (((num & 16711680U) | num >> 16) >> 8 | ((num & 65280U) | num << 16) << 8);
			}
			byte[] bytes = reader.ReadBytes((int)num);
			int num2 = (int)(reader.BaseStream.Position % 4L);
			if (num2 > 0)
			{
				reader.BaseStream.Seek((long)(4 - num2), SeekOrigin.Current);
			}
			char[] trimChars = new char[]
			{
				'\0'
			};
			return Encoding.ASCII.GetString(bytes).TrimEnd(trimChars);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000797C File Offset: 0x00006D7C
		private string ReadLocalDataString(uint offset)
		{
			long position = this.LocalDataReader.BaseStream.Position;
			this.LocalDataReader.BaseStream.Seek((long)((ulong)offset), SeekOrigin.Begin);
			string result = this.ReadString(this.LocalDataReader);
			this.LocalDataReader.BaseStream.Seek(position, SeekOrigin.Begin);
			return result;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000073EC File Offset: 0x000067EC
		private string ReadSimpleString(BinaryReader reader, uint offset)
		{
			reader.BaseStream.Seek((long)((ulong)offset), SeekOrigin.Begin);
			List<byte> list = new List<byte>();
			byte b = reader.ReadByte();
			if (b != 0)
			{
				do
				{
					list.Add(b);
					b = reader.ReadByte();
				}
				while (b != 0);
			}
			int num = (int)(reader.BaseStream.Position % 4L);
			if (num > 0)
			{
				reader.BaseStream.Seek((long)(4 - num), SeekOrigin.Current);
			}
			return Encoding.ASCII.GetString(list.ToArray());
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00007494 File Offset: 0x00006894
		private ushort FixEndianess(ushort i)
		{
			return (ushort)((uint)((ushort)(i << 8)) | (uint)i >> 8);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00007464 File Offset: 0x00006864
		private uint FixEndianess(uint i)
		{
			return ((i & 16711680U) | i >> 16) >> 8 | ((i & 65280U) | i << 16) << 8;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000085A8 File Offset: 0x000079A8
		private void WriteEffectFlags(BinaryWriter writer)
		{
			uint value = 3169848271U;
			if (this._forXBox360)
			{
				value = 3473666236U;
			}
			writer.Write(value);
			int num = 0;
			EffectTechnique[] techniques = this.Techniques;
			int num2 = 0;
			int num3 = techniques.Length;
			if (0 < num3)
			{
				do
				{
					num = techniques[num2].Passes.Length + num;
					num2++;
				}
				while (num2 < num3);
			}
			uint num4 = (uint)(num * 8 + 8);
			if (this._forXBox360)
			{
				num4 = (((num4 & 16711680U) | num4 >> 16) >> 8 | (num4 << 16 | (num4 & 65280U)) << 8);
			}
			writer.Write(num4);
			EffectTechnique[] techniques2 = this.Techniques;
			int num5 = 0;
			if (0 < techniques2.Length)
			{
				do
				{
					EffectPass[] passes = techniques2[num5].Passes;
					int num6 = 0;
					if (0 < passes.Length)
					{
						do
						{
							EffectStateFlags effectStateFlags;
							uint num7;
							this.GetEffectFlags(passes[num6], out effectStateFlags, out num7);
							uint value2 = (uint)effectStateFlags;
							if (this._forXBox360)
							{
								value2 = (uint)(((effectStateFlags & (EffectStateFlags)16711680U) | effectStateFlags >> 16) >> 8 | (uint)((effectStateFlags & (EffectStateFlags.Sampler5 | EffectStateFlags.Sampler6 | EffectStateFlags.Sampler7 | EffectStateFlags.Sampler8 | EffectStateFlags.Sampler9 | EffectStateFlags.Sampler10 | EffectStateFlags.Sampler11 | EffectStateFlags.Sampler12)) | (uint)effectStateFlags << 16) << 8);
							}
							writer.Write(value2);
							uint value3 = num7;
							if (this._forXBox360)
							{
								value3 = (((num7 & 16711680U) | num7 >> 16) >> 8 | ((num7 & 65280U) | num7 << 16) << 8);
							}
							writer.Write(value3);
							num6++;
						}
						while (num6 < passes.Length);
					}
					num5++;
				}
				while (num5 < techniques2.Length);
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000074B0 File Offset: 0x000068B0
		private void WriteDWORD(BinaryWriter writer, uint dword)
		{
			if (this._forXBox360)
			{
				dword = (((dword & 16711680U) | dword >> 16) >> 8 | ((dword & 65280U) | dword << 16) << 8);
			}
			writer.Write(dword);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00007F54 File Offset: 0x00007354
		private void GetEffectFlags(EffectPass pass, out EffectStateFlags flags, out uint textureFlags)
		{
			flags = EffectStateFlags.None;
			textureFlags = 0U;
			int num = this._forXBox360 ? 16 : 257;
			List<EffectAssignment>.Enumerator enumerator = pass.Assignments.GetEnumerator();
			if (enumerator.MoveNext())
			{
				EffectAssignment effectAssignment;
				EffectStateEntry effectStateEntry;
				for (;;)
				{
					effectAssignment = enumerator.Current;
					effectStateEntry = this.FindEffectStateEntry((int)effectAssignment.State);
					uint index = effectAssignment.Index;
					int num2 = (int)(index - (uint)num);
					EffectStateCategory category = effectStateEntry.Category;
					switch (category)
					{
					case EffectStateCategory.Obsolete:
						goto IL_10F;
					case EffectStateCategory.Blend:
						flags |= EffectStateFlags.Blend;
						goto IL_E4;
					case EffectStateCategory.DepthStencil:
						flags |= EffectStateFlags.DepthStencil;
						goto IL_E4;
					case EffectStateCategory.Rasterizer:
						flags |= EffectStateFlags.Rasterizer;
						goto IL_E4;
					case EffectStateCategory.Sampler:
						if (index < 16U)
						{
							flags |= (EffectStateFlags)(8 << (int)index);
							goto IL_E4;
						}
						if (num2 <= 3)
						{
							flags |= (EffectStateFlags)(524288 << num2);
							goto IL_E4;
						}
						goto IL_139;
					case EffectStateCategory.Texture:
						if (index < 16U)
						{
							textureFlags |= 1U << (int)index;
							goto IL_E4;
						}
						if (num2 <= 3)
						{
							textureFlags |= 1U << num2 + 16;
							goto IL_E4;
						}
						goto IL_172;
					case EffectStateCategory.Other:
						goto IL_E4;
					}
					break;
					IL_E4:
					if (category != EffectStateCategory.Texture && category != EffectStateCategory.Other)
					{
						this.ValidateRenderStateValue(effectStateEntry.Name, effectAssignment);
					}
					if (!enumerator.MoveNext())
					{
						goto Block_9;
					}
				}
				throw new Exception(Resources.EffectPostProcessorUnknownEffectState);
				Block_9:
				return;
				IL_10F:
				object[] args = new object[]
				{
					effectStateEntry.Name
				};
				throw new Exception(string.Format(CultureInfo.CurrentCulture, Resources.EffectPostProcessorObsoleteStateUsed, args));
				IL_139:
				object[] args2 = new object[]
				{
					effectAssignment.Index,
					effectStateEntry.Name
				};
				throw new Exception(string.Format(CultureInfo.CurrentCulture, Resources.EffectPostProcessorInvalidSamplerIndex, args2));
				IL_172:
				object[] args3 = new object[]
				{
					effectAssignment.Index,
					effectStateEntry.Name
				};
				throw new Exception(string.Format(CultureInfo.CurrentCulture, Resources.EffectPostProcessorInvalidSamplerIndex, args3));
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000073B4 File Offset: 0x000067B4
		private void DWORDAlign(BinaryReader reader)
		{
			int num = (int)(reader.BaseStream.Position % 4L);
			if (num > 0)
			{
				reader.BaseStream.Seek((long)(4 - num), SeekOrigin.Current);
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000074F0 File Offset: 0x000068F0
		private EffectStateEntry FindEffectStateEntry(int state)
		{
			EffectStateEntry[] array = EffectPostProcessor.s_effectStateTable;
			int num = 0;
			int num2 = array.Length;
			if (0 < num2)
			{
				bool forXBox = this._forXBox360;
				do
				{
					EffectStateEntry effectStateEntry = array[num];
					EffectStateEntry effectStateEntry2 = effectStateEntry;
					if (forXBox)
					{
						if (effectStateEntry2.XBox360State == state)
						{
							return effectStateEntry;
						}
					}
					else if (effectStateEntry2.WindowsState == state)
					{
						return effectStateEntry;
					}
					num++;
				}
				while (num < num2);
			}
			throw new Exception(Resources.EffectPostProcessorUnknownEffectState);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000755C File Offset: 0x0000695C
		[return: MarshalAs(UnmanagedType.U1)]
		private bool FindEffectStateValues(string name, out EffectStateValues result)
		{
			EffectStateValues[] array = EffectPostProcessor.s_renderStateValuesTable;
			int num = 0;
			if (0 < array.Length)
			{
				EffectStateValues effectStateValues;
				do
				{
					effectStateValues = array[num];
					if (effectStateValues.Name == name)
					{
						goto IL_34;
					}
					num++;
				}
				while (num < array.Length);
				return false;
				IL_34:
				result = effectStateValues;
				return true;
			}
			return false;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000269C File Offset: 0x00001A9C
		// Note: this type is marked as 'beforefieldinit'.
		static EffectPostProcessor()
		{
			EffectStateEntry effectStateEntry;
			effectStateEntry.Name = "MinMipLevel";
			effectStateEntry.Category = EffectStateCategory.Obsolete;
			effectStateEntry.WindowsState = -1;
			effectStateEntry.XBox360State = 124;
			EffectPostProcessor.s_effectStateTable[0] = effectStateEntry;
			EffectStateEntry effectStateEntry2;
			effectStateEntry2.Name = "ViewportEnable";
			effectStateEntry2.Category = EffectStateCategory.Obsolete;
			effectStateEntry2.WindowsState = -1;
			effectStateEntry2.XBox360State = 66;
			EffectPostProcessor.s_effectStateTable[1] = effectStateEntry2;
			EffectStateEntry effectStateEntry3;
			effectStateEntry3.Name = "TessellationMode";
			effectStateEntry3.Category = EffectStateCategory.Obsolete;
			effectStateEntry3.WindowsState = -1;
			effectStateEntry3.XBox360State = 65;
			EffectPostProcessor.s_effectStateTable[2] = effectStateEntry3;
			EffectStateEntry effectStateEntry4;
			effectStateEntry4.Name = "HalfPixelOffset";
			effectStateEntry4.Category = EffectStateCategory.Obsolete;
			effectStateEntry4.WindowsState = -1;
			effectStateEntry4.XBox360State = 71;
			EffectPostProcessor.s_effectStateTable[3] = effectStateEntry4;
			EffectStateEntry effectStateEntry5;
			effectStateEntry5.Name = "PrimitiveResetEnable";
			effectStateEntry5.Category = EffectStateCategory.Obsolete;
			effectStateEntry5.WindowsState = -1;
			effectStateEntry5.XBox360State = 72;
			EffectPostProcessor.s_effectStateTable[4] = effectStateEntry5;
			EffectStateEntry effectStateEntry6;
			effectStateEntry6.Name = "PrimitiveResetIndex";
			effectStateEntry6.Category = EffectStateCategory.Obsolete;
			effectStateEntry6.WindowsState = -1;
			effectStateEntry6.XBox360State = 73;
			EffectPostProcessor.s_effectStateTable[5] = effectStateEntry6;
			EffectStateEntry effectStateEntry7;
			effectStateEntry7.Name = "AlphaToMaskEnable";
			effectStateEntry7.Category = EffectStateCategory.Obsolete;
			effectStateEntry7.WindowsState = -1;
			effectStateEntry7.XBox360State = 74;
			EffectPostProcessor.s_effectStateTable[6] = effectStateEntry7;
			EffectStateEntry effectStateEntry8;
			effectStateEntry8.Name = "AlphaToMaskOffsets";
			effectStateEntry8.Category = EffectStateCategory.Obsolete;
			effectStateEntry8.WindowsState = -1;
			effectStateEntry8.XBox360State = 75;
			EffectPostProcessor.s_effectStateTable[7] = effectStateEntry8;
			EffectStateEntry effectStateEntry9;
			effectStateEntry9.Name = "GuardBand_X";
			effectStateEntry9.Category = EffectStateCategory.Obsolete;
			effectStateEntry9.WindowsState = -1;
			effectStateEntry9.XBox360State = 76;
			EffectPostProcessor.s_effectStateTable[8] = effectStateEntry9;
			EffectStateEntry effectStateEntry10;
			effectStateEntry10.Name = "GuardBand_Y";
			effectStateEntry10.Category = EffectStateCategory.Obsolete;
			effectStateEntry10.WindowsState = -1;
			effectStateEntry10.XBox360State = 77;
			EffectPostProcessor.s_effectStateTable[9] = effectStateEntry10;
			EffectStateEntry effectStateEntry11;
			effectStateEntry11.Name = "DiscardBand_X";
			effectStateEntry11.Category = EffectStateCategory.Obsolete;
			effectStateEntry11.WindowsState = -1;
			effectStateEntry11.XBox360State = 78;
			EffectPostProcessor.s_effectStateTable[10] = effectStateEntry11;
			EffectStateEntry effectStateEntry12;
			effectStateEntry12.Name = "DiscardBand_Y";
			effectStateEntry12.Category = EffectStateCategory.Obsolete;
			effectStateEntry12.WindowsState = -1;
			effectStateEntry12.XBox360State = 79;
			EffectPostProcessor.s_effectStateTable[11] = effectStateEntry12;
			EffectStateEntry effectStateEntry13;
			effectStateEntry13.Name = "HiStencilEnable";
			effectStateEntry13.Category = EffectStateCategory.Obsolete;
			effectStateEntry13.WindowsState = -1;
			effectStateEntry13.XBox360State = 80;
			EffectPostProcessor.s_effectStateTable[12] = effectStateEntry13;
			EffectStateEntry effectStateEntry14;
			effectStateEntry14.Name = "HiStencilFunc";
			effectStateEntry14.Category = EffectStateCategory.Obsolete;
			effectStateEntry14.WindowsState = -1;
			effectStateEntry14.XBox360State = 82;
			EffectPostProcessor.s_effectStateTable[13] = effectStateEntry14;
			EffectStateEntry effectStateEntry15;
			effectStateEntry15.Name = "HiStencilRef";
			effectStateEntry15.Category = EffectStateCategory.Obsolete;
			effectStateEntry15.WindowsState = -1;
			effectStateEntry15.XBox360State = 83;
			EffectPostProcessor.s_effectStateTable[14] = effectStateEntry15;
			EffectStateEntry effectStateEntry16;
			effectStateEntry16.Name = "HiStencilWriteEnable";
			effectStateEntry16.Category = EffectStateCategory.Obsolete;
			effectStateEntry16.WindowsState = -1;
			effectStateEntry16.XBox360State = 81;
			EffectPostProcessor.s_effectStateTable[15] = effectStateEntry16;
			EffectStateEntry effectStateEntry17;
			effectStateEntry17.Name = "HiZEnable";
			effectStateEntry17.Category = EffectStateCategory.Obsolete;
			effectStateEntry17.WindowsState = -1;
			effectStateEntry17.XBox360State = 86;
			EffectPostProcessor.s_effectStateTable[16] = effectStateEntry17;
			EffectStateEntry effectStateEntry18;
			effectStateEntry18.Name = "HiZWriteEnable";
			effectStateEntry18.Category = EffectStateCategory.Obsolete;
			effectStateEntry18.WindowsState = -1;
			effectStateEntry18.XBox360State = 87;
			EffectPostProcessor.s_effectStateTable[17] = effectStateEntry18;
			EffectStateEntry effectStateEntry19;
			effectStateEntry19.Name = "PresentInterval";
			effectStateEntry19.Category = EffectStateCategory.Obsolete;
			effectStateEntry19.WindowsState = -1;
			effectStateEntry19.XBox360State = 84;
			EffectPostProcessor.s_effectStateTable[18] = effectStateEntry19;
			EffectStateEntry effectStateEntry20;
			effectStateEntry20.Name = "PresentImmediateThreshold";
			effectStateEntry20.Category = EffectStateCategory.Obsolete;
			effectStateEntry20.WindowsState = -1;
			effectStateEntry20.XBox360State = 85;
			EffectPostProcessor.s_effectStateTable[19] = effectStateEntry20;
			EffectStateEntry effectStateEntry21;
			effectStateEntry21.Name = "LineWidth";
			effectStateEntry21.Category = EffectStateCategory.Obsolete;
			effectStateEntry21.WindowsState = -1;
			effectStateEntry21.XBox360State = 89;
			EffectPostProcessor.s_effectStateTable[20] = effectStateEntry21;
			EffectStateEntry effectStateEntry22;
			effectStateEntry22.Name = "HighPrecisionBlendEnable";
			effectStateEntry22.Category = EffectStateCategory.Obsolete;
			effectStateEntry22.WindowsState = -1;
			effectStateEntry22.XBox360State = 67;
			EffectPostProcessor.s_effectStateTable[21] = effectStateEntry22;
			EffectStateEntry effectStateEntry23;
			effectStateEntry23.Name = "HighPrecisionBlendEnable1";
			effectStateEntry23.Category = EffectStateCategory.Obsolete;
			effectStateEntry23.WindowsState = -1;
			effectStateEntry23.XBox360State = 68;
			EffectPostProcessor.s_effectStateTable[22] = effectStateEntry23;
			EffectStateEntry effectStateEntry24;
			effectStateEntry24.Name = "HighPrecisionBlendEnable2";
			effectStateEntry24.Category = EffectStateCategory.Obsolete;
			effectStateEntry24.WindowsState = -1;
			effectStateEntry24.XBox360State = 69;
			EffectPostProcessor.s_effectStateTable[23] = effectStateEntry24;
			EffectStateEntry effectStateEntry25;
			effectStateEntry25.Name = "HighPrecisionBlendEnable3";
			effectStateEntry25.Category = EffectStateCategory.Obsolete;
			effectStateEntry25.WindowsState = -1;
			effectStateEntry25.XBox360State = 70;
			EffectPostProcessor.s_effectStateTable[24] = effectStateEntry25;
			EffectStateEntry effectStateEntry26;
			effectStateEntry26.Name = "CCW_StencilRef";
			effectStateEntry26.Category = EffectStateCategory.Obsolete;
			effectStateEntry26.WindowsState = -1;
			effectStateEntry26.XBox360State = 53;
			EffectPostProcessor.s_effectStateTable[25] = effectStateEntry26;
			EffectStateEntry effectStateEntry27;
			effectStateEntry27.Name = "CCW_StencilMask";
			effectStateEntry27.Category = EffectStateCategory.Obsolete;
			effectStateEntry27.WindowsState = -1;
			effectStateEntry27.XBox360State = 54;
			EffectPostProcessor.s_effectStateTable[26] = effectStateEntry27;
			EffectStateEntry effectStateEntry28;
			effectStateEntry28.Name = "CCW_StencilWriteMask";
			effectStateEntry28.Category = EffectStateCategory.Obsolete;
			effectStateEntry28.WindowsState = -1;
			effectStateEntry28.XBox360State = 55;
			EffectPostProcessor.s_effectStateTable[27] = effectStateEntry28;
			EffectStateEntry effectStateEntry29;
			effectStateEntry29.Name = "MagFilterZ";
			effectStateEntry29.Category = EffectStateCategory.Obsolete;
			effectStateEntry29.WindowsState = -1;
			effectStateEntry29.XBox360State = 121;
			EffectPostProcessor.s_effectStateTable[28] = effectStateEntry29;
			EffectStateEntry effectStateEntry30;
			effectStateEntry30.Name = "MinFilterZ";
			effectStateEntry30.Category = EffectStateCategory.Obsolete;
			effectStateEntry30.WindowsState = -1;
			effectStateEntry30.XBox360State = 122;
			EffectPostProcessor.s_effectStateTable[29] = effectStateEntry30;
			EffectStateEntry effectStateEntry31;
			effectStateEntry31.Name = "SeparateZFilterEnable";
			effectStateEntry31.Category = EffectStateCategory.Obsolete;
			effectStateEntry31.WindowsState = -1;
			effectStateEntry31.XBox360State = 123;
			EffectPostProcessor.s_effectStateTable[30] = effectStateEntry31;
			EffectStateEntry effectStateEntry32;
			effectStateEntry32.Name = "TriLinearThreshold";
			effectStateEntry32.Category = EffectStateCategory.Obsolete;
			effectStateEntry32.WindowsState = -1;
			effectStateEntry32.XBox360State = 125;
			EffectPostProcessor.s_effectStateTable[31] = effectStateEntry32;
			EffectStateEntry effectStateEntry33;
			effectStateEntry33.Name = "AnisotropyBias";
			effectStateEntry33.Category = EffectStateCategory.Obsolete;
			effectStateEntry33.WindowsState = -1;
			effectStateEntry33.XBox360State = 126;
			EffectPostProcessor.s_effectStateTable[32] = effectStateEntry33;
			EffectStateEntry effectStateEntry34;
			effectStateEntry34.Name = "HGradientExpBias";
			effectStateEntry34.Category = EffectStateCategory.Obsolete;
			effectStateEntry34.WindowsState = -1;
			effectStateEntry34.XBox360State = 127;
			EffectPostProcessor.s_effectStateTable[33] = effectStateEntry34;
			EffectStateEntry effectStateEntry35;
			effectStateEntry35.Name = "VGradientExpBias";
			effectStateEntry35.Category = EffectStateCategory.Obsolete;
			effectStateEntry35.WindowsState = -1;
			effectStateEntry35.XBox360State = 128;
			EffectPostProcessor.s_effectStateTable[34] = effectStateEntry35;
			EffectStateEntry effectStateEntry36;
			effectStateEntry36.Name = "WhiteBorderColorW";
			effectStateEntry36.Category = EffectStateCategory.Obsolete;
			effectStateEntry36.WindowsState = -1;
			effectStateEntry36.XBox360State = 129;
			EffectPostProcessor.s_effectStateTable[35] = effectStateEntry36;
			EffectStateEntry effectStateEntry37;
			effectStateEntry37.Name = "PointBorderEnable";
			effectStateEntry37.Category = EffectStateCategory.Obsolete;
			effectStateEntry37.WindowsState = -1;
			effectStateEntry37.XBox360State = 130;
			EffectPostProcessor.s_effectStateTable[36] = effectStateEntry37;
			EffectStateEntry effectStateEntry38;
			effectStateEntry38.Name = "PatchEdgeStyle";
			effectStateEntry38.Category = EffectStateCategory.Obsolete;
			effectStateEntry38.WindowsState = 70;
			effectStateEntry38.XBox360State = -1;
			EffectPostProcessor.s_effectStateTable[37] = effectStateEntry38;
			EffectStateEntry effectStateEntry39;
			effectStateEntry39.Name = "DebugMonitorToken";
			effectStateEntry39.Category = EffectStateCategory.Obsolete;
			effectStateEntry39.WindowsState = 71;
			effectStateEntry39.XBox360State = -1;
			EffectPostProcessor.s_effectStateTable[38] = effectStateEntry39;
			EffectStateEntry effectStateEntry40 = new EffectStateEntry("PositionDegree", EffectStateCategory.Obsolete, 76, -1);
			EffectPostProcessor.s_effectStateTable[39] = effectStateEntry40;
			EffectStateEntry effectStateEntry41 = new EffectStateEntry("NormalDegree", EffectStateCategory.Obsolete, 77, -1);
			EffectPostProcessor.s_effectStateTable[40] = effectStateEntry41;
			EffectStateEntry effectStateEntry42 = new EffectStateEntry("AntiAliasedLineEnable", EffectStateCategory.Obsolete, 80, -1);
			EffectPostProcessor.s_effectStateTable[41] = effectStateEntry42;
			EffectStateEntry effectStateEntry43 = new EffectStateEntry("AdaptiveTess_X", EffectStateCategory.Obsolete, 83, -1);
			EffectPostProcessor.s_effectStateTable[42] = effectStateEntry43;
			EffectStateEntry effectStateEntry44 = new EffectStateEntry("AdaptiveTess_Y", EffectStateCategory.Obsolete, 84, -1);
			EffectPostProcessor.s_effectStateTable[43] = effectStateEntry44;
			EffectStateEntry effectStateEntry45 = new EffectStateEntry("AdaptiveTess_Z", EffectStateCategory.Obsolete, 85, -1);
			EffectPostProcessor.s_effectStateTable[44] = effectStateEntry45;
			EffectStateEntry effectStateEntry46 = new EffectStateEntry("AdaptiveTess_W", EffectStateCategory.Obsolete, 86, -1);
			EffectPostProcessor.s_effectStateTable[45] = effectStateEntry46;
			EffectStateEntry effectStateEntry47 = new EffectStateEntry("EnableAdaptiveTessellation", EffectStateCategory.Obsolete, 87, -1);
			EffectPostProcessor.s_effectStateTable[46] = effectStateEntry47;
			EffectStateEntry effectStateEntry48 = new EffectStateEntry("PatchSegments", EffectStateCategory.Obsolete, 121, 90);
			EffectPostProcessor.s_effectStateTable[47] = effectStateEntry48;
			EffectStateEntry effectStateEntry49 = new EffectStateEntry("FVF", EffectStateCategory.Obsolete, 122, 91);
			EffectPostProcessor.s_effectStateTable[48] = effectStateEntry49;
			EffectStateEntry effectStateEntry50 = new EffectStateEntry("MinTessellationLevel", EffectStateCategory.Obsolete, 81, 46);
			EffectPostProcessor.s_effectStateTable[49] = effectStateEntry50;
			EffectStateEntry effectStateEntry51 = new EffectStateEntry("MaxTessellationLevel", EffectStateCategory.Obsolete, 82, 47);
			EffectPostProcessor.s_effectStateTable[50] = effectStateEntry51;
			EffectStateEntry effectStateEntry52 = new EffectStateEntry("sRGBWriteEnable", EffectStateCategory.Obsolete, 97, -1);
			EffectPostProcessor.s_effectStateTable[51] = effectStateEntry52;
			EffectStateEntry effectStateEntry53 = new EffectStateEntry("ShadeMode", EffectStateCategory.Obsolete, 2, -1);
			EffectPostProcessor.s_effectStateTable[52] = effectStateEntry53;
			EffectStateEntry effectStateEntry54 = new EffectStateEntry("DitherEnable", EffectStateCategory.Obsolete, 12, -1);
			EffectPostProcessor.s_effectStateTable[53] = effectStateEntry54;
			EffectStateEntry effectStateEntry55 = new EffectStateEntry("FogEnable", EffectStateCategory.Obsolete, 14, -1);
			EffectPostProcessor.s_effectStateTable[54] = effectStateEntry55;
			EffectStateEntry effectStateEntry56 = new EffectStateEntry("SpecularEnable", EffectStateCategory.Obsolete, 15, -1);
			EffectPostProcessor.s_effectStateTable[55] = effectStateEntry56;
			EffectStateEntry effectStateEntry57 = new EffectStateEntry("FogColor", EffectStateCategory.Obsolete, 16, -1);
			EffectPostProcessor.s_effectStateTable[56] = effectStateEntry57;
			EffectStateEntry effectStateEntry58 = new EffectStateEntry("FogTableMode", EffectStateCategory.Obsolete, 17, -1);
			EffectPostProcessor.s_effectStateTable[57] = effectStateEntry58;
			EffectStateEntry effectStateEntry59 = new EffectStateEntry("FogStart", EffectStateCategory.Obsolete, 18, -1);
			EffectPostProcessor.s_effectStateTable[58] = effectStateEntry59;
			EffectStateEntry effectStateEntry60 = new EffectStateEntry("FogEnd", EffectStateCategory.Obsolete, 19, -1);
			EffectPostProcessor.s_effectStateTable[59] = effectStateEntry60;
			EffectStateEntry effectStateEntry61 = new EffectStateEntry("FogDensity", EffectStateCategory.Obsolete, 20, -1);
			EffectPostProcessor.s_effectStateTable[60] = effectStateEntry61;
			EffectStateEntry effectStateEntry62 = new EffectStateEntry("RangeFogenable", EffectStateCategory.Obsolete, 21, -1);
			EffectPostProcessor.s_effectStateTable[61] = effectStateEntry62;
			EffectStateEntry effectStateEntry63 = new EffectStateEntry("TextureFactor", EffectStateCategory.Obsolete, 30, -1);
			EffectPostProcessor.s_effectStateTable[62] = effectStateEntry63;
			EffectStateEntry effectStateEntry64 = new EffectStateEntry("Wrap0", EffectStateCategory.Obsolete, 31, 19);
			EffectPostProcessor.s_effectStateTable[63] = effectStateEntry64;
			EffectStateEntry effectStateEntry65 = new EffectStateEntry("Wrap1", EffectStateCategory.Obsolete, 32, 20);
			EffectPostProcessor.s_effectStateTable[64] = effectStateEntry65;
			EffectStateEntry effectStateEntry66 = new EffectStateEntry("Wrap2", EffectStateCategory.Obsolete, 33, 21);
			EffectPostProcessor.s_effectStateTable[65] = effectStateEntry66;
			EffectStateEntry effectStateEntry67 = new EffectStateEntry("Wrap3", EffectStateCategory.Obsolete, 34, 22);
			EffectPostProcessor.s_effectStateTable[66] = effectStateEntry67;
			EffectStateEntry effectStateEntry68 = new EffectStateEntry("Wrap4", EffectStateCategory.Obsolete, 35, 23);
			EffectPostProcessor.s_effectStateTable[67] = effectStateEntry68;
			EffectStateEntry effectStateEntry69 = new EffectStateEntry("Wrap5", EffectStateCategory.Obsolete, 36, 24);
			EffectPostProcessor.s_effectStateTable[68] = effectStateEntry69;
			EffectStateEntry effectStateEntry70 = new EffectStateEntry("Wrap6", EffectStateCategory.Obsolete, 37, 25);
			EffectPostProcessor.s_effectStateTable[69] = effectStateEntry70;
			EffectStateEntry effectStateEntry71 = new EffectStateEntry("Wrap7", EffectStateCategory.Obsolete, 38, 26);
			EffectPostProcessor.s_effectStateTable[70] = effectStateEntry71;
			EffectStateEntry effectStateEntry72 = new EffectStateEntry("Wrap8", EffectStateCategory.Obsolete, 39, 27);
			EffectPostProcessor.s_effectStateTable[71] = effectStateEntry72;
			EffectStateEntry effectStateEntry73 = new EffectStateEntry("Wrap9", EffectStateCategory.Obsolete, 40, 28);
			EffectPostProcessor.s_effectStateTable[72] = effectStateEntry73;
			EffectStateEntry effectStateEntry74 = new EffectStateEntry("Wrap10", EffectStateCategory.Obsolete, 41, 29);
			EffectPostProcessor.s_effectStateTable[73] = effectStateEntry74;
			EffectStateEntry effectStateEntry75 = new EffectStateEntry("Wrap11", EffectStateCategory.Obsolete, 42, 30);
			EffectPostProcessor.s_effectStateTable[74] = effectStateEntry75;
			EffectStateEntry effectStateEntry76 = new EffectStateEntry("Wrap12", EffectStateCategory.Obsolete, 43, 31);
			EffectPostProcessor.s_effectStateTable[75] = effectStateEntry76;
			EffectStateEntry effectStateEntry77 = new EffectStateEntry("Wrap13", EffectStateCategory.Obsolete, 44, 32);
			EffectPostProcessor.s_effectStateTable[76] = effectStateEntry77;
			EffectStateEntry effectStateEntry78 = new EffectStateEntry("Wrap14", EffectStateCategory.Obsolete, 45, 33);
			EffectPostProcessor.s_effectStateTable[77] = effectStateEntry78;
			EffectStateEntry effectStateEntry79 = new EffectStateEntry("Wrap15", EffectStateCategory.Obsolete, 46, 34);
			EffectPostProcessor.s_effectStateTable[78] = effectStateEntry79;
			EffectStateEntry effectStateEntry80 = new EffectStateEntry("Lighting", EffectStateCategory.Obsolete, 48, -1);
			EffectPostProcessor.s_effectStateTable[79] = effectStateEntry80;
			EffectStateEntry effectStateEntry81 = new EffectStateEntry("Ambient", EffectStateCategory.Obsolete, 49, -1);
			EffectPostProcessor.s_effectStateTable[80] = effectStateEntry81;
			EffectStateEntry effectStateEntry82 = new EffectStateEntry("FogVertexMode", EffectStateCategory.Obsolete, 50, -1);
			EffectPostProcessor.s_effectStateTable[81] = effectStateEntry82;
			EffectStateEntry effectStateEntry83 = new EffectStateEntry("ColorVertex", EffectStateCategory.Obsolete, 51, -1);
			EffectPostProcessor.s_effectStateTable[82] = effectStateEntry83;
			EffectStateEntry effectStateEntry84 = new EffectStateEntry("LocalViewer", EffectStateCategory.Obsolete, 52, -1);
			EffectPostProcessor.s_effectStateTable[83] = effectStateEntry84;
			EffectStateEntry effectStateEntry85 = new EffectStateEntry("NormalizeNormals", EffectStateCategory.Obsolete, 53, -1);
			EffectPostProcessor.s_effectStateTable[84] = effectStateEntry85;
			EffectStateEntry effectStateEntry86 = new EffectStateEntry("DiffuseMaterialSource", EffectStateCategory.Obsolete, 54, -1);
			EffectPostProcessor.s_effectStateTable[85] = effectStateEntry86;
			EffectStateEntry effectStateEntry87 = new EffectStateEntry("SpecularMaterialSource", EffectStateCategory.Obsolete, 55, -1);
			EffectPostProcessor.s_effectStateTable[86] = effectStateEntry87;
			EffectStateEntry effectStateEntry88 = new EffectStateEntry("AmbientMaterialSource", EffectStateCategory.Obsolete, 56, -1);
			EffectPostProcessor.s_effectStateTable[87] = effectStateEntry88;
			EffectStateEntry effectStateEntry89 = new EffectStateEntry("EmissiveMaterialSource", EffectStateCategory.Obsolete, 57, -1);
			EffectPostProcessor.s_effectStateTable[88] = effectStateEntry89;
			EffectStateEntry effectStateEntry90 = new EffectStateEntry("VertexBlend", EffectStateCategory.Obsolete, 58, -1);
			EffectPostProcessor.s_effectStateTable[89] = effectStateEntry90;
			EffectStateEntry effectStateEntry91 = new EffectStateEntry("PointSize", EffectStateCategory.Obsolete, 60, 36);
			EffectPostProcessor.s_effectStateTable[90] = effectStateEntry91;
			EffectStateEntry effectStateEntry92 = new EffectStateEntry("PointSize_Min", EffectStateCategory.Obsolete, 61, 37);
			EffectPostProcessor.s_effectStateTable[91] = effectStateEntry92;
			EffectStateEntry effectStateEntry93 = new EffectStateEntry("PointSize_Max", EffectStateCategory.Obsolete, 62, 38);
			EffectPostProcessor.s_effectStateTable[92] = effectStateEntry93;
			EffectStateEntry effectStateEntry94 = new EffectStateEntry("PointSpriteEnable", EffectStateCategory.Obsolete, 63, 39);
			EffectPostProcessor.s_effectStateTable[93] = effectStateEntry94;
			EffectStateEntry effectStateEntry95 = new EffectStateEntry("PointScaleEnable", EffectStateCategory.Obsolete, 64, -1);
			EffectPostProcessor.s_effectStateTable[94] = effectStateEntry95;
			EffectStateEntry effectStateEntry96 = new EffectStateEntry("PointScale_A", EffectStateCategory.Obsolete, 65, -1);
			EffectPostProcessor.s_effectStateTable[95] = effectStateEntry96;
			EffectStateEntry effectStateEntry97 = new EffectStateEntry("PointScale_B", EffectStateCategory.Obsolete, 66, -1);
			EffectPostProcessor.s_effectStateTable[96] = effectStateEntry97;
			EffectStateEntry effectStateEntry98 = new EffectStateEntry("PointScale_C", EffectStateCategory.Obsolete, 67, -1);
			EffectPostProcessor.s_effectStateTable[97] = effectStateEntry98;
			EffectStateEntry effectStateEntry99 = new EffectStateEntry("IndexedVertexBlendEnable", EffectStateCategory.Obsolete, 72, -1);
			EffectPostProcessor.s_effectStateTable[98] = effectStateEntry99;
			EffectStateEntry effectStateEntry100 = new EffectStateEntry("TweenFactor", EffectStateCategory.Obsolete, 74, -1);
			EffectPostProcessor.s_effectStateTable[99] = effectStateEntry100;
			EffectStateEntry effectStateEntry101 = new EffectStateEntry("ColorOp", EffectStateCategory.Obsolete, 103, -1);
			EffectPostProcessor.s_effectStateTable[100] = effectStateEntry101;
			EffectStateEntry effectStateEntry102 = new EffectStateEntry("ColorArg0", EffectStateCategory.Obsolete, 104, -1);
			EffectPostProcessor.s_effectStateTable[101] = effectStateEntry102;
			EffectStateEntry effectStateEntry103 = new EffectStateEntry("ColorArg1", EffectStateCategory.Obsolete, 105, -1);
			EffectPostProcessor.s_effectStateTable[102] = effectStateEntry103;
			EffectStateEntry effectStateEntry104 = new EffectStateEntry("ColorArg2", EffectStateCategory.Obsolete, 106, -1);
			EffectPostProcessor.s_effectStateTable[103] = effectStateEntry104;
			EffectStateEntry effectStateEntry105 = new EffectStateEntry("AlphaOp", EffectStateCategory.Obsolete, 107, -1);
			EffectPostProcessor.s_effectStateTable[104] = effectStateEntry105;
			EffectStateEntry effectStateEntry106 = new EffectStateEntry("AlphaArg0", EffectStateCategory.Obsolete, 108, -1);
			EffectPostProcessor.s_effectStateTable[105] = effectStateEntry106;
			EffectStateEntry effectStateEntry107 = new EffectStateEntry("AlphaArg1", EffectStateCategory.Obsolete, 109, -1);
			EffectPostProcessor.s_effectStateTable[106] = effectStateEntry107;
			EffectStateEntry effectStateEntry108 = new EffectStateEntry("AlphaArg2", EffectStateCategory.Obsolete, 110, -1);
			EffectPostProcessor.s_effectStateTable[107] = effectStateEntry108;
			EffectStateEntry effectStateEntry109 = new EffectStateEntry("ResultArg", EffectStateCategory.Obsolete, 111, -1);
			EffectPostProcessor.s_effectStateTable[108] = effectStateEntry109;
			EffectStateEntry effectStateEntry110 = new EffectStateEntry("BumpEnvMat00", EffectStateCategory.Obsolete, 112, -1);
			EffectPostProcessor.s_effectStateTable[109] = effectStateEntry110;
			EffectStateEntry effectStateEntry111 = new EffectStateEntry("BumpEnvMat01", EffectStateCategory.Obsolete, 113, -1);
			EffectPostProcessor.s_effectStateTable[110] = effectStateEntry111;
			EffectStateEntry effectStateEntry112 = new EffectStateEntry("BumpEnvMat10", EffectStateCategory.Obsolete, 114, -1);
			EffectPostProcessor.s_effectStateTable[111] = effectStateEntry112;
			EffectStateEntry effectStateEntry113 = new EffectStateEntry("BumpEnvMat11", EffectStateCategory.Obsolete, 115, -1);
			EffectPostProcessor.s_effectStateTable[112] = effectStateEntry113;
			EffectStateEntry effectStateEntry114 = new EffectStateEntry("TexCoordIndex", EffectStateCategory.Obsolete, 116, -1);
			EffectPostProcessor.s_effectStateTable[113] = effectStateEntry114;
			EffectStateEntry effectStateEntry115 = new EffectStateEntry("BumpEnvLScale", EffectStateCategory.Obsolete, 117, -1);
			EffectPostProcessor.s_effectStateTable[114] = effectStateEntry115;
			EffectStateEntry effectStateEntry116 = new EffectStateEntry("BumpEnvLOffset", EffectStateCategory.Obsolete, 118, -1);
			EffectPostProcessor.s_effectStateTable[115] = effectStateEntry116;
			EffectStateEntry effectStateEntry117 = new EffectStateEntry("TextureTransformFlags", EffectStateCategory.Obsolete, 119, -1);
			EffectPostProcessor.s_effectStateTable[116] = effectStateEntry117;
			EffectStateEntry effectStateEntry118 = new EffectStateEntry("Constant", EffectStateCategory.Obsolete, 120, -1);
			EffectPostProcessor.s_effectStateTable[117] = effectStateEntry118;
			EffectStateEntry effectStateEntry119 = new EffectStateEntry("ProjectionTransform", EffectStateCategory.Obsolete, 123, -1);
			EffectPostProcessor.s_effectStateTable[118] = effectStateEntry119;
			EffectStateEntry effectStateEntry120 = new EffectStateEntry("ViewTransform", EffectStateCategory.Obsolete, 124, -1);
			EffectPostProcessor.s_effectStateTable[119] = effectStateEntry120;
			EffectStateEntry effectStateEntry121 = new EffectStateEntry("WorldTransform", EffectStateCategory.Obsolete, 125, -1);
			EffectPostProcessor.s_effectStateTable[120] = effectStateEntry121;
			EffectStateEntry effectStateEntry122 = new EffectStateEntry("TextureTransform", EffectStateCategory.Obsolete, 126, -1);
			EffectPostProcessor.s_effectStateTable[121] = effectStateEntry122;
			EffectStateEntry effectStateEntry123 = new EffectStateEntry("MaterialDiffuse", EffectStateCategory.Obsolete, 127, -1);
			EffectPostProcessor.s_effectStateTable[122] = effectStateEntry123;
			EffectStateEntry effectStateEntry124 = new EffectStateEntry("MaterialAmbient", EffectStateCategory.Obsolete, 128, -1);
			EffectPostProcessor.s_effectStateTable[123] = effectStateEntry124;
			EffectStateEntry effectStateEntry125 = new EffectStateEntry("MaterialSpecular", EffectStateCategory.Obsolete, 129, -1);
			EffectPostProcessor.s_effectStateTable[124] = effectStateEntry125;
			EffectStateEntry effectStateEntry126 = new EffectStateEntry("MaterialEmissive", EffectStateCategory.Obsolete, 130, -1);
			EffectPostProcessor.s_effectStateTable[125] = effectStateEntry126;
			EffectStateEntry effectStateEntry127 = new EffectStateEntry("MaterialPower", EffectStateCategory.Obsolete, 131, -1);
			EffectPostProcessor.s_effectStateTable[126] = effectStateEntry127;
			EffectStateEntry effectStateEntry128 = new EffectStateEntry("LightType", EffectStateCategory.Obsolete, 132, -1);
			EffectPostProcessor.s_effectStateTable[127] = effectStateEntry128;
			EffectStateEntry effectStateEntry129 = new EffectStateEntry("LightDiffuse", EffectStateCategory.Obsolete, 133, -1);
			EffectPostProcessor.s_effectStateTable[128] = effectStateEntry129;
			EffectStateEntry effectStateEntry130 = new EffectStateEntry("LightAmbient", EffectStateCategory.Obsolete, 135, -1);
			EffectPostProcessor.s_effectStateTable[129] = effectStateEntry130;
			EffectStateEntry effectStateEntry131 = new EffectStateEntry("LightSpecular", EffectStateCategory.Obsolete, 134, -1);
			EffectPostProcessor.s_effectStateTable[130] = effectStateEntry131;
			EffectStateEntry effectStateEntry132 = new EffectStateEntry("LightPosition", EffectStateCategory.Obsolete, 136, -1);
			EffectPostProcessor.s_effectStateTable[131] = effectStateEntry132;
			EffectStateEntry effectStateEntry133 = new EffectStateEntry("LightDirection", EffectStateCategory.Obsolete, 137, -1);
			EffectPostProcessor.s_effectStateTable[132] = effectStateEntry133;
			EffectStateEntry effectStateEntry134 = new EffectStateEntry("LightRange", EffectStateCategory.Obsolete, 138, -1);
			EffectPostProcessor.s_effectStateTable[133] = effectStateEntry134;
			EffectStateEntry effectStateEntry135 = new EffectStateEntry("LightFalloff", EffectStateCategory.Obsolete, 139, -1);
			EffectPostProcessor.s_effectStateTable[134] = effectStateEntry135;
			EffectStateEntry effectStateEntry136 = new EffectStateEntry("LightAttenuation0", EffectStateCategory.Obsolete, 140, -1);
			EffectPostProcessor.s_effectStateTable[135] = effectStateEntry136;
			EffectStateEntry effectStateEntry137 = new EffectStateEntry("LightAttenuation1", EffectStateCategory.Obsolete, 141, -1);
			EffectPostProcessor.s_effectStateTable[136] = effectStateEntry137;
			EffectStateEntry effectStateEntry138 = new EffectStateEntry("LightAttenuation2", EffectStateCategory.Obsolete, 142, -1);
			EffectPostProcessor.s_effectStateTable[137] = effectStateEntry138;
			EffectStateEntry effectStateEntry139 = new EffectStateEntry("LightTheta", EffectStateCategory.Obsolete, 143, -1);
			EffectPostProcessor.s_effectStateTable[138] = effectStateEntry139;
			EffectStateEntry effectStateEntry140 = new EffectStateEntry("LightPhi", EffectStateCategory.Obsolete, 144, -1);
			EffectPostProcessor.s_effectStateTable[139] = effectStateEntry140;
			EffectStateEntry effectStateEntry141 = new EffectStateEntry("LightEnable", EffectStateCategory.Obsolete, 145, -1);
			EffectPostProcessor.s_effectStateTable[140] = effectStateEntry141;
			EffectStateEntry effectStateEntry142 = new EffectStateEntry("AlphaTestEnable", EffectStateCategory.Obsolete, 4, 3);
			EffectPostProcessor.s_effectStateTable[141] = effectStateEntry142;
			EffectStateEntry effectStateEntry143 = new EffectStateEntry("AlphaFunc", EffectStateCategory.Obsolete, 11, 9);
			EffectPostProcessor.s_effectStateTable[142] = effectStateEntry143;
			EffectStateEntry effectStateEntry144 = new EffectStateEntry("AlphaRef", EffectStateCategory.Obsolete, 10, 8);
			EffectPostProcessor.s_effectStateTable[143] = effectStateEntry144;
			EffectStateEntry effectStateEntry145 = new EffectStateEntry("LastPixel", EffectStateCategory.Obsolete, 5, 88);
			EffectPostProcessor.s_effectStateTable[144] = effectStateEntry145;
			EffectStateEntry effectStateEntry146 = new EffectStateEntry("Clipping", EffectStateCategory.Obsolete, 47, -1);
			EffectPostProcessor.s_effectStateTable[145] = effectStateEntry146;
			EffectStateEntry effectStateEntry147 = new EffectStateEntry("ClipPlaneEnable", EffectStateCategory.Obsolete, 59, 35);
			EffectPostProcessor.s_effectStateTable[146] = effectStateEntry147;
			EffectStateEntry effectStateEntry148 = new EffectStateEntry("BorderColor", EffectStateCategory.Obsolete, 168, 114);
			EffectPostProcessor.s_effectStateTable[147] = effectStateEntry148;
			EffectStateEntry effectStateEntry149 = new EffectStateEntry("sRGBTexture", EffectStateCategory.Obsolete, 175, -1);
			EffectPostProcessor.s_effectStateTable[148] = effectStateEntry149;
			EffectStateEntry effectStateEntry150 = new EffectStateEntry("ElementIndex", EffectStateCategory.Obsolete, 176, -1);
			EffectPostProcessor.s_effectStateTable[149] = effectStateEntry150;
			EffectStateEntry effectStateEntry151 = new EffectStateEntry("AlphaBlendEnable", EffectStateCategory.Blend, 13, 10);
			EffectPostProcessor.s_effectStateTable[150] = effectStateEntry151;
			EffectStateEntry effectStateEntry152 = new EffectStateEntry("SeparateAlphaBlendEnable", EffectStateCategory.Blend, 99, 61);
			EffectPostProcessor.s_effectStateTable[151] = effectStateEntry152;
			EffectStateEntry effectStateEntry153 = new EffectStateEntry("SrcBlend", EffectStateCategory.Blend, 6, 4);
			EffectPostProcessor.s_effectStateTable[152] = effectStateEntry153;
			EffectStateEntry effectStateEntry154 = new EffectStateEntry("DestBlend", EffectStateCategory.Blend, 7, 5);
			EffectPostProcessor.s_effectStateTable[153] = effectStateEntry154;
			EffectStateEntry effectStateEntry155 = new EffectStateEntry("ColorWriteEnable", EffectStateCategory.Blend, 73, 42);
			EffectPostProcessor.s_effectStateTable[154] = effectStateEntry155;
			EffectStateEntry effectStateEntry156 = new EffectStateEntry("ColorWriteEnable1", EffectStateCategory.Blend, 93, 56);
			EffectPostProcessor.s_effectStateTable[155] = effectStateEntry156;
			EffectStateEntry effectStateEntry157 = new EffectStateEntry("ColorWriteEnable2", EffectStateCategory.Blend, 94, 57);
			EffectPostProcessor.s_effectStateTable[156] = effectStateEntry157;
			EffectStateEntry effectStateEntry158 = new EffectStateEntry("ColorWriteEnable3", EffectStateCategory.Blend, 95, 58);
			EffectPostProcessor.s_effectStateTable[157] = effectStateEntry158;
			EffectStateEntry effectStateEntry159 = new EffectStateEntry("MultiSampleMask", EffectStateCategory.Blend, 69, 41);
			EffectPostProcessor.s_effectStateTable[158] = effectStateEntry159;
			EffectStateEntry effectStateEntry160 = new EffectStateEntry("BlendOp", EffectStateCategory.Blend, 75, 43);
			EffectPostProcessor.s_effectStateTable[159] = effectStateEntry160;
			EffectStateEntry effectStateEntry161 = new EffectStateEntry("BlendFactor", EffectStateCategory.Blend, 96, 59);
			EffectPostProcessor.s_effectStateTable[160] = effectStateEntry161;
			EffectStateEntry effectStateEntry162 = new EffectStateEntry("SrcBlendAlpha", EffectStateCategory.Blend, 100, 62);
			EffectPostProcessor.s_effectStateTable[161] = effectStateEntry162;
			EffectStateEntry effectStateEntry163 = new EffectStateEntry("DestBlendAlpha", EffectStateCategory.Blend, 101, 63);
			EffectPostProcessor.s_effectStateTable[162] = effectStateEntry163;
			EffectStateEntry effectStateEntry164 = new EffectStateEntry("BlendOpAlpha", EffectStateCategory.Blend, 102, 64);
			EffectPostProcessor.s_effectStateTable[163] = effectStateEntry164;
			EffectStateEntry effectStateEntry165 = new EffectStateEntry("ZEnable", EffectStateCategory.DepthStencil, 0, 0);
			EffectPostProcessor.s_effectStateTable[164] = effectStateEntry165;
			EffectStateEntry effectStateEntry166 = new EffectStateEntry("ZWriteEnable", EffectStateCategory.DepthStencil, 3, 2);
			EffectPostProcessor.s_effectStateTable[165] = effectStateEntry166;
			EffectStateEntry effectStateEntry167 = new EffectStateEntry("ZFunc", EffectStateCategory.DepthStencil, 9, 7);
			EffectPostProcessor.s_effectStateTable[166] = effectStateEntry167;
			EffectStateEntry effectStateEntry168 = new EffectStateEntry("StencilEnable", EffectStateCategory.DepthStencil, 22, 11);
			EffectPostProcessor.s_effectStateTable[167] = effectStateEntry168;
			EffectStateEntry effectStateEntry169 = new EffectStateEntry("StencilFail", EffectStateCategory.DepthStencil, 23, 12);
			EffectPostProcessor.s_effectStateTable[168] = effectStateEntry169;
			EffectStateEntry effectStateEntry170 = new EffectStateEntry("StencilZFail", EffectStateCategory.DepthStencil, 24, 13);
			EffectPostProcessor.s_effectStateTable[169] = effectStateEntry170;
			EffectStateEntry effectStateEntry171 = new EffectStateEntry("StencilPass", EffectStateCategory.DepthStencil, 25, 14);
			EffectPostProcessor.s_effectStateTable[170] = effectStateEntry171;
			EffectStateEntry effectStateEntry172 = new EffectStateEntry("StencilFunc", EffectStateCategory.DepthStencil, 26, 15);
			EffectPostProcessor.s_effectStateTable[171] = effectStateEntry172;
			EffectStateEntry effectStateEntry173 = new EffectStateEntry("StencilRef", EffectStateCategory.DepthStencil, 27, 16);
			EffectPostProcessor.s_effectStateTable[172] = effectStateEntry173;
			EffectStateEntry effectStateEntry174 = new EffectStateEntry("StencilMask", EffectStateCategory.DepthStencil, 28, 17);
			EffectPostProcessor.s_effectStateTable[173] = effectStateEntry174;
			EffectStateEntry effectStateEntry175 = new EffectStateEntry("StencilWriteMask", EffectStateCategory.DepthStencil, 29, 18);
			EffectPostProcessor.s_effectStateTable[174] = effectStateEntry175;
			EffectStateEntry effectStateEntry176 = new EffectStateEntry("TwoSidedStencilMode", EffectStateCategory.DepthStencil, 88, 48);
			EffectPostProcessor.s_effectStateTable[175] = effectStateEntry176;
			EffectStateEntry effectStateEntry177 = new EffectStateEntry("CCW_StencilFail", EffectStateCategory.DepthStencil, 89, 49);
			EffectPostProcessor.s_effectStateTable[176] = effectStateEntry177;
			EffectStateEntry effectStateEntry178 = new EffectStateEntry("CCW_StencilZFail", EffectStateCategory.DepthStencil, 90, 50);
			EffectPostProcessor.s_effectStateTable[177] = effectStateEntry178;
			EffectStateEntry effectStateEntry179 = new EffectStateEntry("CCW_StencilPass", EffectStateCategory.DepthStencil, 91, 51);
			EffectPostProcessor.s_effectStateTable[178] = effectStateEntry179;
			EffectStateEntry effectStateEntry180 = new EffectStateEntry("CCW_StencilFunc", EffectStateCategory.DepthStencil, 92, 52);
			EffectPostProcessor.s_effectStateTable[179] = effectStateEntry180;
			EffectStateEntry effectStateEntry181 = new EffectStateEntry("FillMode", EffectStateCategory.Rasterizer, 1, 1);
			EffectPostProcessor.s_effectStateTable[180] = effectStateEntry181;
			EffectStateEntry effectStateEntry182 = new EffectStateEntry("CullMode", EffectStateCategory.Rasterizer, 8, 6);
			EffectPostProcessor.s_effectStateTable[181] = effectStateEntry182;
			EffectStateEntry effectStateEntry183 = new EffectStateEntry("MultiSampleAntiAlias", EffectStateCategory.Rasterizer, 68, 40);
			EffectPostProcessor.s_effectStateTable[182] = effectStateEntry183;
			EffectStateEntry effectStateEntry184 = new EffectStateEntry("ScissorTestEnable", EffectStateCategory.Rasterizer, 78, 44);
			EffectPostProcessor.s_effectStateTable[183] = effectStateEntry184;
			EffectStateEntry effectStateEntry185 = new EffectStateEntry("SlopeScaleDepthBias", EffectStateCategory.Rasterizer, 79, 45);
			EffectPostProcessor.s_effectStateTable[184] = effectStateEntry185;
			EffectStateEntry effectStateEntry186 = new EffectStateEntry("DepthBias", EffectStateCategory.Rasterizer, 98, 60);
			EffectPostProcessor.s_effectStateTable[185] = effectStateEntry186;
			EffectStateEntry effectStateEntry187 = new EffectStateEntry("AddressU", EffectStateCategory.Sampler, 165, 111);
			EffectPostProcessor.s_effectStateTable[186] = effectStateEntry187;
			EffectStateEntry effectStateEntry188 = new EffectStateEntry("AddressV", EffectStateCategory.Sampler, 166, 112);
			EffectPostProcessor.s_effectStateTable[187] = effectStateEntry188;
			EffectStateEntry effectStateEntry189 = new EffectStateEntry("AddressW", EffectStateCategory.Sampler, 167, 113);
			EffectPostProcessor.s_effectStateTable[188] = effectStateEntry189;
			EffectStateEntry effectStateEntry190 = new EffectStateEntry("MagFilter", EffectStateCategory.Sampler, 169, 115);
			EffectPostProcessor.s_effectStateTable[189] = effectStateEntry190;
			EffectStateEntry effectStateEntry191 = new EffectStateEntry("MinFilter", EffectStateCategory.Sampler, 170, 116);
			EffectPostProcessor.s_effectStateTable[190] = effectStateEntry191;
			EffectStateEntry effectStateEntry192 = new EffectStateEntry("MipFilter", EffectStateCategory.Sampler, 171, 117);
			EffectPostProcessor.s_effectStateTable[191] = effectStateEntry192;
			EffectStateEntry effectStateEntry193 = new EffectStateEntry("MipMapLODBias", EffectStateCategory.Sampler, 172, 118);
			EffectPostProcessor.s_effectStateTable[192] = effectStateEntry193;
			EffectStateEntry effectStateEntry194 = new EffectStateEntry("MaxMipLevel", EffectStateCategory.Sampler, 173, 119);
			EffectPostProcessor.s_effectStateTable[193] = effectStateEntry194;
			EffectStateEntry effectStateEntry195 = new EffectStateEntry("MaxAnisotropy", EffectStateCategory.Sampler, 174, 120);
			EffectPostProcessor.s_effectStateTable[194] = effectStateEntry195;
			EffectStateEntry effectStateEntry196 = new EffectStateEntry("Sampler", EffectStateCategory.Sampler, 178, 131);
			EffectPostProcessor.s_effectStateTable[195] = effectStateEntry196;
			EffectStateEntry effectStateEntry197 = new EffectStateEntry("Texture", EffectStateCategory.Texture, 164, 110);
			EffectPostProcessor.s_effectStateTable[196] = effectStateEntry197;
			EffectStateEntry effectStateEntry198 = new EffectStateEntry("VertexShaderConstantF", EffectStateCategory.Other, 148, 94);
			EffectPostProcessor.s_effectStateTable[197] = effectStateEntry198;
			EffectStateEntry effectStateEntry199 = new EffectStateEntry("VertexShaderConstantB", EffectStateCategory.Other, 149, 95);
			EffectPostProcessor.s_effectStateTable[198] = effectStateEntry199;
			EffectStateEntry effectStateEntry200 = new EffectStateEntry("VertexShaderConstantI", EffectStateCategory.Other, 150, 96);
			EffectPostProcessor.s_effectStateTable[199] = effectStateEntry200;
			EffectStateEntry effectStateEntry201 = new EffectStateEntry("VertexShaderConstant", EffectStateCategory.Other, 151, 97);
			EffectPostProcessor.s_effectStateTable[200] = effectStateEntry201;
			EffectStateEntry effectStateEntry202 = new EffectStateEntry("VertexShaderConstant1", EffectStateCategory.Other, 152, 98);
			EffectPostProcessor.s_effectStateTable[201] = effectStateEntry202;
			EffectStateEntry effectStateEntry203 = new EffectStateEntry("VertexShaderConstant2", EffectStateCategory.Other, 153, 99);
			EffectPostProcessor.s_effectStateTable[202] = effectStateEntry203;
			EffectStateEntry effectStateEntry204 = new EffectStateEntry("VertexShaderConstant3", EffectStateCategory.Other, 154, 100);
			EffectPostProcessor.s_effectStateTable[203] = effectStateEntry204;
			EffectStateEntry effectStateEntry205 = new EffectStateEntry("VertexShaderConstant4", EffectStateCategory.Other, 155, 101);
			EffectPostProcessor.s_effectStateTable[204] = effectStateEntry205;
			EffectStateEntry effectStateEntry206 = new EffectStateEntry("PixelShaderConstantF", EffectStateCategory.Other, 156, 102);
			EffectPostProcessor.s_effectStateTable[205] = effectStateEntry206;
			EffectStateEntry effectStateEntry207 = new EffectStateEntry("PixelShaderConstantB", EffectStateCategory.Other, 157, 103);
			EffectPostProcessor.s_effectStateTable[206] = effectStateEntry207;
			EffectStateEntry effectStateEntry208 = new EffectStateEntry("PixelShaderConstantI", EffectStateCategory.Other, 158, 104);
			EffectPostProcessor.s_effectStateTable[207] = effectStateEntry208;
			EffectStateEntry effectStateEntry209 = new EffectStateEntry("PixelShaderConstant", EffectStateCategory.Other, 159, 105);
			EffectPostProcessor.s_effectStateTable[208] = effectStateEntry209;
			EffectStateEntry effectStateEntry210 = new EffectStateEntry("PixelShaderConstant1", EffectStateCategory.Other, 160, 106);
			EffectPostProcessor.s_effectStateTable[209] = effectStateEntry210;
			EffectStateEntry effectStateEntry211 = new EffectStateEntry("PixelShaderConstant2", EffectStateCategory.Other, 161, 107);
			EffectPostProcessor.s_effectStateTable[210] = effectStateEntry211;
			EffectStateEntry effectStateEntry212 = new EffectStateEntry("PixelShaderConstant3", EffectStateCategory.Other, 162, 108);
			EffectPostProcessor.s_effectStateTable[211] = effectStateEntry212;
			EffectStateEntry effectStateEntry213 = new EffectStateEntry("PixelShaderConstant4", EffectStateCategory.Other, 163, 109);
			EffectPostProcessor.s_effectStateTable[212] = effectStateEntry213;
			EffectStateEntry effectStateEntry214 = new EffectStateEntry("VertexShader", EffectStateCategory.Other, 146, 92);
			EffectPostProcessor.s_effectStateTable[213] = effectStateEntry214;
			EffectStateEntry effectStateEntry215 = new EffectStateEntry("PixelShader", EffectStateCategory.Other, 147, 93);
			EffectPostProcessor.s_effectStateTable[214] = effectStateEntry215;
			EffectPostProcessor.s_renderStateValuesTable = new EffectStateValues[24];
			string name = "SrcBlend";
			EffectPostProcessor.s_renderStateValuesTable[0].Name = name;
			EffectPostProcessor.s_renderStateValuesTable[0].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues = new uint[13];
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[8] = 9U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[9] = 10U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[10] = 11U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[11] = 14U;
			EffectPostProcessor.s_renderStateValuesTable[0].WindowsValues[12] = 15U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values = new uint[13];
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[2] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[3] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[4] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[5] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[6] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[7] = 9U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[8] = 10U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[9] = 11U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[10] = 12U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[11] = 13U;
			EffectPostProcessor.s_renderStateValuesTable[0].XBox360Values[12] = 16U;
			string name2 = "DestBlend";
			EffectPostProcessor.s_renderStateValuesTable[1].Name = name2;
			EffectPostProcessor.s_renderStateValuesTable[1].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues = new uint[13];
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[8] = 9U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[9] = 10U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[10] = 11U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[11] = 14U;
			EffectPostProcessor.s_renderStateValuesTable[1].WindowsValues[12] = 15U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values = new uint[13];
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[2] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[3] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[4] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[5] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[6] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[7] = 9U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[8] = 10U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[9] = 11U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[10] = 12U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[11] = 13U;
			EffectPostProcessor.s_renderStateValuesTable[1].XBox360Values[12] = 16U;
			string name3 = "BlendOp";
			EffectPostProcessor.s_renderStateValuesTable[2].Name = name3;
			EffectPostProcessor.s_renderStateValuesTable[2].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[2].WindowsValues = new uint[5];
			EffectPostProcessor.s_renderStateValuesTable[2].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[2].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[2].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[2].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[2].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[2].XBox360Values = new uint[5];
			EffectPostProcessor.s_renderStateValuesTable[2].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[2].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[2].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[2].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[2].XBox360Values[4] = 4U;
			string name4 = "SeparateAlphaBlendEnable";
			EffectPostProcessor.s_renderStateValuesTable[3].Name = name4;
			EffectPostProcessor.s_renderStateValuesTable[3].IsSeparateAlphaBlend = true;
			EffectPostProcessor.s_renderStateValuesTable[3].WindowsValues = null;
			EffectPostProcessor.s_renderStateValuesTable[3].XBox360Values = null;
			string name5 = "SrcBlendAlpha";
			EffectPostProcessor.s_renderStateValuesTable[4].Name = name5;
			EffectPostProcessor.s_renderStateValuesTable[4].IsSeparateAlphaBlend = true;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues = new uint[13];
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[8] = 9U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[9] = 10U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[10] = 11U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[11] = 14U;
			EffectPostProcessor.s_renderStateValuesTable[4].WindowsValues[12] = 15U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values = new uint[13];
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[2] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[3] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[4] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[5] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[6] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[7] = 9U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[8] = 10U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[9] = 11U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[10] = 12U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[11] = 13U;
			EffectPostProcessor.s_renderStateValuesTable[4].XBox360Values[12] = 16U;
			string name6 = "DestBlendAlpha";
			EffectPostProcessor.s_renderStateValuesTable[5].Name = name6;
			EffectPostProcessor.s_renderStateValuesTable[5].IsSeparateAlphaBlend = true;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues = new uint[13];
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[8] = 9U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[9] = 10U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[10] = 11U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[11] = 14U;
			EffectPostProcessor.s_renderStateValuesTable[5].WindowsValues[12] = 15U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values = new uint[13];
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[2] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[3] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[4] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[5] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[6] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[7] = 9U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[8] = 10U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[9] = 11U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[10] = 12U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[11] = 13U;
			EffectPostProcessor.s_renderStateValuesTable[5].XBox360Values[12] = 16U;
			string name7 = "BlendOpAlpha";
			EffectPostProcessor.s_renderStateValuesTable[6].Name = name7;
			EffectPostProcessor.s_renderStateValuesTable[6].IsSeparateAlphaBlend = true;
			EffectPostProcessor.s_renderStateValuesTable[6].WindowsValues = new uint[5];
			EffectPostProcessor.s_renderStateValuesTable[6].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[6].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[6].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[6].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[6].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[6].XBox360Values = new uint[5];
			EffectPostProcessor.s_renderStateValuesTable[6].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[6].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[6].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[6].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[6].XBox360Values[4] = 4U;
			string name8 = "ZFunc";
			EffectPostProcessor.s_renderStateValuesTable[7].Name = name8;
			EffectPostProcessor.s_renderStateValuesTable[7].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[7].WindowsValues = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[7].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[7].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[7].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[7].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[7].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[7].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[7].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[7].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[7].XBox360Values = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[7].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[7].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[7].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[7].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[7].XBox360Values[4] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[7].XBox360Values[5] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[7].XBox360Values[6] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[7].XBox360Values[7] = 7U;
			string name9 = "StencilFunc";
			EffectPostProcessor.s_renderStateValuesTable[8].Name = name9;
			EffectPostProcessor.s_renderStateValuesTable[8].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[8].WindowsValues = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[8].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[8].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[8].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[8].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[8].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[8].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[8].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[8].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[8].XBox360Values = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[8].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[8].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[8].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[8].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[8].XBox360Values[4] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[8].XBox360Values[5] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[8].XBox360Values[6] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[8].XBox360Values[7] = 7U;
			string name10 = "StencilPass";
			EffectPostProcessor.s_renderStateValuesTable[9].Name = name10;
			EffectPostProcessor.s_renderStateValuesTable[9].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[9].WindowsValues = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[9].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[9].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[9].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[9].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[9].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[9].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[9].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[9].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[9].XBox360Values = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[9].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[9].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[9].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[9].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[9].XBox360Values[4] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[9].XBox360Values[5] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[9].XBox360Values[6] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[9].XBox360Values[7] = 7U;
			string name11 = "StencilFail";
			EffectPostProcessor.s_renderStateValuesTable[10].Name = name11;
			EffectPostProcessor.s_renderStateValuesTable[10].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[10].WindowsValues = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[10].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[10].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[10].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[10].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[10].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[10].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[10].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[10].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[10].XBox360Values = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[10].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[10].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[10].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[10].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[10].XBox360Values[4] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[10].XBox360Values[5] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[10].XBox360Values[6] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[10].XBox360Values[7] = 7U;
			string name12 = "StencilZFail";
			EffectPostProcessor.s_renderStateValuesTable[11].Name = name12;
			EffectPostProcessor.s_renderStateValuesTable[11].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[11].WindowsValues = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[11].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[11].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[11].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[11].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[11].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[11].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[11].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[11].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[11].XBox360Values = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[11].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[11].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[11].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[11].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[11].XBox360Values[4] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[11].XBox360Values[5] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[11].XBox360Values[6] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[11].XBox360Values[7] = 7U;
			string name13 = "CCW_StencilFunc";
			EffectPostProcessor.s_renderStateValuesTable[12].Name = name13;
			EffectPostProcessor.s_renderStateValuesTable[12].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[12].WindowsValues = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[12].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[12].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[12].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[12].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[12].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[12].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[12].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[12].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[12].XBox360Values = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[12].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[12].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[12].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[12].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[12].XBox360Values[4] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[12].XBox360Values[5] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[12].XBox360Values[6] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[12].XBox360Values[7] = 7U;
			string name14 = "CCW_StencilPass";
			EffectPostProcessor.s_renderStateValuesTable[13].Name = name14;
			EffectPostProcessor.s_renderStateValuesTable[13].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[13].WindowsValues = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[13].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[13].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[13].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[13].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[13].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[13].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[13].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[13].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[13].XBox360Values = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[13].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[13].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[13].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[13].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[13].XBox360Values[4] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[13].XBox360Values[5] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[13].XBox360Values[6] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[13].XBox360Values[7] = 7U;
			string name15 = "CCW_StencilFail";
			EffectPostProcessor.s_renderStateValuesTable[14].Name = name15;
			EffectPostProcessor.s_renderStateValuesTable[14].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[14].WindowsValues = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[14].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[14].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[14].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[14].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[14].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[14].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[14].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[14].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[14].XBox360Values = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[14].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[14].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[14].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[14].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[14].XBox360Values[4] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[14].XBox360Values[5] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[14].XBox360Values[6] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[14].XBox360Values[7] = 7U;
			string name16 = "CCW_StencilZFail";
			EffectPostProcessor.s_renderStateValuesTable[15].Name = name16;
			EffectPostProcessor.s_renderStateValuesTable[15].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[15].WindowsValues = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[15].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[15].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[15].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[15].WindowsValues[3] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[15].WindowsValues[4] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[15].WindowsValues[5] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[15].WindowsValues[6] = 7U;
			EffectPostProcessor.s_renderStateValuesTable[15].WindowsValues[7] = 8U;
			EffectPostProcessor.s_renderStateValuesTable[15].XBox360Values = new uint[8];
			EffectPostProcessor.s_renderStateValuesTable[15].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[15].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[15].XBox360Values[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[15].XBox360Values[3] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[15].XBox360Values[4] = 4U;
			EffectPostProcessor.s_renderStateValuesTable[15].XBox360Values[5] = 5U;
			EffectPostProcessor.s_renderStateValuesTable[15].XBox360Values[6] = 6U;
			EffectPostProcessor.s_renderStateValuesTable[15].XBox360Values[7] = 7U;
			string name17 = "CullMode";
			EffectPostProcessor.s_renderStateValuesTable[16].Name = name17;
			EffectPostProcessor.s_renderStateValuesTable[16].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[16].WindowsValues = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[16].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[16].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[16].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[16].XBox360Values = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[16].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[16].XBox360Values[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[16].XBox360Values[2] = 6U;
			string name18 = "FillMode";
			EffectPostProcessor.s_renderStateValuesTable[17].Name = name18;
			EffectPostProcessor.s_renderStateValuesTable[17].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[17].WindowsValues = new uint[2];
			EffectPostProcessor.s_renderStateValuesTable[17].WindowsValues[0] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[17].WindowsValues[1] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[17].XBox360Values = new uint[2];
			EffectPostProcessor.s_renderStateValuesTable[17].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[17].XBox360Values[1] = 37U;
			string name19 = "MinFilter";
			EffectPostProcessor.s_renderStateValuesTable[18].Name = name19;
			EffectPostProcessor.s_renderStateValuesTable[18].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[18].WindowsValues = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[18].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[18].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[18].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[18].XBox360Values = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[18].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[18].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[18].XBox360Values[2] = 4U;
			string name20 = "MagFilter";
			EffectPostProcessor.s_renderStateValuesTable[19].Name = name20;
			EffectPostProcessor.s_renderStateValuesTable[19].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[19].WindowsValues = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[19].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[19].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[19].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[19].XBox360Values = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[19].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[19].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[19].XBox360Values[2] = 4U;
			string name21 = "MipFilter";
			EffectPostProcessor.s_renderStateValuesTable[20].Name = name21;
			EffectPostProcessor.s_renderStateValuesTable[20].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[20].WindowsValues = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[20].WindowsValues[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[20].WindowsValues[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[20].WindowsValues[2] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[20].XBox360Values = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[20].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[20].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[20].XBox360Values[2] = 2U;
			string name22 = "AddressU";
			EffectPostProcessor.s_renderStateValuesTable[21].Name = name22;
			EffectPostProcessor.s_renderStateValuesTable[21].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[21].WindowsValues = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[21].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[21].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[21].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[21].XBox360Values = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[21].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[21].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[21].XBox360Values[2] = 2U;
			string name23 = "AddressV";
			EffectPostProcessor.s_renderStateValuesTable[22].Name = name23;
			EffectPostProcessor.s_renderStateValuesTable[22].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[22].WindowsValues = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[22].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[22].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[22].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[22].XBox360Values = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[22].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[22].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[22].XBox360Values[2] = 2U;
			string name24 = "AddressW";
			EffectPostProcessor.s_renderStateValuesTable[23].Name = name24;
			EffectPostProcessor.s_renderStateValuesTable[23].IsSeparateAlphaBlend = false;
			EffectPostProcessor.s_renderStateValuesTable[23].WindowsValues = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[23].WindowsValues[0] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[23].WindowsValues[1] = 2U;
			EffectPostProcessor.s_renderStateValuesTable[23].WindowsValues[2] = 3U;
			EffectPostProcessor.s_renderStateValuesTable[23].XBox360Values = new uint[3];
			EffectPostProcessor.s_renderStateValuesTable[23].XBox360Values[0] = 0U;
			EffectPostProcessor.s_renderStateValuesTable[23].XBox360Values[1] = 1U;
			EffectPostProcessor.s_renderStateValuesTable[23].XBox360Values[2] = 2U;
		}

		// Token: 0x040000D8 RID: 216
		public uint VertexShaderVersion;

		// Token: 0x040000D9 RID: 217
		public uint PixelShaderVersion;

		// Token: 0x040000DA RID: 218
		public bool SeparateAlphaBlend;

		// Token: 0x040000DB RID: 219
		private BinaryReader LocalDataReader;

		// Token: 0x040000DC RID: 220
		private uint NextBlockIndex;

		// Token: 0x040000DD RID: 221
		private EffectBlock[] Blocks;

		// Token: 0x040000DE RID: 222
		private EffectReference[] References;

		// Token: 0x040000DF RID: 223
		private EffectParameter[] Parameters;

		// Token: 0x040000E0 RID: 224
		private EffectTechnique[] Techniques;

		// Token: 0x040000E1 RID: 225
		private ObjectInitializer[] ObjectInitializers;

		// Token: 0x040000E2 RID: 226
		private AssignmentInitializer[] AssignmentInitializers;

		// Token: 0x040000E3 RID: 227
		private BinaryReader _effectReader;

		// Token: 0x040000E4 RID: 228
		private bool _forXBox360;

		// Token: 0x040000E5 RID: 229
		private static EffectStateEntry[] s_effectStateTable = new EffectStateEntry[215];

		// Token: 0x040000E6 RID: 230
		private static EffectStateValues[] s_renderStateValuesTable;
	}
}
