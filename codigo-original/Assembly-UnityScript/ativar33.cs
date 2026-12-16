using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar33 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024156 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar33 _0024self__0024157;

			public _0024(ativar33 self_)
			{
				_0024self__0024157 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 2:
					((AudioListener)_0024self__0024157.Cameraa.GetComponent(typeof(AudioListener))).enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar33 _0024self__0024158;

		public _0024dbug_0024156(ativar33 self_)
		{
			_0024self__0024158 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024158);
		}
	}

	public GameObject Cameraa;

	public virtual void Start()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024156(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
