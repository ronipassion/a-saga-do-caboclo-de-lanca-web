using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class TriggerFala2 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_002479 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal TriggerFala2 _0024self__002480;

			public _0024(TriggerFala2 self_)
			{
				_0024self__002480 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__002480.bate.gameObject.active = true;
					((SpriteRenderer)_0024self__002480.anda.GetComponent(typeof(SpriteRenderer))).enabled = false;
					result = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 2:
					_0024self__002480.bate.gameObject.active = false;
					((SpriteRenderer)_0024self__002480.anda.GetComponent(typeof(SpriteRenderer))).enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal TriggerFala2 _0024self__002481;

		public _0024dbug_002479(TriggerFala2 self_)
		{
			_0024self__002481 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002481);
		}
	}

	public GameObject anda;

	public GameObject bate;

	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			StartCoroutine(dbug());
		}
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_002479(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
