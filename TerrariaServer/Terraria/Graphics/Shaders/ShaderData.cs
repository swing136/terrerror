using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x02000461 RID: 1121
	public class ShaderData
	{
		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06002AE7 RID: 10983 RVA: 0x0058DB59 File Offset: 0x0058BD59
		public Effect Shader
		{
			get
			{
				if (this._shader != null)
				{
					return this._shader.Value;
				}
				return null;
			}
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x0058DB70 File Offset: 0x0058BD70
		public ShaderData(Asset<Effect> shader, string passName)
		{
			this._passName = passName;
			this._shader = shader;
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x0058DB88 File Offset: 0x0058BD88
		public virtual void Apply()
		{
			if (this._effect == null || this._effect != this.Shader)
			{
				this._effect = this.Shader;
				this._effectPass = this.Shader.CurrentTechnique.Passes[this._passName];
			}
			this._effectPass.Apply();
		}

		// Token: 0x04005BFF RID: 23551
		private readonly Asset<Effect> _shader;

		// Token: 0x04005C00 RID: 23552
		private readonly string _passName;

		// Token: 0x04005C01 RID: 23553
		private Effect _effect;

		// Token: 0x04005C02 RID: 23554
		private EffectPass _effectPass;

		// Token: 0x02000462 RID: 1122
		public class EffectParameter<T>
		{
			// Token: 0x06002AEA RID: 10986 RVA: 0x0058DBE3 File Offset: 0x0058BDE3
			private EffectParameter(Action<T> setValue)
			{
				this._setValue = setValue;
			}

			// Token: 0x06002AEB RID: 10987 RVA: 0x0058DBF2 File Offset: 0x0058BDF2
			public void SetValue(T value)
			{
				if (this._hasValue && EqualityComparer<T>.Default.Equals(this._value, value))
				{
					return;
				}
				this._hasValue = true;
				this._value = value;
				this._setValue(value);
			}

			// Token: 0x06002AEC RID: 10988 RVA: 0x0058DC2A File Offset: 0x0058BE2A
			public static ShaderData.EffectParameter<T> Get(EffectParameter param)
			{
				if (param == null)
				{
					return null;
				}
				return (ShaderData.EffectParameter<T>)ShaderData.EffectParameter<T>._cachedParameters.GetValue(param, new ConditionalWeakTable<EffectParameter, object>.CreateValueCallback(ShaderData.EffectParameter<T>._Create));
			}

			// Token: 0x06002AED RID: 10989 RVA: 0x0058DC50 File Offset: 0x0058BE50
			private static object _Create(EffectParameter param)
			{
				ShaderData.EffectParameter<Matrix> effectParameter = (typeof(T) == typeof(Matrix)) ? new ShaderData.EffectParameter<Matrix>(new Action<Matrix>(param.SetValue)) : ((typeof(T) == typeof(Quaternion)) ? new ShaderData.EffectParameter<Quaternion>(new Action<Quaternion>(param.SetValue)) : ((typeof(T) == typeof(Vector4)) ? new ShaderData.EffectParameter<Vector4>(new Action<Vector4>(param.SetValue)) : ((typeof(T) == typeof(Vector3)) ? new ShaderData.EffectParameter<Vector3>(new Action<Vector3>(param.SetValue)) : ((typeof(T) == typeof(Vector2)) ? new ShaderData.EffectParameter<Vector2>(new Action<Vector2>(param.SetValue)) : ((typeof(T) == typeof(float)) ? new ShaderData.EffectParameter<float>(new Action<float>(param.SetValue)) : ((typeof(T) == typeof(int)) ? new ShaderData.EffectParameter<int>(new Action<int>(param.SetValue)) : ((typeof(T) == typeof(bool)) ? new ShaderData.EffectParameter<bool>(new Action<bool>(param.SetValue)) : ((typeof(T) == typeof(string)) ? new ShaderData.EffectParameter<string>(new Action<string>(param.SetValue)) : ((typeof(T) == typeof(Texture)) ? new ShaderData.EffectParameter<Texture>(new Action<Texture>(param.SetValue)) : null)))))))));
				if (effectParameter == null)
				{
					throw new ArgumentOutOfRangeException("Unsupported type: " + typeof(T));
				}
				return effectParameter;
			}

			// Token: 0x04005C03 RID: 23555
			private readonly Action<T> _setValue;

			// Token: 0x04005C04 RID: 23556
			private T _value;

			// Token: 0x04005C05 RID: 23557
			private bool _hasValue;

			// Token: 0x04005C06 RID: 23558
			private static ConditionalWeakTable<EffectParameter, object> _cachedParameters = new ConditionalWeakTable<EffectParameter, object>();
		}
	}
}
