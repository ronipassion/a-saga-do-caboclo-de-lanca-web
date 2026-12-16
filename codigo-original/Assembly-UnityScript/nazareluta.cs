using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class nazareluta : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024204 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal nazareluta _0024self__0024205;

			public _0024(nazareluta self_)
			{
				_0024self__0024205 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(7f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024205.on.gameObject.active = true;
					result = (Yield(3, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 3:
					Application.LoadLevel("loadingbosspapa");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal nazareluta _0024self__0024206;

		public _0024dbug_0024204(nazareluta self_)
		{
			_0024self__0024206 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024206);
		}
	}

	public GameObject on;

	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			StartCoroutine(dbug());
		}
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024204(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
