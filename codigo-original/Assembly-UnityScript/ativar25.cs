using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativar25 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024129 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativar25 _0024self__0024130;

			public _0024(ativar25 self_)
			{
				_0024self__0024130 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(8f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024130.raio.gameObject.active = false;
					result = (Yield(3, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024130.raio2.gameObject.active = false;
					result = (Yield(4, new WaitForSeconds(4f)) ? 1 : 0);
					break;
				case 4:
					_0024self__0024130.raio3.gameObject.active = false;
					result = (Yield(5, new WaitForSeconds(3f)) ? 1 : 0);
					break;
				case 5:
					_0024self__0024130.raio2.gameObject.active = true;
					result = (Yield(6, new WaitForSeconds(7f)) ? 1 : 0);
					break;
				case 6:
					_0024self__0024130.raio2.gameObject.active = false;
					result = (Yield(7, new WaitForSeconds(4f)) ? 1 : 0);
					break;
				case 7:
					_0024self__0024130.raio.gameObject.active = true;
					_0024self__0024130.raio2.gameObject.active = true;
					_0024self__0024130.raio3.gameObject.active = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativar25 _0024self__0024131;

		public _0024dbug_0024129(ativar25 self_)
		{
			_0024self__0024131 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024131);
		}
	}

	public GameObject raio;

	public GameObject raio2;

	public GameObject raio3;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024129(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
