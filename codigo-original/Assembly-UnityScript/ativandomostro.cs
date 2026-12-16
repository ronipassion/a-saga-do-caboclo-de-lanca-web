using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativandomostro : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_002482 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativandomostro _0024self__002483;

			public _0024(ativandomostro self_)
			{
				_0024self__002483 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 2:
					((Animator)_0024self__002483.camerazita.GetComponent(typeof(Animator))).enabled = true;
					result = (Yield(3, new WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 3:
					_0024self__002483.cachorro.gameObject.active = true;
					result = (Yield(4, new WaitForSeconds(5f)) ? 1 : 0);
					break;
				case 4:
					_0024self__002483.patinha.gameObject.active = true;
					result = (Yield(5, new WaitForSeconds(4.2f)) ? 1 : 0);
					break;
				case 5:
					((Animator)_0024self__002483.camerazita.GetComponent(typeof(Animator))).enabled = false;
					result = (Yield(6, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 6:
					_0024self__002483.fade.gameObject.active = true;
					result = (Yield(7, new WaitForSeconds(1.5f)) ? 1 : 0);
					break;
				case 7:
					Application.LoadLevel("loadingbosscabula");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativandomostro _0024self__002484;

		public _0024dbug_002482(ativandomostro self_)
		{
			_0024self__002484 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002484);
		}
	}

	public GameObject camerazita;

	public GameObject cachorro;

	public GameObject patinha;

	public GameObject fade;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_002482(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
