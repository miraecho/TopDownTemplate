using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private string currentSaveLocation;
    public string loadSaveLocation;
    private string saveLocation1 = "saveData1.json";
    private string saveLocation2 = "saveData2.json";
    private string saveLocation3 = "saveData3.json";
    private string continueLocation = "continueData.json";
    public string continueLoadLocation;
    public int continueSaveNumber = 1;
    private InventoryController inventoryController;
    private HotbarController hotbarController;
    private Chest[] chests;
    private ShopNPC[] shops; //Track shops in scene
    private SoundEffectManager soundEffectManager;
    public static SaveController Instance { get; private set;}

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }

        // Set this as the active instance and keep it across scenes
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void InitializeComponents() 
    {
        currentSaveLocation = Path.Combine(Application.persistentDataPath, loadSaveLocation);
        loadSaveLocation = Path.Combine(Application.persistentDataPath, continueLoadLocation);
        Debug.Log(Application.persistentDataPath);
        inventoryController = FindAnyObjectByType<InventoryController>();
        hotbarController = FindAnyObjectByType<HotbarController>(FindObjectsInactive.Include);
        chests = FindObjectsByType<Chest>(FindObjectsSortMode.None);
        soundEffectManager = FindAnyObjectByType<SoundEffectManager>();
        shops = FindObjectsByType<ShopNPC>(FindObjectsSortMode.None);
    }

    public void NewGameStart() 
    {
        SceneManager.LoadScene(0);
        InitializeComponents();
    }

    public void SaveCheck(int s) 
    {
        if (s == 1) 
        {
            loadSaveLocation = saveLocation1;
        }
        else if (s == 2)
        {
            loadSaveLocation = saveLocation2;
        }
        else if (s == 3)
        {
            loadSaveLocation = saveLocation3;
        }

        SceneManager.LoadScene(0);
        InitializeComponents();
        LoadGame();
    }

    public void SaveGame(int s) 
    {
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            mapBoundary = FindAnyObjectByType<CinemachineConfiner2D>().BoundingShape2D.gameObject.name,
            inventorySaveData = inventoryController.GetInventoryItems(),
            hotbarSaveData = hotbarController.GetHotbarItems(),
            chestSaveData = GetChestsState(),
            questProgressData = QuestController.Instance.activateQuests,
            handinQuestIDs = QuestController.Instance.handinQuestsIDs,
            playerGold = CurrencyController.Instance.GetGold(),
            shopStates = GetShopStates(),
            soundVolume = soundEffectManager.ReturnVolume(),
        };

        if (s == 1) currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation1);
        else if (s == 2) currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation2);
        else if (s == 3) currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation3);

        File.WriteAllText(currentSaveLocation, JsonUtility.ToJson(saveData));

        SaveData continueData;

        if (currentSaveLocation[currentSaveLocation.Length - 6] == '1') 
        {
            continueData = new SaveData
            {
                continueSaveNumber = 1,
            };

        }
        else if (currentSaveLocation[currentSaveLocation.Length - 6] == '2')
        {
            continueData = new SaveData
            {
                continueSaveNumber = 2,
            };

        }
        else if (currentSaveLocation[currentSaveLocation.Length - 6] == '3')
        {
            continueData = new SaveData
            {
                continueSaveNumber = 3,
            };

        }
        else 
        {
            continueData = new SaveData
            {
                continueSaveNumber = 1,
            };

        }

        File.WriteAllText(loadSaveLocation, JsonUtility.ToJson(continueData));
    }

    private List<ShopInstanceData> GetShopStates() 
    {
        List<ShopInstanceData> shopStates = new List<ShopInstanceData>();
        foreach(var shop in shops) 
        {
            ShopInstanceData shopData = new ShopInstanceData
            {
                shopID = shop.shopID,
                stock = new List<ShopItemData>()
            };

            foreach(var stockItem in shop.GetCurrentStock()) 
            {
                shopData.stock.Add(new ShopItemData
                {
                    itemID = stockItem.itemID,
                    quantity = stockItem.quantity
                });
            }

            shopStates.Add(shopData);
        }

        return shopStates;
    }

    private List<ChestSaveData> GetChestsState() 
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>();

        foreach(Chest chest in chests) 
        {
            ChestSaveData chestSaveData = new ChestSaveData
            {
                chestID = chest.ChestID,
                isOpened = chest.IsOpened
            };
            chestStates.Add(chestSaveData);
        }
        return chestStates;
    }

    public void ContinueGame() 
    {
        if (File.Exists(continueLoadLocation)) 
        {
            SaveData continueData = JsonUtility.FromJson<SaveData>(File.ReadAllText(continueLoadLocation));
            continueSaveNumber = continueData.continueSaveNumber;

            if (continueSaveNumber == 1) currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation1);
            else if (continueSaveNumber == 2) currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation2);
            else if (continueSaveNumber == 3) currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation3);
            else currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation1);

            LoadGame();
        }
    }

    public void LoadGame() 
    {
        SceneManager.LoadScene(0);
        if (File.Exists(currentSaveLocation)) 
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(currentSaveLocation));

            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;

            PolygonCollider2D savedMapBoundary = GameObject.Find(saveData.mapBoundary).GetComponent<PolygonCollider2D>();
            FindAnyObjectByType<CinemachineConfiner2D>().BoundingShape2D = savedMapBoundary;

            MapController_Manual.Instance?.HighlightArea(saveData.mapBoundary);
            MapController_Dynamic.Instance?.GenerateMap(savedMapBoundary);

            inventoryController.SetInventoryItems(saveData.inventorySaveData);
            hotbarController.SetHotbarItems(saveData.hotbarSaveData);

            LoadChestStates(saveData.chestSaveData);

            LoadShopStates(saveData.shopStates);
            CurrencyController.Instance.SetGold(saveData.playerGold);

            QuestController.Instance.LoadQuestProgress(saveData.questProgressData);
            QuestController.Instance.handinQuestsIDs = saveData.handinQuestIDs;

            soundEffectManager.LoadVolume(saveData.soundVolume);
        }
        else 
        {
            //SaveGame();

            inventoryController.SetInventoryItems(new List<InventorySaveData>());
            hotbarController.SetHotbarItems(new List<InventorySaveData>());

            MapController_Dynamic.Instance?.GenerateMap();
        }
    }

    private void LoadShopStates(List<ShopInstanceData> shopStates) 
    {
        if (shopStates == null) return;

        foreach(var shop in shops) 
        {
            ShopInstanceData shopData = shopStates.FirstOrDefault(s=> s.shopID == shop.shopID);

            if (shopData != null) 
            {
                List<ShopNPC.ShopStockItem> loadedStock = new List<ShopNPC.ShopStockItem>();


                foreach(var itemData in shopData.stock) 
                {
                    loadedStock.Add(new ShopNPC.ShopStockItem
                    {
                        itemID = itemData.itemID,
                        quantity = itemData.quantity
                    });
                }

                shop.SetStock(loadedStock);
            }
        }
        
    }

    private void LoadChestStates(List<ChestSaveData> chestStates) 
    {
        foreach(Chest chest in chests) 
        {
            ChestSaveData chestSaveData = chestStates.FirstOrDefault(c => c.chestID == chest.ChestID);

            if (chestSaveData != null) 
            {
                chest.SetOpened(chestSaveData.isOpened);
            }
        }
    }

}
