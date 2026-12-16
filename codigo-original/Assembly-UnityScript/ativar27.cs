using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar27 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024135 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar27 _0024self__0024136;

			public _0024(ativar27 self_)
			{
				_0024self__0024136 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(8f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024136.ativar.gameObject.active = true;
					result = (Yield(3, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024136.teste();
					Application.LoadLevel("loadingmapa");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar27 _0024self__0024137;

		public _0024dbug_0024135(ativar27 self_)
		{
			_0024self__0024137 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024137);
		}
	}

	public GameObject ativar;

	public bool isCreated;

	public Transform som;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024135(this).GetEnumerator();
	}

	public virtual void teste()
	{
		if (!isCreated)
		{
			UnityEngine.Object.Instantiate(som, transform.position, transform.rotation);
			isCreated = true;
		}
	}

	public virtual void Main()
	{
	}
}
