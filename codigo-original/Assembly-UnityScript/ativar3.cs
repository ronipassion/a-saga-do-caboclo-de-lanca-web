using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar3 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024144 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar3 _0024self__0024145;

			public _0024(ativar3 self_)
			{
				_0024self__0024145 = self_;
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
					_0024self__0024145.triggerOFF.gameObject.active = false;
					_0024self__0024145.triste.gameObject.active = false;
					_0024self__0024145.feliz.gameObject.active = true;
					_0024self__0024145.triggerCOLISAO.gameObject.active = false;
					_0024self__0024145.triste1.gameObject.active = false;
					_0024self__0024145.feliz1.gameObject.active = true;
					_0024self__0024145.triste2.gameObject.active = false;
					_0024self__0024145.feliz2.gameObject.active = true;
					_0024self__0024145.triste3.gameObject.active = false;
					_0024self__0024145.feliz3.gameObject.active = true;
					_0024self__0024145.triste4.gameObject.active = false;
					_0024self__0024145.feliz4.gameObject.active = true;
					result = (Yield(3, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024145.playeer.gameObject.active = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar3 _0024self__0024146;

		public _0024dbug_0024144(ativar3 self_)
		{
			_0024self__0024146 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024146);
		}
	}

	public GameObject triste;

	public GameObject feliz;

	public GameObject triste1;

	public GameObject feliz1;

	public GameObject triste2;

	public GameObject feliz2;

	public GameObject triste3;

	public GameObject feliz3;

	public GameObject triste4;

	public GameObject feliz4;

	public GameObject triggerCOLISAO;

	public GameObject playeer;

	public GameObject triggerOFF;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024144(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
