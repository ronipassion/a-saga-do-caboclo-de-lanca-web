using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ativartrans1 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dbug_0024186 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ativartrans1 _0024self__0024187;

			public _0024(ativartrans1 self_)
			{
				_0024self__0024187 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.85f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024187.bg.gameObject.active = true;
					result = (Yield(3, new WaitForSeconds(0.4f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024187.playeroff.gameObject.active = false;
					_0024self__0024187.cabeca.gameObject.active = true;
					result = (Yield(4, new WaitForSeconds(0.4f)) ? 1 : 0);
					break;
				case 4:
					_0024self__0024187.galinha1.gameObject.active = true;
					result = (Yield(5, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 5:
					_0024self__0024187.galinha2.gameObject.active = true;
					result = (Yield(6, new WaitForSeconds(0.4f)) ? 1 : 0);
					break;
				case 6:
					_0024self__0024187.maos.gameObject.active = true;
					result = (Yield(7, new WaitForSeconds(0.4f)) ? 1 : 0);
					break;
				case 7:
					_0024self__0024187.placa.gameObject.active = true;
					_0024self__0024187.alfaia.gameObject.active = false;
					_0024self__0024187.bumba.gameObject.active = false;
					_0024self__0024187.fade.gameObject.active = false;
					_0024self__0024187.nuvem.gameObject.active = false;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ativartrans1 _0024self__0024188;

		public _0024dbug_0024186(ativartrans1 self_)
		{
			_0024self__0024188 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024188);
		}
	}

	public GameObject playeroff;

	public GameObject bg;

	public GameObject placa;

	public GameObject maos;

	public GameObject galinha1;

	public GameObject galinha2;

	public GameObject cabeca;

	public GameObject alfaia;

	public GameObject bumba;

	public GameObject fade;

	public GameObject nuvem;

	public virtual void Awake()
	{
		StartCoroutine(dbug());
	}

	public virtual IEnumerator dbug()
	{
		return new _0024dbug_0024186(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
