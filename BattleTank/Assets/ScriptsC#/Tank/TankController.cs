using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Controllers/TankController")]
public class TankController : MonoBehaviour
{
  static public bool tankActive = false;
  static private int currenIDTank = -1;
  static public GameObject selectTank;


  static public int CurrenIDTank { get { return currenIDTank; } set { currenIDTank = value; } }

  [SerializeField] private GameObject[] Tanks;

  [SerializeField] private GameObject TankInterface;

  [SerializeField] private GameObject TankBullet;

  [SerializeField] private GameObject ExitFromTankBtn;

  [SerializeField] private List<GameObject[]> detalisShotTanks;
  [SerializeField] private List<GameObject[]> detalisDoorTanks;

  [SerializeField] private GameObject[] ShotTank_1;
  [SerializeField] private GameObject[] ShotTank_2;
  [SerializeField] private GameObject[] ShotTank_3;

  [SerializeField] private GameObject[] DoorTank_1;
  [SerializeField] private GameObject[] DoorTank_2;
  [SerializeField] private GameObject[] DoorTank_3;

  private Rigidbody2D TankBody2D;
  private Animator TankAnim;

  private List<GameObject> tankBulletArr;
  private float DefaultClrPouse = 10.0f;
  private float clrPouse = 0.0f;

  private int NEGATIVE = -1;

  private bool moveUp = false;
  private bool moveLeft = false;
  private bool moveRight = false;
  private bool moveDown = false;

  static public char direction = 'U';
  private bool shotTank = false;

  private float speed = 2.5f;

  static public bool obstacleBehind = false;


  // 
  private void Start()
  {
    tankBulletArr = new List<GameObject>();
    detalisShotTanks = new List<GameObject[]>();
    detalisDoorTanks = new List<GameObject[]>();

    // Shot tank
    detalisShotTanks.Add(ShotTank_1);
    detalisShotTanks.Add(ShotTank_2);
    detalisShotTanks.Add(ShotTank_3);

    // Door tank
    detalisDoorTanks.Add(DoorTank_1);
    detalisDoorTanks.Add(DoorTank_2);
    detalisDoorTanks.Add(DoorTank_3);

    clrPouse = DefaultClrPouse;

    // “анки должны смотреть в опред. направлении
    foreach (GameObject g in Tanks)
    {
      int id = g.GetComponent<Tank>().IDTank;
      char dir = g.GetComponent<Tank>().direction;
      TransitionBetweenStatesMove(dir, g.GetComponent<Animator>());
      WeChangeSZOfColliderOnDirection(dir, id);
    }
  }

  static public int actvInterTank = 1;
  // 
  private void Update()
  {
    float bodyPosX = 0.0f;
    float bodyPosY = 0.0f;

    if (tankActive)
    {
      if (actvInterTank == 1)
      {
        TankInterface.SetActive(true);

        TankBody2D = Tanks[currenIDTank].GetComponent<Rigidbody2D>();
        TankAnim = Tanks[currenIDTank].GetComponent<Animator>();

        if (TankBody2D == null)
          Debug.Log("Error: —оединение не установленно! [GetComponent<Rigidbody2D>] -> JoysctickController.cs");
        if (TankAnim == null)
          Debug.Log("Error: —оединение не установленно! [GetComponent<Animator>] -> JoysctickController.cs");

        selectTank = Tanks[currenIDTank];

        TankBody2D.bodyType = RigidbodyType2D.Dynamic;

        actvInterTank = 0;
      }

      // Keyboard();

      TransitionBetweenStatesMove();

      if (moveUp)
        bodyPosY += (Time.deltaTime + speed);
      else if (moveLeft)
        bodyPosX += (Time.deltaTime + speed) * NEGATIVE;
      else if (moveRight)
        bodyPosX += (Time.deltaTime + speed);
      else if (moveDown)
        bodyPosY += (Time.deltaTime + speed) * NEGATIVE;

      TankBody2D.velocity = new Vector2(bodyPosX, bodyPosY);

      ClearTankBullet();
      BlockExitFromTank();
    }
  }

  // ѕереходы между Move
  private void TransitionBetweenStatesMove(char dict='-', Animator TAnim=null)
  {
    switch(dict)
    {
      case 'U': TAnim.SetBool("MoveUp", true); break;
      case 'L': TAnim.SetBool("MoveLeft", true); break;
      case 'R': TAnim.SetBool("MoveRight", true); break;
      case 'D': TAnim.SetBool("MoveDown", true); break;
      default:
        TankAnim.SetBool("MoveUp", moveUp);
        TankAnim.SetBool("MoveLeft", moveLeft);
        TankAnim.SetBool("MoveRight", moveRight);
        TankAnim.SetBool("MoveDown", moveDown);
        break;
    }
  }

  // Move up
  public void PressMoveUp()
  {
    moveUp = true;
    WeChangeSZOfColliderOnDirection(direction = 'U');
    DoorTank();
    Tanks[currenIDTank].GetComponent<Tank>().direction = direction;
  }
  public void TearOffMoveUp() { moveUp = false; }

  // Move left
  public void PressMoveLeft()
  {
    moveLeft = true;
    WeChangeSZOfColliderOnDirection(direction = 'L');
    DoorTank();
    Tanks[currenIDTank].GetComponent<Tank>().direction = direction;
  }
  public void TearOffMoveLeft() { moveLeft = false; }

  // Move right
  public void PressMoveRight()
  {
    moveRight = true;
    WeChangeSZOfColliderOnDirection(direction = 'R');
    DoorTank();
    Tanks[currenIDTank].GetComponent<Tank>().direction = direction;
  }
  public void TearOffMoveRight() { moveRight = false; }

  // Move down
  public void PressMoveDown()
  {
    moveDown = true;
    WeChangeSZOfColliderOnDirection(direction = 'D');
    DoorTank();
    Tanks[currenIDTank].GetComponent<Tank>().direction = direction;
  }
  public void TearOffMoveDown() { moveDown = false; }


  // Change size collider
  private void WeChangeSZOfColliderOnDirection(char direct, int id=-1)
  {
    float offsetX = 0.0f, offsetY = 0.0f;
    float sizeX = 0.0f, sizeY = 0.0f;
    
    switch(direct)
    {
      case 'U':
        offsetX = -5.960464e-08f; offsetY = -0.0001553595f;
        sizeX = 1.256589f; sizeY = 1.883525f;
        break;
      case 'L':
        offsetX = 0.006198108f; offsetY = 0.004790962f;
        sizeX = 1.885835f; sizeY = 1.262703f;
        break;
      case 'R':
        offsetX = 0.006198108f; offsetY = 0.004790962f;
        sizeX = 1.885835f; sizeY = 1.262703f;
        break;
      case 'D':
        offsetX = -5.960464e-08f; offsetY = -0.0001553595f;
        sizeX = 1.256589f; sizeY = 1.883525f;
        break;
    }
    Tanks[id==-1?currenIDTank:id].GetComponent<BoxCollider2D>().offset = new Vector2(offsetX, offsetY);
    Tanks[id==-1?currenIDTank:id].GetComponent<BoxCollider2D>().size = new Vector2(sizeX, sizeY);
  }


  // Door tank
  private void DoorTank()
  {
    detalisDoorTanks[currenIDTank][0].SetActive(direction == 'U' ? true : false);
    detalisDoorTanks[currenIDTank][1].SetActive(direction == 'L' ? true : false);
    detalisDoorTanks[currenIDTank][2].SetActive(direction == 'R' ? true : false);
    detalisDoorTanks[currenIDTank][3].SetActive(direction == 'D' ? true : false);
  }

  // Shot gun active
  private void ShotTankSetActive()
  {
    detalisShotTanks[currenIDTank][0].SetActive(direction == 'U' ? shotTank : false);
    detalisShotTanks[currenIDTank][1].SetActive(direction == 'L' ? shotTank : false);
    detalisShotTanks[currenIDTank][2].SetActive(direction == 'R' ? shotTank : false);
    detalisShotTanks[currenIDTank][3].SetActive(direction == 'D' ? shotTank : false);
  }
  private void ShotTankActive()
  {
    ShotTankSetActive();
    if (shotTank)
      ShotFromTank();

    StartCoroutine(ShotPause());
  }
  private IEnumerator ShotPause()  // пауза, потом скрыть img выстрела 
  {
    yield return new WaitForSeconds(0.1f);
    ShotTankSetActive();
  }
  public void PressShotBullet()
  {
    shotTank = true;
    ShotTankActive();
  }
  public void TearOffShotBullet()
  {
    shotTank = false;
    ShotTankSetActive();
  }


  // Shot from Tank
  private void ShotFromTank()
  {
    GameObject GObj = Instantiate(TankBullet);

    float posX = 0.0f;
    float posY = 0.0f;

    GObj.GetComponent<TankBullet>().direction = direction;

    Vector3 rotate = GObj.transform.eulerAngles;
    switch (direction)
    {
      case 'U':
        rotate.z = 0;
        posX = 0.0f;
        posY = 1.0f;
        break;
      case 'L':
        rotate.z = 90;
        posX = -1.0f;
        posY = 0.0f;
        break;
      case 'R':
        rotate.z = -90;
        posX = 1.0f;
        posY = 0.0f;
        break;
      case 'D':
        rotate.z = 180;
        posX = 0.0f;   
        posY = -1.0f;
        break;
    }
    GObj.transform.rotation = Quaternion.Euler(rotate);
    GObj.transform.position = new Vector3(posX + Tanks[currenIDTank].transform.position.x, Tanks[currenIDTank].transform.position.y + posY);

    tankBulletArr.Add(GObj);
    shotTank = false;
  }
  private void ClearTankBullet()
  {
    clrPouse -= Time.deltaTime;
    if (clrPouse <= 0)
    {
      tankBulletArr.Clear();
      clrPouse = DefaultClrPouse;
    }
  }


  // Tank controls
  static public Transform TransSelectedTank()
  {
    return selectTank.transform;
  }
  public void ExitFromTank()
  {
    tankActive = false;
    JoystickController.actvInterPlayer = 1;
    TankBody2D.bodyType = RigidbodyType2D.Static;
    TankInterface.SetActive(false);

    JoystickController.tankControlsActv = false;
  }
  private void BlockExitFromTank()
  {
    if (!obstacleBehind)
      ExitFromTankBtn.SetActive(true);
    else
      ExitFromTankBtn.SetActive(false);
  }
}
