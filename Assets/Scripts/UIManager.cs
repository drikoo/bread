using UnityEngine;

public class UIManager : MonoBehaviour
{   
    [SerializeField] private float moveSpeed = 64.0f;
    [SerializeField] private TileHoverEffect tileHoverEffect;
    public static UIManager Instance { get; private set; }


    public BattleView battleView;
    private GameObject selectedMark;

    private void Awake()
    {
        // 检查是否已经存在实例
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 保证全局只有一个实例
            return;
        }

        Instance = this;
       
    }

    void Start()
    {
        selectedMark = GameObject.Find("SelectedMark");
        selectedMark.SetActive(false);
    }

    public Character _currentSelectedChar;

    private enum MoveState
    {
        None,
        AwaitingDestination,
        Moving
    }

    private MoveState moveState = MoveState.None;
    private Character characterPendingMove;
    private Coroutine moveCoroutine;
    private System.Action<Character> onMoveCompleted;

    public Character currentSelectedChar
    {
        get => _currentSelectedChar;
        set
        {
            _currentSelectedChar = value;
            if(_currentSelectedChar != null)
            {
                selectedMark.SetActive(true);
                sticktoGrid(_currentSelectedChar.transform.position, selectedMark);
                if (battleView != null)
                {
                    battleView.bindCharacter(_currentSelectedChar);
                }
            }
            else
            {
                selectedMark.SetActive(false);
                if (battleView != null)
                {
                    battleView.unbindCharacter();
                }
            }
           
        }
    }

    public void deselectCharacter()
    {
        currentSelectedChar = null;
    }

    public Vector3 currentSeletedTilePos;

    public bool IsAwaitingMoveDestination => moveState == MoveState.AwaitingDestination;

    public void BeginMoveSelection(System.Action<Character> afterMove = null)
    {
        //重构
        if (moveState != MoveState.None) return;
        if (currentSelectedChar == null) return;
        if (!currentSelectedChar.CanMove()) return;

        characterPendingMove = currentSelectedChar;
        onMoveCompleted = afterMove ?? DefaultMoveCompleted;
        moveState = MoveState.AwaitingDestination;

        if (battleView != null)
        {
            battleView.unbindCharacter();
        }
        if (selectedMark != null)
        {
            selectedMark.SetActive(false);
        }

        currentSelectedChar = null;
        tileHoverEffect?.setHoverState(HoverState.Move);
    }

    public void updateMove()
    {
        BeginMoveSelection();
    }

    public void ConfirmMoveDestination(Vector3 tileWorldPos)
    {
        if (moveState != MoveState.AwaitingDestination) return;
        if (characterPendingMove == null)
        {
            CancelMoveSelection();
            return;
        }

        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }

        Vector3 destination = GetGridAlignedWorldPos(tileWorldPos);
        destination.z = characterPendingMove.transform.position.z;
        moveCoroutine = StartCoroutine(MoveCharacterRoutine(characterPendingMove, destination));
    }

    public void CancelMoveSelection()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }
        moveState = MoveState.None;
        characterPendingMove = null;
        onMoveCompleted = null;


        battleView?.unbindCharacter();

    }

    public void sticktoGrid(Vector3 pos, GameObject obj)
    {
        Vector3 worldPos = GetGridAlignedWorldPos(pos);
        worldPos.z = obj.transform.position.z;
        obj.transform.position = worldPos;
    }

    private Vector3 GetGridAlignedWorldPos(Vector3 pos)
    {
        if (GridSingleton.Instance == null) return pos;

        Vector3Int coordinate = GridSingleton.Instance.WorldToCell(pos);

        float x = GridSingleton.Instance.cellGap.x;
        float y = GridSingleton.Instance.cellGap.y;

        return GridSingleton.Instance.GetCellCenterWorld(coordinate) + new Vector3(-x / 2, -y / 2, 0);
    }

    private System.Collections.IEnumerator MoveCharacterRoutine(Character character, Vector3 destination)
    {
        moveState = MoveState.Moving;

        while (character != null && Vector3.Distance(character.transform.position, destination) > 0.01f)
        {
            float step = moveSpeed * Time.deltaTime;
            character.transform.position = Vector3.MoveTowards(character.transform.position, destination, step);
            yield return null;
        }

        if (character != null)
        {
            character.transform.position = destination;
        }

        moveCoroutine = null;
        moveState = MoveState.None;

        battleView?.unbindCharacter();

        var completed = onMoveCompleted;
        onMoveCompleted = null;
        characterPendingMove = null;
        completed?.Invoke(character);
    }

    private void DefaultMoveCompleted(Character character)
    {
        if (character == null) return;

        character.rawStat.AP = Mathf.Max(0, character.rawStat.AP - 1);
        character.refresh();
        tileHoverEffect?.setHoverState(HoverState.Default);
        deselectCharacter();
    }
}
