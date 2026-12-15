using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x02000485 RID: 1157
	public class ShaderData
	{
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06002CC3 RID: 11459 RVA: 0x0059EB93 File Offset: 0x0059CD93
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

		// Token: 0x06002CC4 RID: 11460 RVA: 0x0059EBAA File Offset: 0x0059CDAA
		public ShaderData(Asset<Effect> shader, string passName)
		{
			this._passName = passName;
			this._shader = shader;
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x0059EBC0 File Offset: 0x0059CDC0
		public virtual void Apply()
		{
			if (this._effect == null || this._effect != this.Shader)
			{
				this._effect = this.Shader;
				this._effectPass = this.Shader.CurrentTechnique.Passes[this._passName];
			}
			this._effectPass.Apply();
		}

		// Token: 0x04005D74 RID: 23924
		private readonly Asset<Effect> _shader;

		// Token: 0x04005D75 RID: 23925
		private readonly string _passName;

		// Token: 0x04005D76 RID: 23926
		private Effect _effect;

		// Token: 0x04005D77 RID: 23927
		private EffectPass _effectPass;

		// Token: 0x02000486 RID: 1158
		public class EffectParameter<T>
		{
			// Token: 0x06002CC6 RID: 11462 RVA: 0x0059EC1B File Offset: 0x0059CE1B
			private EffectParameter(Action<T> setValue)
			{
				this._setValue = setValue;
			}

			// Token: 0x06002CC7 RID: 11463 RVA: 0x0059EC2A File Offset: 0x0059CE2A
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

			// Token: 0x06002CC8 RID: 11464 RVA: 0x0059EC62 File Offset: 0x0059CE62
			public static ShaderData.EffectParameter<T> Get(EffectParameter param)
			{
				if (param == null)
				{
					return null;
				}
				return (ShaderData.EffectParameter<T>)ShaderData.EffectParameter<T>._cachedParameters.GetValue(param, new ConditionalWeakTable<EffectParameter, object>.CreateValueCallback(ShaderData.EffectParameter<T>._Create));
			}

			// Token: 0x06002CC9 RID: 11465 RVA: 0x0059EC88 File Offset: 0x0059CE88
			private static object _Create(EffectParameter param)
			{
				ShaderData.EffectParameter<Matrix> effectParameter = (typeof(T) == typeof(Matrix)) ? new ShaderData.EffectParameter<Matrix>(new Action<Matrix>(param.SetValue)) : ((typeof(T) == typeof(Quaternion)) ? new ShaderData.EffectParameter<Quaternion>(new Action<Quaternion>(param.SetValue)) : ((typeof(T) == typeof(Vector4)) ? new ShaderData.EffectParameter<Vector4>(new Action<Vector4>(param.SetValue)) : ((typeof(T) == typeof(Vector3)) ? new ShaderData.EffectParameter<Vector3>(new Action<Vector3>(param.SetValue)) : ((typeof(T) == typeof(Vector2)) ? new ShaderData.EffectParameter<Vector2>(new Action<Vector2>(param.SetValue)) : ((typeof(T) == typeof(float)) ? new ShaderData.EffectParameter<float>(new Action<float>(param.SetValue)) : ((typeof(T) == typeof(int)) ? new ShaderData.EffectParameter<int>(new Action<int>(param.SetValue)) : ((typeof(T) == typeof(bool)) ? new ShaderData.EffectParameter<bool>(new Action<bool>(param.SetValue)) : ((typeof(T) == typeof(string)) ? new ShaderData.EffectParameter<string>(new Action<string>(param.SetValue)) : ((typeof(T) == typeof(Texture)) ? new ShaderData.EffectParameter<Texture>(new Action<Texture>(param.SetValue)) : null)))))))));
				if (effectParameter == null)
				{
					throw new ArgumentOutOfRangeException("Unsupported type: " + typeof(T));
				}
				return effectParameter;
			}

			// Token: 0x04005D78 RID: 23928
			private readonly Action<T> _setValue;

			// Token: 0x04005D79 RID: 23929
			private T _value;

			// Token: 0x04005D7A RID: 23930
			private bool _hasValue;

			// Token: 0x04005D7B RID: 23931
			private static ConditionalWeakTable<EffectParameter, object> _cachedParameters = new ConditionalWeakTable<EffectParameter, object>();
		}
	}
}
