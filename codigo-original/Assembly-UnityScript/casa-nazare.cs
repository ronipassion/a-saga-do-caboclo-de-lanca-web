using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class casa_0020nazare : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024189 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal casa_0020nazare _0024self__0024190;

			public _0024(casa_0020nazare self_)
			{
				_0024self__0024190 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__0024190.on.gameObject.active = true;
					result = (Yield(2, new WaitForSeconds(1.5f)) ? 1 : 0);
					break;
				case 2:
					Application.LoadLevel("nazare1");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal casa_0020nazare _0024self__0024191;

		public _0024dbug_0024189(casa_0020nazare self_)
		{
			_0024self__0024191 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024191);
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
		return new _0024dbug_0024189(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
