using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Controllers/JoystickController")]
public class JoystickController : MonoBehaviour
{
  [SerializeField] private GameObject Player;
  [SerializeField] private GameObject GunBullet;
  [SerializeField] private GameObject TankControlsBtn;

  [SerializeField] private GameObject PlayerInterface;

  [SerializeField] private GameObject ShotGunUp;
  [SerializeField] private GameObject ShotGunLeft;
  [SerializeField] private GameObject ShotGunRight;
  [SerializeField] private GameObject ShotGunDown;

  [SerializeField] private Sprite[] SpritesIdlePlayer;

  private Rigidbody2D PlayerBody2D;
  private Animator PlayerAnim;

  private List<GameObject> gunBulletArr;
  private float DefaultClrPouse = 10.0f;
  private float clrPouse = 0.0f;

  private int NEGATIVE = -1;

  private bool moveUp = false;
  private bool moveLeft = false;
  private bool moveRight = false;
  private bool moveDown = false;

  private char direction = 'U';
  private bool shotGun = false;

  private float speed = 2.0f;

  static public bool tankControlsActv = false;


  // 
  private void Start()
  {
    PlayerBody2D = Player.GetComponent<Rigidbody2D>();
    PlayerAnim = Player.GetComponent<Animator>();

    if (PlayerBody2D == null)
      Debug.Log("Error: Соединение не установленно! [GetComponent<Rigidbody2D>] -> JoysctickController.cs");
    if (PlayerAnim == null)
      Debug.Log("Error: Соединение не установленно! [GetComponent<Animator>] -> JoysctickController.cs");

    WeChangeSZOfColliderOnDirection(direction);

    gunBulletArr = new List<GameObject>();
    clrPouse = DefaultClrPouse;
  }

  static public int actvInterPlayer = 0;
  // 
  private void Update()
  {
    float bodyPosX = 0.0f;
    float bodyPosY = 0.0f;

    if (!TankController.tankActive)
    {
      if (actvInterPlayer == 1)
      {
        Player.SetActive(true);
        PlayerInterface.SetActive(true);
        BehindTank();
        actvInterPlayer = 0;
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

      PlayerBody2D.velocity = new Vector2(bodyPosX, bodyPosY);

      ClearGunBullet();

      TankControls();
    }
  }

  // Переходы между Move
  private void TransitionBetweenStatesMove()
  {
    PlayerAnim.SetBool("MoveUp", moveUp);
    PlayerAnim.SetBool("MoveLeft", moveLeft);
    PlayerAnim.SetBool("MoveRight", moveRight);
    PlayerAnim.SetBool("MoveDown", moveDown);
  }

  // Move up
  public void PressMoveUp()
  {
    moveUp = true;
    WeChangeSZOfColliderOnDirection(direction = 'U');
  }
  public void TearOffMoveUp() { moveUp = false; }

  // Move left
  public void PressMoveLeft()
  {
    moveLeft = true;
    WeChangeSZOfColliderOnDirection(direction = 'L');
  }
  public void TearOffMoveLeft() { moveLeft = false; }

  // Move right
  public void PressMoveRight()
  {
    moveRight = true;
    WeChangeSZOfColliderOnDirection(direction = 'R');
  }
  public void TearOffMoveRight() { moveRight = false; }

  // Move down
  public void PressMoveDown()
  {
    moveDown = true;
    WeChangeSZOfColliderOnDirection(direction = 'D');
  }
  public void TearOffMoveDown() { moveDown = false; }


  // Change size collider
  private void WeChangeSZOfColliderOnDirection(char direct)
  {
    float offsetX = 0.0f, offsetY = 0.0f;
    float sizeX = 0.0f, sizeY = 0.0f;

    switch (direct)
    {
      case 'U':
        offsetX = 0.0f; offsetY = -0.1268704f;
        sizeX = 0.61f; sizeY = 0.6891625f;
        break;
      case 'L':
        offsetX = 0.1249555f; offsetY = -0.001914918f;
        sizeX = 0.673703f; sizeY = 0.63526f;
        break;
      case 'R':
        offsetX = -0.131265f; offsetY = -0.001914918f;
        sizeX = 0.6785834f; sizeY = 0.63526f;
        break;
      case 'D':
        offsetX = 0.005385876f; offsetY = 0.1274154f;
        sizeX = 0.6200185f; sizeY = 0.6791835f;
        break;
    }
    Player.GetComponent<BoxCollider2D>().offset = new Vector2(offsetX, offsetY);
    Player.GetComponent<BoxCollider2D>().size = new Vector2(sizeX, sizeY);
  }


  // Shot gun active
  private void ShotGunSetActive()
  {
    ShotGunUp.SetActive(direction == 'U' ? shotGun : false);
    ShotGunLeft.SetActive(direction == 'L' ? shotGun : false);
    ShotGunRight.SetActive(direction == 'R' ? shotGun : false);
    ShotGunDown.SetActive(direction == 'D' ? shotGun : false);
  }
  private void ShotGunActive()
  {
    ShotGunSetActive();
    if (shotGun)
      ShotFromGun();

    StartCoroutine(ShotPause());
  }
  private IEnumerator ShotPause()  // пауза, потом скрыть img выстрела 
  {
    yield return new WaitForSeconds(0.1f);
    ShotGunSetActive();
  }
  public void PressShotBullet()
  {
    shotGun = true;
    ShotGunActive();
  }
  public void TearOffShotBullet()
  {
    shotGun = false;
    ShotGunSetActive();
  }


  // Shot from Gun
  private void ShotFromGun()
  {
    GameObject GObj = Instantiate(GunBullet);

    float posX = 0.0f;
    float posY = 0.0f;

    GObj.GetComponent<GunBullet>().direction = direction;
    
    Vector3 rotate = GObj.transform.eulerAngles;
    switch(direction)
    {
      case 'U':
        rotate.z = 0;
        posX = -0.0659f;
        posY = 0.4114f;
        break;
      case 'L':
        rotate.z = 90;
        posX = -0.412f;
        posY = 0.062f;
        break;
      case 'R':
        rotate.z = -90;
        posX = 0.413f;
        posY = 0.06f;
        break;
      case 'D':
        rotate.z = 180;
        posX = -0.06f;
        posY = -0.413f;
        break;
    }
    GObj.transform.rotation = Quaternion.Euler(rotate);
    GObj.transform.position = new Vector2(posX + Player.transform.position.x, Player.transform.position.y + posY);

    gunBulletArr.Add(GObj);
    shotGun = false;
  }
  private void ClearGunBullet()
  {
    clrPouse -= Time.deltaTime;
    if (clrPouse <= 0)
    {
      gunBulletArr.Clear();
      clrPouse = DefaultClrPouse;
    }
  }


  //  Tank controls
  private void TankControls()
  {
    if (tankControlsActv)
      TankControlsBtn.SetActive(true);
    else 
      TankControlsBtn.SetActive(false);
  }
  public void WantInTank()
  {
    TankController.tankActive = true;
    TankController.actvInterTank = 1;

    Player.SetActive(false);
    PlayerInterface.SetActive(false);
  }
  private void BehindTank()
  {
    float posX = TankController.selectTank.transform.position.x;
    float posY = TankController.selectTank.transform.position.y;

    float dis = 1.5f;
    switch (TankController.direction)
    {
      case 'U':
        posY -= dis;
        break;
      case 'L':
        posX -= -dis;
        break;
      case 'R':
        posX -= dis;
        break;
      case 'D':
        posY -= -dis;
        break;
    }
    direction = 'U';

    Player.transform.position = new Vector3(posX, posY, -1.0f);
  }


  // ================
  //private void Keyboard()
  //{
  //  // Move
  //  moveUp = Input.GetKey(KeyCode.W);
  //  moveLeft = Input.GetKey(KeyCode.A);
  //  moveRight = Input.GetKey(KeyCode.D);
  //  moveDown = Input.GetKey(KeyCode.S);

  //  if (moveUp)
  //    direction = 'U';
  //  else if (moveLeft)
  //    direction = 'L';
  //  else if (moveRight)
  //    direction = 'R';
  //  else if (moveDown)
  //    direction = 'D';

  //  // Shot bullet active
  //  shotGun = Input.GetKey(KeyCode.Space);
  //  if (shotGun)
  //    ShotGunActive();
  //}
}
