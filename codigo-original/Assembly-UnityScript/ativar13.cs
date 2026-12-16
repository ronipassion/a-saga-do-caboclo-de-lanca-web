using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar13 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_002497 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar13 _0024self__002498;

			public _0024(ativar13 self_)
			{
				_0024self__002498 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(3.8f)) ? 1 : 0);
					break;
				case 2:
					_0024self__002498.raiovoltando.gameObject.active = true;
					_0024self__002498.ficaoff.gameObject.active = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar13 _0024self__002499;

		public _0024dbug_002497(ativar13 self_)
		{
			_0024self__002499 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002499);
		}
	}

	public GameObject raiovoltando;

	public GameObject ficaoff;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_002497(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
