using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MapUIManager : MonoBehaviour
{
    public static MapUIManager Instance;

    [Header("Room Selection")]
    private Room selectedRoom;
    public Button goButton;

    [Header("References")]
    public bool FirstTimeSelectedRoom = false;
    public Player player;
    public EnemySpawner enemySpawner;

    [Header("Debug / Stats")]
    public int battleRoomCount = 0;

    private void Awake() => Instance = this;

    public void SelectRoom(Room room)
    {
        if (selectedRoom == room) return;

        if (selectedRoom != null)
            selectedRoom.SetSelected(false);

        selectedRoom = room;

        if (selectedRoom != null)
            selectedRoom.SetSelected(true);

        if(FirstTimeSelectedRoom == false)
        {
            FirstTimeSelectedRoom = true;
            UIManager.Instance.Enter_Room_Button_Helper(true);

            goButton.onClick.RemoveListener(RemoveGoButtonListener);
            goButton.onClick.AddListener(OnGoButtonClicked);
        }
    }

    void OnGoButtonClicked()
    {
        StartCoroutine(EnterSelectedRoom());
        ClearSelection();
    }

    void RemoveGoButtonListener()
    {
        goButton.onClick.RemoveListener(OnGoButtonClicked);
    }

    public IEnumerator EnterSelectedRoom()
    {
        if (selectedRoom == null) yield break;
        Room targetRoom = selectedRoom;
        selectedRoom = null;

        PlayerMapController.Instance.MoveTo(targetRoom);

        Animator animator = UIManager.Instance.Transition_Animator;
        animator.SetBool("Close", true);
        yield return null;

        while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Close"))
        {
            yield return null;
        }
        while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        UIManager.Instance.EnturnButton_Helper();

        if (targetRoom.type == RoomType.Battle)
        {
            Debug.Log("Enter Battle");
            targetRoom.visited = true;
            enemySpawner.StartNewEncounter(battleRoomCount);

            if (battleRoomCount == 0)
            {
                GameStage.Instance.SetStage(GamePhase.FirstTimeBattle);
                battleRoomCount++;
            }

            ManaSystem.instance.ResetManaToMax();
            GameStage.Instance.SetStage(GamePhase.BattleTime);
            GameStage.Instance.ui_Phase = UIPhase.OnBattle;

            Deck.instance.BuildDeck(Deck.instance.GetAllCards());

            Debug.Log("Papare To Draw");
            yield return new WaitForSeconds(0.2f);
            UIManager.Instance.PlayerTurnNoti();
            yield return new WaitForSeconds(0.2f);
            StartCoroutine(Deck.instance.DrawHand(player.stats.handSize)); 
            Debug.Log($"hand size " + player.stats.handSize);

            player.UpdateUI();

            enemySpawner.SpawnWave(enemySpawner.currentWaveIndex);
            Debug.Log("Spawned Wave " + enemySpawner.currentWaveIndex);

            // Relic: hiệu ứng đầu trận
            if (RelicManager.Instance != null)
                RelicManager.Instance.ApplyOnBattleStart();
        }

        if (targetRoom.type == RoomType.Shop) 
        { 
            Debug.Log("Enter Shop");
            targetRoom.visited = true;
            GameStage.Instance.SetStage(GamePhase.Shop);
            if (RelicManager.Instance != null)
                RelicManager.Instance.ApplyOnEnterShop();
        }
        animator.SetBool("Close", false);
    }

    public void ClearSelection()
    {
        if (selectedRoom != null)
        {
            selectedRoom.ResetUI();
            selectedRoom = null;
        }
        FirstTimeSelectedRoom = false;
    }

}
