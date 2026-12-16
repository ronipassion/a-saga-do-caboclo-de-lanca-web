using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativaranim : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_002410 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativaranim _0024self__002411;

			public _0024(ativaranim self_)
			{
				_0024self__002411 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 2:
					((Animator)_0024self__002411.papangu.GetComponent(typeof(Animator))).enabled = false;
					result = (Yield(3, new WaitForSeconds(5f)) ? 1 : 0);
					break;
				case 3:
					((Animator)_0024self__002411.papangu.GetComponent(typeof(Animator))).enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativaranim _0024self__002412;

		public _0024dbug_002410(ativaranim self_)
		{
			_0024self__002412 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002412);
		}
	}

	public GameObject papangu;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_002410(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
