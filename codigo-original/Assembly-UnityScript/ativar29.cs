using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar29 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024141 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar29 _0024self__0024142;

			public _0024(ativar29 self_)
			{
				_0024self__0024142 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(7.85f)) ? 1 : 0);
					break;
				case 2:
					((Animator)_0024self__0024142.camerashake.GetComponent(typeof(Animator))).enabled = false;
					result = (Yield(3, new WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024142.camerashake.GetComponent<Camera>().orthographicSize = 10f;
					result = (Yield(4, new WaitForSeconds(3f)) ? 1 : 0);
					break;
				case 4:
					_0024self__0024142.camerashake.GetComponent<Camera>().orthographicSize = 8f;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar29 _0024self__0024143;

		public _0024dbug_0024141(ativar29 self_)
		{
			_0024self__0024143 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024143);
		}
	}

	public GameObject camerashake;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024141(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
