using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar18 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024112 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar18 _0024self__0024113;

			public _0024(ativar18 self_)
			{
				_0024self__0024113 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(5.1f)) ? 1 : 0);
					break;
				case 2:
					((carangaaparece2)_0024self__0024113.arma.GetComponent(typeof(carangaaparece2))).enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar18 _0024self__0024114;

		public _0024dbug_0024112(ativar18 self_)
		{
			_0024self__0024114 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024114);
		}
	}

	public GameObject arma;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024112(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
