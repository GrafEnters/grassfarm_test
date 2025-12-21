using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class CashRegister : MonoBehaviour {
    [SerializeField]
    private Transform _queueStartPoint;

    [SerializeField]
    private float _queueSpacing = 2f;

    [SerializeField]
    private int _maxQueueSize = 5;

    [SerializeField]
    private CashRegisterNPC _npcPrefab;

    [SerializeField]
    private float _serviceTime = 1f;

    private Queue<CashRegisterNPC> _queue = new Queue<CashRegisterNPC>();
    private List<CashRegisterNPC> _allNPCs = new List<CashRegisterNPC>();

    private CashRegisterNPC _currentNpc;

    // private float _serviceTimer;
    private bool _isServing = true;

    private Queue<CashRegisterNPC> _pool = new Queue<CashRegisterNPC>();

    private void Start() {
        InitPool();
        InitializeQueue();
    }

    private void InitPool() {
        for (int i = 0; i < _maxQueueSize + 1; i++) {
            CashRegisterNPC npc = Instantiate(_npcPrefab, transform);
            npc.gameObject.SetActive(false);
            npc.name = $"NPC_{i}";
            _allNPCs.Add(npc);
            _pool.Enqueue(npc);
        }
    }

    private void InitializeQueue() {
        for (int i = 0; i < _maxQueueSize; i++) {
            SpawnNpcInQueue(i);
        }
    }

    private void SpawnNpcInQueue(int queueIndex) {
        Vector3 position = GetPosInQueue(queueIndex);
        Quaternion rotation = Quaternion.LookRotation(_queueStartPoint.forward, Vector3.up);
        CashRegisterNPC npc = _pool.Count > 0 ? GetFromPool(position, rotation) : Instantiate(_npcPrefab, position, rotation, transform);
        npc.gameObject.SetActive(true);
        npc.Init();
        _queue.Enqueue(npc);
        _allNPCs.Add(npc);
    }

    private CashRegisterNPC GetFromPool(Vector3 position, Quaternion rotation) {
        var res = _pool.Dequeue();
        res.transform.position = position;
        res.transform.rotation = rotation;
        return res;
    }

    private Vector3 GetPosInQueue(int queueIndex) => _queueStartPoint.position - _queueStartPoint.forward * (queueIndex * _queueSpacing);

    private async UniTask CompleteService() {
        _isServing = false;

        if (_queue.Count > 0) {
            CashRegisterNPC servedNpc = _queue.Dequeue();
            _allNPCs.Remove(servedNpc);
            _pool.Enqueue(servedNpc);
            await servedNpc.Leave();
        }

        await MoveQueue();
        SpawnNpcInQueue(_maxQueueSize - 1);
    }

    private async UniTask MoveQueue() {
        var inQueueNpcs = _queue.ToList();
        List<UniTask> tasks = new();
        for (int index = 0; index < inQueueNpcs.Count; index++) {
            CashRegisterNPC npc = inQueueNpcs[index];
            tasks.Add(npc.MoveClose(GetPosInQueue(index), 0.2f + index * 0.05f));
        }

        await UniTask.WhenAll(tasks);
    }

    public bool TrySellGrass(PlayerInventory inventory) {
        int redCoins = 0;
        int yellowCoins = 0;

        if (_queue.Count == 0 || !_isServing) {
            return false;
        }

        if (!_queue.Peek().IsReady) {
            return false;
        }

        var nextItem = inventory.NextItem();
        if (nextItem == null) {
            return false;
        }

        if (nextItem == GrassType.Red) {
            redCoins = 1;
        } else {
            yellowCoins = 1;
        }

        SellAsync(inventory, yellowCoins, redCoins).Forget();

        return true;
    }

    private async UniTask SellAsync(PlayerInventory inventory, int yellowCoins, int redCoins) {
        _isServing = false;
        var nextNpc = _queue.Peek();
        await inventory.RemoveItem(nextNpc);
        ReceiveCoins(yellowCoins, redCoins);
        nextNpc.MarkAsServed();
        await CompleteService();
        _isServing = true;
    }

    private void ReceiveCoins(int yellowCoins, int redCoins) {
        CurrencyManager.Instance.AddRedCoins(redCoins);
        CurrencyManager.Instance.AddYellowCoins(yellowCoins);
    }
}