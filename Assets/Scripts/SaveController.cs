using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Cinemachine;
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
    private ShopNPC[] shops;
    private SoundEffectManager soundEffectManager;

    public static SaveController Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        continueLoadLocation = Path.Combine(
            Application.persistentDataPath, continueLocation);

        Debug.Log(Application.persistentDataPath);
    }

    private void InitializeComponents()
    {
        inventoryController = FindAnyObjectByType<InventoryController>();
        hotbarController = FindAnyObjectByType<HotbarController>(
            FindObjectsInactive.Include);
        chests = FindObjectsByType<Chest>(FindObjectsSortMode.None);
        soundEffectManager = FindAnyObjectByType<SoundEffectManager>();
        shops = FindObjectsByType<ShopNPC>(FindObjectsSortMode.None);
    }

    private IEnumerator LoadGameScene(bool loadSave)
    {
        // Wait for the scene to finish loading.
        yield return SceneManager.LoadSceneAsync(0);
        yield return null;

        InitializeComponents();

        if (loadSave)
        {
            LoadGame();
        }
    }

    public void NewGameStart()
    {
        StartCoroutine(LoadGameScene(false));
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
        else
        {
            return;
        }

        currentSaveLocation = Path.Combine(
            Application.persistentDataPath, loadSaveLocation);

        StartCoroutine(LoadGameScene(true));
    }

    public void SaveGame(int s)
    {
        // Refresh component references before saving.
        InitializeComponents();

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

        if (s == 1)
            currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation1);
        else if (s == 2)
            currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation2);
        else if (s == 3)
            currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation3);
        else
            return;

        File.WriteAllText(currentSaveLocation, JsonUtility.ToJson(saveData));

        SaveData continueData = new SaveData
        {
            continueSaveNumber = s
        };

        continueSaveNumber = s;

        File.WriteAllText(continueLoadLocation, JsonUtility.ToJson(continueData));
    }

    private List<ShopInstanceData> GetShopStates()
    {
        List<ShopInstanceData> shopStates = new List<ShopInstanceData>();

        foreach (var shop in shops)
        {
            ShopInstanceData shopData = new ShopInstanceData
            {
                shopID = shop.shopID,
                stock = new List<ShopItemData>()
            };

            foreach (var stockItem in shop.GetCurrentStock())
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

        foreach (Chest chest in chests)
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
            SaveData continueData = JsonUtility.FromJson<SaveData>(
                File.ReadAllText(continueLoadLocation));

            continueSaveNumber = continueData.continueSaveNumber;

            if (continueSaveNumber == 1)
                currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation1);
            else if (continueSaveNumber == 2)
                currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation2);
            else if (continueSaveNumber == 3)
                currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation3);
            else
                currentSaveLocation = Path.Combine(Application.persistentDataPath, saveLocation1);

            StartCoroutine(LoadGameScene(true));
        }
    }

    public void LoadGame()
    {
        if (File.Exists(currentSaveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(
                File.ReadAllText(currentSaveLocation));

            GameObject.FindGameObjectWithTag("Player").transform.position =
                saveData.playerPosition;

            PolygonCollider2D savedMapBoundary =
                GameObject.Find(saveData.mapBoundary).GetComponent<PolygonCollider2D>();

            FindAnyObjectByType<CinemachineConfiner2D>().BoundingShape2D =
                savedMapBoundary;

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
            inventoryController.SetInventoryItems(new List<InventorySaveData>());
            hotbarController.SetHotbarItems(new List<InventorySaveData>());

            MapController_Dynamic.Instance?.GenerateMap();
        }
    }

    private void LoadShopStates(List<ShopInstanceData> shopStates)
    {
        if (shopStates == null) return;

        foreach (var shop in shops)
        {
            ShopInstanceData shopData = shopStates.FirstOrDefault(
                s => s.shopID == shop.shopID);

            if (shopData != null)
            {
                List<ShopNPC.ShopStockItem> loadedStock =
                    new List<ShopNPC.ShopStockItem>();

                foreach (var itemData in shopData.stock)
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
        if (chestStates == null) return;

        foreach (Chest chest in chests)
        {
            ChestSaveData chestSaveData = chestStates.FirstOrDefault(
                c => c.chestID == chest.ChestID);

            if (chestSaveData != null)
            {
                chest.SetOpened(chestSaveData.isOpened);
            }
        }
    }
}