using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar36 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024165 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar36 _0024self__0024166;

			public _0024(ativar36 self_)
			{
				_0024self__0024166 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024166.controle.gameObject.active = true;
					_0024self__0024166.controle1.gameObject.active = true;
					_0024self__0024166.controle2.gameObject.active = true;
					_0024self__0024166.controle3.gameObject.active = true;
					_0024self__0024166.hp.gameObject.active = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar36 _0024self__0024167;

		public _0024dbug_0024165(ativar36 self_)
		{
			_0024self__0024167 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024167);
		}
	}

	public GameObject controle;

	public GameObject controle1;

	public GameObject controle2;

	public GameObject controle3;

	public GameObject hp;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024165(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
