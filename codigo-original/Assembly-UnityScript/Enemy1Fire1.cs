using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class Enemy1Fire1 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024teste_002413 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Enemy1Fire1 _0024self__002414;

			public _0024(Enemy1Fire1 self_)
			{
				_0024self__002414 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					((SpriteRenderer)_0024self__002414.tirapapangu.GetComponent(typeof(SpriteRenderer))).enabled = false;
					_0024self__002414.papanguhaduken.gameObject.active = true;
					result = (Yield(2, new WaitForSeconds(0.3f)) ? 1 : 0);
					break;
				case 2:
					_0024self__002414.papanguhaduken.gameObject.active = false;
					((SpriteRenderer)_0024self__002414.tirapapangu.GetComponent(typeof(SpriteRenderer))).enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Enemy1Fire1 _0024self__002415;

		public _0024teste_002413(Enemy1Fire1 self_)
		{
			_0024self__002415 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002415);
		}
	}

	public float fireFreq;

	public GameObject enemyLaser;

	public GameObject efeito;

	public GameObject tirapapangu;

	public GameObject papanguhaduken;

	private float lastShot;

	public virtual void Update()
	{
		if (!(Time.time <= lastShot + fireFreq))
		{
			Fire();
			StartCoroutine(teste());
		}
	}

	public virtual void Fire()
	{
		lastShot = Time.time;
		UnityEngine.Object.Instantiate(enemyLaser, transform.position, transform.rotation);
		UnityEngine.Object.Instantiate(efeito, transform.position, transform.rotation);
	}

	public virtual IEnumerator teste()
	{
		return new _0024teste_002413(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
