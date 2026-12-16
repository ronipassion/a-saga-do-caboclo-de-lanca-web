using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ONeOFF7 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_002464 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ONeOFF7 _0024self__002465;

			public _0024(ONeOFF7 self_)
			{
				_0024self__002465 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 2:
					_0024self__002465.ativaraz.gameObject.active = true;
					result = (Yield(3, new WaitForSeconds(5f)) ? 1 : 0);
					break;
				case 3:
					_0024self__002465.facil.gameObject.active = true;
					result = (Yield(4, new WaitForSeconds(16f)) ? 1 : 0);
					break;
				case 4:
					_0024self__002465.galinha.gameObject.active = true;
					result = (Yield(5, new WaitForSeconds(1.8f)) ? 1 : 0);
					break;
				case 5:
					_0024self__002465.direto.gameObject.active = true;
					_0024self__002465.facil.gameObject.active = false;
					result = (Yield(6, new WaitForSeconds(10f)) ? 1 : 0);
					break;
				case 6:
					_0024self__002465.inimigo2.gameObject.active = true;
					_0024self__002465.direto.gameObject.active = false;
					result = (Yield(7, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 7:
					_0024self__002465.inimigo1.gameObject.active = true;
					_0024self__002465.galinha.gameObject.active = false;
					result = (Yield(8, new WaitForSeconds(4f)) ? 1 : 0);
					break;
				case 8:
					_0024self__002465.medio.gameObject.active = true;
					_0024self__002465.inimigo3.gameObject.active = true;
					result = (Yield(9, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 9:
					_0024self__002465.galinha.gameObject.active = true;
					result = (Yield(10, new WaitForSeconds(12f)) ? 1 : 0);
					break;
				case 10:
					_0024self__002465.medio.gameObject.active = false;
					_0024self__002465.direto.gameObject.active = true;
					result = (Yield(11, new WaitForSeconds(10f)) ? 1 : 0);
					break;
				case 11:
					_0024self__002465.direto.gameObject.active = false;
					_0024self__002465.dificil.gameObject.active = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ONeOFF7 _0024self__002466;

		public _0024dbug_002464(ONeOFF7 self_)
		{
			_0024self__002466 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002466);
		}
	}

	public GameObject direto;

	public GameObject facil;

	public GameObject medio;

	public GameObject dificil;

	public GameObject galinha;

	public GameObject inimigo1;

	public GameObject inimigo2;

	public GameObject inimigo3;

	public GameObject ativaraz;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_002464(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
