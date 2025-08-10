using UnityEngine;
using System.Collections.Generic;
using HikuProject.Core;
using HikuProject.Map;

namespace HikuProject.Gadget
{
    public class GadgetManager : MonoBehaviour
    {
        private static GadgetManager _instance;
        public static GadgetManager Instance => _instance;
        
        [Header("Gadget Settings")]
        public GameObject gadgetPrefab;
        public int maxGadgets = 2;
        public float gadgetCooldown = 5f;
        public float gadgetDuration = 10f;
        
        [Header("Current State")]
        public int remainingGadgets;
        private float currentCooldown = 0f;
        private List<AudioDecoy> activeGadgets = new List<AudioDecoy>();
        
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
        }
        
        private void Start()
        {
            if (GameManager.Instance != null)
            {
                maxGadgets = GameManager.Instance.maxGadgets;
            }
            
            remainingGadgets = maxGadgets;
        }
        
        private void Update()
        {
            if (currentCooldown > 0)
            {
                currentCooldown -= Time.deltaTime;
            }
            
            if (Input.GetKeyDown(KeyCode.Space) && CanPlaceGadget())
            {
                PlaceGadgetAtPlayerPosition();
            }
        }
        
        public bool CanPlaceGadget()
        {
            return remainingGadgets > 0 && 
                   currentCooldown <= 0 && 
                   GameManager.Instance.currentState == GameState.Playing;
        }
        
        public void PlaceGadgetAtPlayerPosition()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;
            
            Vector3Int playerGridPos = GridManager.Instance.WorldToGrid(player.transform.position);
            PlaceGadget(playerGridPos);
        }
        
        public void PlaceGadget(Vector3Int gridPosition)
        {
            if (!CanPlaceGadget()) return;
            
            Vector3 worldPosition = GridManager.Instance.GridToWorld(gridPosition);
            
            GameObject newGadget = Instantiate(gadgetPrefab, worldPosition, Quaternion.identity);
            AudioDecoy decoy = newGadget.GetComponent<AudioDecoy>();
            
            if (decoy == null)
            {
                decoy = newGadget.AddComponent<AudioDecoy>();
            }
            
            decoy.Initialize(gridPosition, gadgetDuration);
            activeGadgets.Add(decoy);
            
            remainingGadgets--;
            currentCooldown = gadgetCooldown;
            
            Debug.Log($"Gadget placed at {gridPosition}. Remaining: {remainingGadgets}");
        }
        
        public void OnGadgetExpired(AudioDecoy gadget)
        {
            if (activeGadgets.Contains(gadget))
            {
                activeGadgets.Remove(gadget);
                remainingGadgets++;
                Debug.Log($"Gadget expired. Remaining: {remainingGadgets}");
            }
        }
        
        public List<AudioDecoy> GetActiveGadgets()
        {
            activeGadgets.RemoveAll(g => g == null);
            return new List<AudioDecoy>(activeGadgets);
        }
        
        public float GetCooldownProgress()
        {
            if (gadgetCooldown <= 0) return 0f;
            return currentCooldown / gadgetCooldown;
        }
    }
}