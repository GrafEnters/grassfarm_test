using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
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
    private CashRegisterNPC _currentNPC;
   // private float _serviceTimer;
    private bool _isServing;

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
            SpawnNPCInQueue(i);
        }
    }

    private void SpawnNPCInQueue(int queueIndex) {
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

    private void Update() {
        if (_isServing) {
           // _serviceTimer -= Time.deltaTime;
           // if (_serviceTimer <= 0f) {
          //      CompleteService();
          //  }
        } else if (_queue.Count > 0) {
            _currentNPC = _queue.Peek();
            if (_currentNPC != null && _currentNPC.IsReady) {
                StartService();
            }
        }
    }

    private void StartService() {
        _isServing = true;
      //  _serviceTimer = _serviceTime;
    }

    private void CompleteService() {
        _isServing = false;

        if (_queue.Count > 0) {
            CashRegisterNPC servedNPC = _queue.Dequeue();
            _allNPCs.Remove(servedNPC);
            servedNPC.Leave();
            _pool.Enqueue(servedNPC);
        }

        MoveQueue();
        SpawnNPCInQueue(_maxQueueSize - 1);
    }

    private void MoveQueue() {
        var inQueueNpcs = _queue.ToList();
        for (int index = 0; index < inQueueNpcs.Count; index++) {
            CashRegisterNPC npc = inQueueNpcs[index];
            npc.MoveClose(GetPosInQueue(index), 0.2f + index * 0.05f);
        }
    }

    public bool TrySellGrass(PlayerInventory inventory, out int redCoins, out int yellowCoins) {
        redCoins = 0;
        yellowCoins = 0;

        if (_queue.Count == 0 || !_isServing) {
            return false;
        }

        if (!_currentNPC.IsReady) {
            return false;
        }

        if (!inventory.TryRemoveItem(out GrassType grassType)) {
            return false;
        }

        if (grassType == GrassType.Red) {
            redCoins = 1;
        } else {
            yellowCoins = 1;
        }

        _currentNPC.MarkAsServed();
        CompleteService();

        return true;
    }
}