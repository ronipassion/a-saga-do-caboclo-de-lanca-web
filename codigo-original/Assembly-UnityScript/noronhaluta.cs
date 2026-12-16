using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class noronhaluta : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024207 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal noronhaluta _0024self__0024208;

			public _0024(noronhaluta self_)
			{
				_0024self__0024208 = self_;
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
					_0024self__0024208.on.gameObject.active = true;
					result = (Yield(3, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 3:
					Application.LoadLevel("loadingbosscaldo");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal noronhaluta _0024self__0024209;

		public _0024dbug_0024207(noronhaluta self_)
		{
			_0024self__0024209 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024209);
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
		return new _0024dbug_0024207(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
