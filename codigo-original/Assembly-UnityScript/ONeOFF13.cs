using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ONeOFF13 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_002440 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ONeOFF13 _0024self__002441;

			public _0024(ONeOFF13 self_)
			{
				_0024self__002441 = self_;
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
					_0024self__002441.go1.gameObject.active = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ONeOFF13 _0024self__002442;

		public _0024dbug_002440(ONeOFF13 self_)
		{
			_0024self__002442 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002442);
		}
	}

	public GameObject go1;

	public virtual void FixedUpdate()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_002440(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
