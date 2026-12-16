using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class MasterSpawnScript : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024SpawnEnemies_002419 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024spawnNum_002420;

			internal int _0024i_002421;

			internal GameObject _0024object_002422;

			internal Transform _0024position_002423;

			internal int _0024wave_002424;

			internal MasterSpawnScript _0024self__002425;

			public _0024(int wave, MasterSpawnScript self_)
			{
				_0024wave_002424 = wave;
				_0024self__002425 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024spawnNum_002420 = _0024self__002425.defaultSpawnNumber + 5 * (_0024wave_002424 - 1);
					_0024self__002425.isSpawning = true;
					_0024i_002421 = 0;
					goto IL_0148;
				case 2:
					_0024object_002422 = _0024self__002425.enemyPrefabs[UnityEngine.Random.Range(0, _0024self__002425.enemyPrefabs.Length)];
					_0024position_002423 = _0024self__002425.spawnPoints[UnityEngine.Random.Range(0, _0024self__002425.spawnPoints.Length)];
					UnityEngine.Object.Instantiate(_0024object_002422, _0024position_002423.position + new Vector3(UnityEngine.Random.Range(_0024self__002425.spawnXOffsetMin, _0024self__002425.spawnXOffsetMax), 0f, UnityEngine.Random.Range(_0024self__002425.spawnZOffsetMin, _0024self__002425.spawnZOffsetMax)), _0024position_002423.rotation);
					enemyCounter++;
					_0024i_002421++;
					goto IL_0148;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0148:
					if (_0024i_002421 < _0024spawnNum_002420)
					{
						result = (Yield(2, new WaitForSeconds(UnityEngine.Random.Range(_0024self__002425.yieldTimeMin, _0024self__002425.yieldTimeMax))) ? 1 : 0);
						break;
					}
					_0024self__002425.isSpawning = false;
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal int _0024wave_002426;

		internal MasterSpawnScript _0024self__002427;

		public _0024SpawnEnemies_002419(int wave, MasterSpawnScript self_)
		{
			_0024wave_002426 = wave;
			_0024self__002427 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024wave_002426, _0024self__002427);
		}
	}

	public Transform[] spawnPoints;

	public GameObject[] enemyPrefabs;

	public int yieldTimeMin;

	public int yieldTimeMax;

	[NonSerialized]
	public static int enemyCounter;

	public int spawnXOffsetMin;

	public int spawnXOffsetMax;

	public int spawnZOffsetMin;

	public int spawnZOffsetMax;

	public int defaultSpawnNumber;

	public int waveNumber;

	public bool isSpawning;

	public GameObject enemy;

	public MasterSpawnScript()
	{
		yieldTimeMin = 2;
		yieldTimeMax = 5;
		defaultSpawnNumber = 5;
		waveNumber = 1;
	}

	public virtual IEnumerator SpawnEnemies(int wave)
	{
		return new _0024SpawnEnemies_002419(wave, this).GetEnumerator();
	}

	public virtual void UpdateWave()
	{
		enemy.gameObject.active = true;
		waveNumber++;
		StartCoroutine(SpawnEnemies(waveNumber));
	}

	public virtual void Start()
	{
		StartCoroutine(SpawnEnemies(waveNumber));
	}

	public virtual void Update()
	{
		if (enemyCounter == 0 && !isSpawning)
		{
			UpdateWave();
		}
	}

	public virtual void Main()
	{
	}
}
