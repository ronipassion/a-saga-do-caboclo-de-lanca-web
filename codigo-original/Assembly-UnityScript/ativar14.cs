using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar14 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024100 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar14 _0024self__0024101;

			public _0024(ativar14 self_)
			{
				_0024self__0024101 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.7f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024101.ativar.gameObject.active = true;
					_0024self__0024101.galera.gameObject.active = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar14 _0024self__0024102;

		public _0024dbug_0024100(ativar14 self_)
		{
			_0024self__0024102 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024102);
		}
	}

	public GameObject ativar;

	public GameObject galera;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024100(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
