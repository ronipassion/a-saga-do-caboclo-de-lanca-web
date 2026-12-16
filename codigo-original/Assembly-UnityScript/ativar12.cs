using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar12 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_002494 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar12 _0024self__002495;

			public _0024(ativar12 self_)
			{
				_0024self__002495 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.4f)) ? 1 : 0);
					break;
				case 2:
					_0024self__002495.triste1.gameObject.active = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar12 _0024self__002496;

		public _0024dbug_002494(ativar12 self_)
		{
			_0024self__002496 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002496);
		}
	}

	public GameObject triste1;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_002494(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
