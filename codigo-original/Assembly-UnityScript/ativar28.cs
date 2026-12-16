using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar28 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024138 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar28 _0024self__0024139;

			public _0024(ativar28 self_)
			{
				_0024self__0024139 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(9.3f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024139.raiovoltando.gameObject.active = true;
					_0024self__0024139.ficaoff.gameObject.active = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar28 _0024self__0024140;

		public _0024dbug_0024138(ativar28 self_)
		{
			_0024self__0024140 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024140);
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
		return new _0024dbug_0024138(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
