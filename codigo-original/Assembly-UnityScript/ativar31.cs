using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar31 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024150 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar31 _0024self__0024151;

			public _0024(ativar31 self_)
			{
				_0024self__0024151 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(20f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024151.ativar.gameObject.active = true;
					result = (Yield(3, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024151.teste();
					Application.LoadLevel("mapa");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar31 _0024self__0024152;

		public _0024dbug_0024150(ativar31 self_)
		{
			_0024self__0024152 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024152);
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
		return new _0024dbug_0024150(this).GetEnumerator();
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
