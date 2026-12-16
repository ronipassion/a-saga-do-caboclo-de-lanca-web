using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativarfinalboss : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024180 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativarfinalboss _0024self__0024181;

			public _0024(ativarfinalboss self_)
			{
				_0024self__0024181 = self_;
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
					_0024self__0024181.nevoa1.gameObject.active = true;
					_0024self__0024181.nevoa2.gameObject.active = true;
					_0024self__0024181.nevoa3.gameObject.active = true;
					((SpriteRenderer)_0024self__0024181.spriteoff1.GetComponent(typeof(SpriteRenderer))).enabled = false;
					((SpriteRenderer)_0024self__0024181.spriteoff2.GetComponent(typeof(SpriteRenderer))).enabled = false;
					((SpriteRenderer)_0024self__0024181.spriteoff3.GetComponent(typeof(SpriteRenderer))).enabled = false;
					_0024self__0024181.estrelas.gameObject.active = true;
					result = (Yield(3, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024181.triste.gameObject.active = false;
					_0024self__0024181.feliz.gameObject.active = true;
					_0024self__0024181.triste1.gameObject.active = false;
					_0024self__0024181.feliz1.gameObject.active = true;
					_0024self__0024181.triste2.gameObject.active = false;
					_0024self__0024181.feliz2.gameObject.active = true;
					_0024self__0024181.triste3.gameObject.active = false;
					_0024self__0024181.feliz3.gameObject.active = true;
					_0024self__0024181.triste4.gameObject.active = false;
					_0024self__0024181.feliz4.gameObject.active = true;
					_0024self__0024181.balaofala.gameObject.active = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativarfinalboss _0024self__0024182;

		public _0024dbug_0024180(ativarfinalboss self_)
		{
			_0024self__0024182 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024182);
		}
	}

	public GameObject nevoa1;

	public GameObject nevoa2;

	public GameObject nevoa3;

	public GameObject estrelas;

	public GameObject spriteoff1;

	public GameObject spriteoff2;

	public GameObject spriteoff3;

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

	public GameObject balaofala;

	public GameObject felicidade;

	public GameObject playeroff;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024180(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
