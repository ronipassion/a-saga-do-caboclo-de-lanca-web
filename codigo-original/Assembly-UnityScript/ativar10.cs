using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar10 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_002488 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar10 _0024self__002489;

			public _0024(ativar10 self_)
			{
				_0024self__002489 = self_;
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
					_0024self__002489.triggerOFF.gameObject.active = false;
					_0024self__002489.triste.gameObject.active = false;
					_0024self__002489.feliz.gameObject.active = true;
					_0024self__002489.triggerCOLISAO.gameObject.active = false;
					_0024self__002489.triste1.gameObject.active = false;
					_0024self__002489.feliz1.gameObject.active = true;
					_0024self__002489.triste2.gameObject.active = false;
					_0024self__002489.feliz2.gameObject.active = true;
					_0024self__002489.triste3.gameObject.active = false;
					_0024self__002489.feliz3.gameObject.active = true;
					_0024self__002489.triste4.gameObject.active = false;
					_0024self__002489.feliz4.gameObject.active = true;
					_0024self__002489.triste5.gameObject.active = false;
					_0024self__002489.feliz5.gameObject.active = true;
					result = (Yield(3, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 3:
					_0024self__002489.playeer.gameObject.active = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar10 _0024self__002490;

		public _0024dbug_002488(ativar10 self_)
		{
			_0024self__002490 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002490);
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

	public GameObject triste5;

	public GameObject feliz5;

	public GameObject triggerCOLISAO;

	public GameObject playeer;

	public GameObject triggerOFF;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_002488(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
