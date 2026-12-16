using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class efeitocaranga : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024201 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal efeitocaranga _0024self__0024202;

			public _0024(efeitocaranga self_)
			{
				_0024self__0024202 = self_;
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
					((SpriteRenderer)_0024self__0024202.on.GetComponent(typeof(SpriteRenderer))).enabled = true;
					((SpriteRenderer)_0024self__0024202.off.GetComponent(typeof(SpriteRenderer))).enabled = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal efeitocaranga _0024self__0024203;

		public _0024dbug_0024201(efeitocaranga self_)
		{
			_0024self__0024203 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024203);
		}
	}

	public GameObject on;

	public GameObject off;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024201(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
