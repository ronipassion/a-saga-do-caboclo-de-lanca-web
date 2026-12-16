using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ONeOFF14 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_002443 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ONeOFF14 _0024self__002444;

			public _0024(ONeOFF14 self_)
			{
				_0024self__002444 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
					break;
				case 2:
					_0024self__002444.go.gameObject.active = true;
					_0024self__002444.go1.gameObject.active = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ONeOFF14 _0024self__002445;

		public _0024dbug_002443(ONeOFF14 self_)
		{
			_0024self__002445 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002445);
		}
	}

	public GameObject go;

	public GameObject go1;

	public virtual void FixedUpdate()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_002443(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
