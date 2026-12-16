using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class destroyzombee : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024195 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal destroyzombee _0024self__0024196;

			public _0024(destroyzombee self_)
			{
				_0024self__0024196 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(2.3f)) ? 1 : 0);
					break;
				case 2:
					UnityEngine.Object.Instantiate(_0024self__0024196.efeito, _0024self__0024196.transform.position, _0024self__0024196.transform.rotation);
					result = (Yield(3, new WaitForSeconds(0f)) ? 1 : 0);
					break;
				case 3:
					UnityEngine.Object.Destroy(_0024self__0024196.gameObject);
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal destroyzombee _0024self__0024197;

		public _0024dbug_0024195(destroyzombee self_)
		{
			_0024self__0024197 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024197);
		}
	}

	public GameObject triggeroff;

	public GameObject efeito;

	public virtual void Start()
	{
		UnityEngine.Object.Destroy(triggeroff);
	}

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024195(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
